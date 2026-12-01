using System;
using System.Diagnostics;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Cat.EventProcessor.Abstractions;
using Cat.ServiceRequests.Abstractions;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Cat.EventProcessor;

/// <summary>
/// Default <see cref="ICatMessageReceiver"/>.
/// The message is the service request itself, so there is no mapping step.
/// </summary>
internal sealed class CatMessageReceiver : ICatMessageReceiver
{
    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ICatReceiveRegistry _registry;
    private readonly CatMessageCultureOptions _cultureOptions;
    private readonly ILogger<CatMessageReceiver>? _logger;

    /// <summary>
    /// Creates the receiver, and logs a warning for an override of the failure table that names no failure type of the toolkit.
    /// The listener creates the receiver when the host starts, so the warning shows in the startup log.
    /// </summary>
    /// <param name="scopeFactory">Opens a scope per message, because the service request processor is scoped.</param>
    /// <param name="registry">Holds the settings of the declared message types.</param>
    /// <param name="cultureOptions">Tells whether the culture of the sender is applied.</param>
    /// <param name="logger">Logs an exception of a handler. Null when the service registers no logging.</param>
    public CatMessageReceiver(IServiceScopeFactory scopeFactory, ICatReceiveRegistry registry, CatMessageCultureOptions cultureOptions,
        ILogger<CatMessageReceiver>? logger = null)
    {
        _scopeFactory = scopeFactory;
        _registry = registry;
        _cultureOptions = cultureOptions;
        _logger = logger;

        WarnAboutUnknownOverrides();
    }

    private void WarnAboutUnknownOverrides()
    {
        if (_logger == null)
        {
            return;
        }

        foreach (var registration in _registry.Registrations)
        {
            var unknown = CatFailureTable.UnknownOverrideKeys(registration.Options);
            if (unknown.Count > 0)
            {
                _logger.LogWarning(
                    "FailureOverrides of {MessageType} has keys that name no failure type of the toolkit: {Keys}. They are ignored, unless they name a failure type of your own.",
                    registration.ConfigurationName, string.Join(", ", unknown));
            }
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// Every settlement is counted on the meter <see cref="CatEventProcessorTelemetry.SourceName"/>, also a message that cannot be read.
    /// A handling that the stop of the service cancels is not counted, because the listener settles it.
    /// </remarks>
    public async Task<CatSettlementResult> ReceiveAsync(Type messageType, CatIncomingMessage message, CancellationToken cancellationToken = default)
    {
        var registration = FindRegistration(messageType);
        var start = Stopwatch.GetTimestamp();

        // The handling joins the trace of the sender, through the Diagnostic-Id of the message, whatever the broker is.
        using var activity = CatEventProcessorTelemetry.StartReceive(registration.ConfigurationName, message);

        var result = await ReceiveCoreAsync(registration, message, cancellationToken).ConfigureAwait(false);
        CatEventProcessorTelemetry.Record(registration.ConfigurationName, result, start, activity);
        return result;
    }

    private async Task<CatSettlementResult> ReceiveCoreAsync(CatReceiveRegistration registration, CatIncomingMessage message, CancellationToken cancellationToken)
    {
        var messageType = registration.MessageType;
        if (!string.IsNullOrEmpty(message.ContentType) && !message.ContentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase))
        {
            return new CatSettlementResult(CatSettlement.DeadLetter, "UnsupportedContentType",
                $"The content type {message.ContentType} is not supported. Only application/json is.");
        }

        object? request;
        try
        {
            request = JsonSerializer.Deserialize(message.Body, messageType, JsonOptions);
        }
        catch (Exception exception)
        {
            // Not only a JsonException: the reader throws a NotSupportedException for a type it cannot build, and a setter of the message
            // class can throw anything. None of them gets better with a retry, so the message goes to the dead letter queue with the reason.
            return new CatSettlementResult(CatSettlement.DeadLetter, "InvalidMessage", $"{exception.GetType().Name}: {exception.Message}");
        }

        if (request is not ICatServiceRequest serviceRequest)
        {
            return new CatSettlementResult(CatSettlement.DeadLetter, "InvalidMessage",
                $"The body is not a {messageType.Name}, or the type is not a service request.");
        }

        var options = registration.Options;

        using var context = CatMessageContext.Begin(message.MessageId, message.DeliveryCount);
        using var scope = _scopeFactory.CreateScope();

        // The handler formats numbers and dates the way the sender did, when the service asked for it. The old culture comes back at the end.
        using var cultureScope = CatSenderCultureScope.Begin(_cultureOptions.ApplySenderCulture, message);

        // The scope has the same key as the gateway, so the logs of a flow are found with one filter. It lasts for the whole handling.
        using var logScope = BeginLogScope(scope.ServiceProvider, message);

        try
        {
            // The policy runs before the inbox, so a message that is not allowed leaves no trace in the inbox.
            var authorizer = scope.ServiceProvider.GetService<ICatMessageAuthorizer>();
            if (authorizer != null)
            {
                var authorization = await authorizer.AuthorizeAsync(message, options, cancellationToken).ConfigureAwait(false);
                if (!authorization.Succeeded)
                {
                    return new CatSettlementResult(CatSettlement.DeadLetter, authorization.Reason, authorization.Description);
                }
            }

            // Resolved after the authorization, so everything in the scope sees the user of the message.
            // The handler runs in this scope, so its DbContext is the one the inbox row is added to and one SaveChanges commits both.
            // A processor of your own, registered only as ICatServiceRequestProcessor, opens a scope of its own and cannot share it.
            var currentScopeProcessor = scope.ServiceProvider.GetService<ICatCurrentScopeServiceRequestProcessor>();
            var processor = currentScopeProcessor == null
                ? scope.ServiceProvider.GetRequiredService<ICatServiceRequestProcessor>()
                : null;

            ICatHandledMessages? inbox = null;
            if (options.UseInbox && !string.IsNullOrEmpty(message.MessageId))
            {
                inbox = scope.ServiceProvider.GetRequiredService<ICatHandledMessages>();
                if (await inbox.WasHandledAsync(message.MessageId, cancellationToken).ConfigureAwait(false))
                {
                    return new CatSettlementResult(CatSettlement.Complete);
                }

                inbox.MarkHandled(message.MessageId, messageType.Name);
            }

            var response = currentScopeProcessor != null
                ? await currentScopeProcessor.ProcessInCurrentScopeAsync(serviceRequest, cancellationToken).ConfigureAwait(false)
                : await processor!.ProcessAsync(serviceRequest, cancellationToken).ConfigureAwait(false);

            // A handler that saves nothing, such as one that only sends a mail, leaves the row unsaved, so a repeat would run it again.
            // Only after a success: a save after a failure would also write the changes the handler left unsaved on purpose.
            if (inbox != null && response.IsSucceeded)
            {
                await inbox.SavePendingAsync(cancellationToken).ConfigureAwait(false);
            }

            return CatFailureTable.Settle(response, options);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger?.LogWarning(exception,
                "The handler of {MessageType} {MessageId} threw on delivery {DeliveryCount}",
                registration.ConfigurationName, message.MessageId, message.DeliveryCount);
            return new CatSettlementResult(CatSettlement.Abandon, exception.GetType().Name, exception.Message);
        }
    }

    private static IDisposable? BeginLogScope(IServiceProvider services, CatIncomingMessage message)
    {
        if (string.IsNullOrEmpty(message.CorrelationId))
        {
            return null;
        }

        return services.GetService<ILogger<CatMessageReceiver>>()?.BeginScope(
            new[] { new KeyValuePair<string, object>("CorrelationId", message.CorrelationId) });
    }

    private CatReceiveRegistration FindRegistration(Type messageType)
    {
        foreach (var registration in _registry.Registrations)
        {
            if (registration.MessageType == messageType)
            {
                return registration;
            }
        }

        return new CatReceiveRegistration(messageType, new CatReceiveOptions());
    }
}

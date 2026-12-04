using System;
using System.Diagnostics;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Cat.EventProcessor.Abstractions;
using Cat.Inbox.Abstractions;
using Cat.Responses.Abstractions;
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

        var inboxOutcome = new InboxOutcome();
        var result = await ReceiveCoreAsync(registration, message, inboxOutcome, cancellationToken).ConfigureAwait(false);
        CatEventProcessorTelemetry.Record(registration.ConfigurationName, result, start, activity, inboxOutcome.Value);
        return result;
    }

    /// <summary>
    /// What the inbox did with a repeated message, for the tag of the meter. Null for a message the inbox did not see before.
    /// </summary>
    private sealed class InboxOutcome
    {
        public string? Value { get; set; }
    }

    private async Task<CatSettlementResult> ReceiveCoreAsync(CatReceiveRegistration registration, CatIncomingMessage message, InboxOutcome inboxOutcome,
        CancellationToken cancellationToken)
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
            // The handler runs in this scope when it can. The mark of the inbox follows the work into a scope of its own too,
            // such as the one of a command or of a processor of your own, through the handling that is opened below.
            var currentScopeProcessor = scope.ServiceProvider.GetService<ICatCurrentScopeServiceRequestProcessor>();
            var processor = currentScopeProcessor == null
                ? scope.ServiceProvider.GetRequiredService<ICatServiceRequestProcessor>()
                : null;

            // Opened in this method, because it awaits the handler. A value that an async helper sets is gone when the helper returns.
            using var handling = CatInboxHandling.Begin();

            ICatHandledMessages? inbox = null;
            var holder = string.Empty;
            if (options.UseInbox && !string.IsNullOrEmpty(message.MessageId))
            {
                // An inbox of your own wins. The adapter is not registered, so it can never hide one.
                inbox = scope.ServiceProvider.GetService<ICatHandledMessages>()
                    ?? new InboxHandledMessages(scope.ServiceProvider.GetRequiredService<ICatInboxStore>());
                holder = Guid.NewGuid().ToString("N");
                if (!await ClaimAsync(inbox, holder, registration, message, inboxOutcome, cancellationToken).ConfigureAwait(false))
                {
                    return new CatSettlementResult(CatSettlement.Complete);
                }
            }

            ICatResponse response;
            try
            {
                response = currentScopeProcessor != null
                    ? await currentScopeProcessor.ProcessInCurrentScopeAsync(serviceRequest, cancellationToken).ConfigureAwait(false)
                    : await processor!.ProcessAsync(serviceRequest, cancellationToken).ConfigureAwait(false);
            }
            catch when (inbox != null)
            {
                // Also a cancelled handling, so the retry runs. The release must not be cancelled with it.
                await inbox.ReleaseAsync(message.MessageId, holder, CancellationToken.None).ConfigureAwait(false);
                throw;
            }

            if (inbox != null)
            {
                await SettleInboxAsync(inbox, holder, message.MessageId, response.IsSucceeded, cancellationToken).ConfigureAwait(false);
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

    /// <summary>
    /// Claims the message in the inbox before the handler, and marks the claim as handled so the first save of the work commits the mark.
    /// A redelivery, with a delivery count of 2 or more, comes after a crash or a lock that ran out, so it takes over the claim of the first delivery.
    /// A first delivery that finds a running claim is a duplicate send, whose first delivery settles itself, so it is completed.
    /// </summary>
    /// <returns>True when the handler must run, false when the message is completed without it.</returns>
    private async Task<bool> ClaimAsync(ICatHandledMessages inbox, string holder, CatReceiveRegistration registration, CatIncomingMessage message,
        InboxOutcome inboxOutcome, CancellationToken cancellationToken)
    {
        var claim = await inbox.ClaimAsync(message.MessageId, registration.MessageType.Name, holder, cancellationToken).ConfigureAwait(false);
        if (claim == CatHandledMessageClaim.Handled)
        {
            LogSkipped(registration, message, inboxOutcome);
            return false;
        }

        if (claim != CatHandledMessageClaim.Claimed)
        {
            var redelivery = message.DeliveryCount >= 2;
            var taken = claim == CatHandledMessageClaim.Held && !redelivery
                ? CatHandledMessageTakeOver.None
                : await inbox.TakeOverAsync(message.MessageId, holder, redelivery, cancellationToken).ConfigureAwait(false);
            switch (taken)
            {
                case CatHandledMessageTakeOver.None when redelivery:
                    // A redelivery takes any claim, so only a message that got handled in the meantime is left.
                    LogSkipped(registration, message, inboxOutcome);
                    return false;
                case CatHandledMessageTakeOver.None:
                    inboxOutcome.Value = CatEventProcessorTelemetry.InboxBusy;
                    _logger?.LogWarning(
                        "The message {MessageType} {MessageId} is handled by another delivery right now. This copy on delivery {DeliveryCount} is a duplicate send, so it is completed without the handler.",
                        registration.ConfigurationName, message.MessageId, message.DeliveryCount);
                    return false;
                case CatHandledMessageTakeOver.Retried:
                    inboxOutcome.Value = CatEventProcessorTelemetry.InboxRetried;
                    _logger?.LogDebug(
                        "The message {MessageType} {MessageId} failed before, so delivery {DeliveryCount} retries it.",
                        registration.ConfigurationName, message.MessageId, message.DeliveryCount);
                    break;
                default:
                    inboxOutcome.Value = CatEventProcessorTelemetry.InboxTakenOver;
                    _logger?.LogWarning(
                        "The message {MessageType} {MessageId} on delivery {DeliveryCount} takes over the claim of an earlier delivery, which crashed or lost its lock. The handler runs again.",
                        registration.ConfigurationName, message.MessageId, message.DeliveryCount);
                    break;
            }
        }

        inbox.MarkHandled(message.MessageId);
        return true;
    }

    private void LogSkipped(CatReceiveRegistration registration, CatIncomingMessage message, InboxOutcome inboxOutcome)
    {
        inboxOutcome.Value = CatEventProcessorTelemetry.InboxSkipped;
        _logger?.LogDebug(
            "The message {MessageType} {MessageId} was handled before, so delivery {DeliveryCount} is completed without the handler.",
            registration.ConfigurationName, message.MessageId, message.DeliveryCount);
    }

    /// <summary>
    /// After a success, saves the mark when no save of the work carried it, such as for a handler that only sends a mail or a workflow.
    /// Other pending changes of this scope, such as an outbox row of a handler that publishes, are saved too.
    /// After a failure, releases the claim so the retry runs. A save after a failure would also write the changes the handler left unsaved on purpose.
    /// </summary>
    private static async Task SettleInboxAsync(ICatHandledMessages inbox, string holder, string messageId, bool succeeded, CancellationToken cancellationToken)
    {
        if (!succeeded)
        {
            await inbox.ReleaseAsync(messageId, holder, CancellationToken.None).ConfigureAwait(false);
            return;
        }

        try
        {
            await inbox.SavePendingAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await inbox.ReleaseAsync(messageId, holder, CancellationToken.None).ConfigureAwait(false);
            throw;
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

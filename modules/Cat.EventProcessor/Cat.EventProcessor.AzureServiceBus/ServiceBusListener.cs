using Azure.Messaging.ServiceBus;
using Cat.EventProcessor.Abstractions;
using Cat.Messaging.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Cat.EventProcessor.AzureServiceBus;

/// <summary>
/// Hosted service that starts one Azure Service Bus processor per declared message type, and stops them together.
/// A command message is read from its queue, an event from the subscription of this service on its topic.
/// A message type that needs sessions gets a session processor.
/// The receiver continues the trace of the sender from the <c>Diagnostic-Id</c> of the message.
/// </summary>
internal sealed class ServiceBusListener : IHostedService, IAsyncDisposable
{
    /// <summary>
    /// The application property that an abandon adds with the reason, such as the type of the exception or the error codes.
    /// The bus keeps it on the message, so it shows in the dead letter queue after the last delivery.
    /// </summary>
    internal const string AbandonReasonProperty = "CatAbandonReason";

    /// <summary>
    /// The application property that an abandon adds with the description, such as the message of the exception.
    /// </summary>
    internal const string AbandonDescriptionProperty = "CatAbandonDescription";

    /// <summary>
    /// The longest text an abandon puts in a property, so a long exception message does not fill the header of the message.
    /// </summary>
    internal const int MaxPropertyLength = 1024;

    /// <summary>
    /// How long the stop still waits for the abandons after the host ran out of shutdown time.
    /// </summary>
    private static readonly TimeSpan AbandonGrace = TimeSpan.FromSeconds(5);

    private readonly CancellationTokenSource _handlerCancellation = new();
    private readonly ServiceBusClient _client;
    private readonly ICatReceiveRegistry _registry;
    private readonly ICatMessageNameResolver _nameResolver;
    private readonly ICatMessageReceiver _receiver;
    private readonly IOptions<CatEventProcessorServiceBusOptions> _options;
    private readonly ListenerStatus _status;
    private readonly ILogger<ServiceBusListener> _logger;
    private readonly IServiceProviderIsService _serviceProviderIsService;
    private readonly List<Func<CancellationToken, Task>> _stoppers = new();
    private readonly List<IAsyncDisposable> _disposables = new();

    /// <summary>
    /// Creates the listener.
    /// </summary>
    /// <param name="client">The shared Service Bus client.</param>
    /// <param name="registry">The declared message types.</param>
    /// <param name="nameResolver">Finds the queue or topic name and the kind of a message type.</param>
    /// <param name="receiver">Handles one message.</param>
    /// <param name="options">The settings of the listener.</param>
    /// <param name="status">The state of the listeners, for the health check.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="serviceProviderIsService">Tells whether the service registered an inbox store.</param>
    public ServiceBusListener(ServiceBusClient client, ICatReceiveRegistry registry, ICatMessageNameResolver nameResolver,
        ICatMessageReceiver receiver, IOptions<CatEventProcessorServiceBusOptions> options, ListenerStatus status,
        ILogger<ServiceBusListener> logger, IServiceProviderIsService serviceProviderIsService)
    {
        _serviceProviderIsService = serviceProviderIsService;
        _client = client;
        _registry = registry;
        _nameResolver = nameResolver;
        _receiver = receiver;
        _options = options;
        _status = status;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        CheckInbox();

        // Every declared type is checked before the first processor starts, so a bad type never leaves the listener half started.
        var entities = DeclaredEntities.Plan(_registry.Registrations, _nameResolver);
        var subscription = _options.Value.SubscriptionName;
        var events = entities.Where(entity => entity.Kind == CatMessageKind.Event).Select(entity => entity.Registration.ConfigurationName).ToList();
        if (events.Count > 0 && string.IsNullOrWhiteSpace(subscription))
        {
            throw new InvalidOperationException(
                $"{string.Join(", ", events)} {(events.Count == 1 ? "is an event" : "are events")}, so the listener needs a SubscriptionName.");
        }

        foreach (var entity in entities)
        {
            await StartListenerAsync(entity, subscription, cancellationToken);
        }
    }

    /// <summary>
    /// Stops taking new messages and lets the running messages finish. The SDK cancels the token of a running handler as soon as
    /// the stop starts, so the handlers get a token of their own, which is cancelled only when the host runs out of shutdown time.
    /// A handler that is cancelled then has its message abandoned, so another instance takes it at once.
    /// </summary>
    /// <param name="cancellationToken">Token of the host, cancelled when the shutdown time runs out.</param>
    public async Task StopAsync(CancellationToken cancellationToken)
    {
        using var cancelHandlers = cancellationToken.Register(() => _handlerCancellation.Cancel());
        using var outOfTime = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        var stopping = StopProcessorsAsync();
        var timeout = Task.Delay(Timeout.Infinite, outOfTime.Token);
        if (await Task.WhenAny(stopping, timeout) == timeout)
        {
            // The handlers got their cancel. Give them a moment to abandon their messages before the host goes on.
            await Task.WhenAny(stopping, Task.Delay(AbandonGrace));
            return;
        }

        outOfTime.Cancel();
        await stopping;
    }

    private async Task StopProcessorsAsync()
    {
        foreach (var stop in _stoppers)
        {
            await stop(CancellationToken.None);
        }
    }

    private void CheckInbox()
    {
        if (!_serviceProviderIsService.IsService(typeof(ICatHandledMessages)))
        {
            var names = _registry.Registrations.Where(registration => registration.Options.UseInbox)
                .Select(registration => registration.ConfigurationName).ToList();
            if (names.Count > 0)
            {
                throw new InvalidOperationException(
                    $"The inbox is on for {string.Join(", ", names)}, but no ICatHandledMessages is registered. Register the inbox of the event processor with AddCatEventProcessorInbox of Cat.EventProcessor.Inbox.");
            }
        }

        if (!_serviceProviderIsService.IsService(typeof(ICatMessageAuthorizer)))
        {
            var names = _registry.Registrations.Where(registration => registration.Options.HasAuthorizationRule)
                .Select(registration => registration.ConfigurationName).ToList();
            if (names.Count > 0)
            {
                throw new InvalidOperationException(
                    $"A policy is set for {string.Join(", ", names)}, but no ICatMessageAuthorizer is registered. Register one, such as AddCatEventProcessorAuthorization.");
            }
        }
    }

    private async Task StartListenerAsync(DeclaredEntity entity, string subscription, CancellationToken cancellationToken)
    {
        var registration = entity.Registration;
        var type = registration.MessageType;
        var name = entity.Name;
        var kind = entity.Kind;

        // The handler gets the token of the listener and not the one of the SDK, see StopAsync.
        if (entity.RequiresSession)
        {
            var sessionOptions = BuildSessionProcessorOptions(type, registration.Options.MaxConcurrentCalls, _options.Value.ConfigureSessionProcessor);

            var processor = kind == CatMessageKind.Event
                ? _client.CreateSessionProcessor(name, subscription, sessionOptions)
                : _client.CreateSessionProcessor(name, sessionOptions);

            processor.ProcessMessageAsync += args => HandleAsync(registration, args.Message,
                args.CompleteMessageAsync, args.AbandonMessageAsync, args.DeadLetterMessageAsync);
            processor.ProcessErrorAsync += HandleErrorAsync;
            _status.Add(() => processor.IsProcessing);
            _stoppers.Add(processor.StopProcessingAsync);
            _disposables.Add(processor);
            await processor.StartProcessingAsync(cancellationToken);
        }
        else
        {
            var processorOptions = BuildProcessorOptions(type, registration.Options.MaxConcurrentCalls, _options.Value.ConfigureProcessor);

            var processor = kind == CatMessageKind.Event
                ? _client.CreateProcessor(name, subscription, processorOptions)
                : _client.CreateProcessor(name, processorOptions);

            processor.ProcessMessageAsync += args => HandleAsync(registration, args.Message,
                args.CompleteMessageAsync, args.AbandonMessageAsync, args.DeadLetterMessageAsync);
            processor.ProcessErrorAsync += HandleErrorAsync;
            _status.Add(() => processor.IsProcessing);
            _stoppers.Add(processor.StopProcessingAsync);
            _disposables.Add(processor);
            await processor.StartProcessingAsync(cancellationToken);
        }

        _logger.LogInformation("Listening for {MessageType} on {Entity}", registration.ConfigurationName,
            kind == CatMessageKind.Event ? $"{name}/{subscription}" : name);
    }

    /// <summary>
    /// Builds the options of a processor. The concurrency of the message type is set first, then the callback runs,
    /// and <c>AutoCompleteMessages</c> is set to false after it, because the listener settles every message itself.
    /// </summary>
    internal static ServiceBusProcessorOptions BuildProcessorOptions(Type messageType, int? maxConcurrentCalls,
        Action<Type, ServiceBusProcessorOptions>? configure)
    {
        var options = new ServiceBusProcessorOptions();
        if (maxConcurrentCalls is { } calls)
        {
            options.MaxConcurrentCalls = calls;
        }

        configure?.Invoke(messageType, options);
        options.AutoCompleteMessages = false;
        return options;
    }

    /// <summary>
    /// Builds the options of a session processor. The number of sessions of the message type is set first, then the callback runs,
    /// and <c>AutoCompleteMessages</c> is set to false after it, because the listener settles every message itself.
    /// </summary>
    internal static ServiceBusSessionProcessorOptions BuildSessionProcessorOptions(Type messageType, int? maxConcurrentSessions,
        Action<Type, ServiceBusSessionProcessorOptions>? configure)
    {
        var options = new ServiceBusSessionProcessorOptions();
        if (maxConcurrentSessions is { } sessions)
        {
            options.MaxConcurrentSessions = sessions;
        }

        configure?.Invoke(messageType, options);
        options.AutoCompleteMessages = false;
        return options;
    }

    /// <summary>
    /// Handles one message and settles it. The settle calls get no token, because the SDK cancels its own token when the stop starts,
    /// and a message that is done must still be completed.
    /// </summary>
    /// <param name="registration">The declared message type.</param>
    /// <param name="received">The message of the bus.</param>
    /// <param name="complete">Completes the message.</param>
    /// <param name="abandon">Abandons the message, with the properties to add to it.</param>
    /// <param name="deadLetter">Moves the message to the dead letter queue, with a reason and a description.</param>
    internal async Task HandleAsync(CatReceiveRegistration registration, ServiceBusReceivedMessage received,
        Func<ServiceBusReceivedMessage, CancellationToken, Task> complete,
        Func<ServiceBusReceivedMessage, IDictionary<string, object>?, CancellationToken, Task> abandon,
        Func<ServiceBusReceivedMessage, string, string, CancellationToken, Task> deadLetter)
    {
        var name = registration.ConfigurationName;
        var incoming = CatServiceBusIncomingMessageMapper.ToIncomingMessage(received);

        CatSettlementResult result;
        try
        {
            result = await _receiver.ReceiveAsync(registration.MessageType, incoming, _handlerCancellation.Token);
        }
        catch (OperationCanceledException) when (_handlerCancellation.IsCancellationRequested)
        {
            _logger.LogWarning("The service stopped before {MessageType} {MessageId} was handled. Abandoning it, so another instance takes it.",
                name, received.MessageId);
            await abandon(received, null, CancellationToken.None);
            return;
        }

        switch (result.Settlement)
        {
            case CatSettlement.Complete:
                await complete(received, CancellationToken.None);
                break;
            case CatSettlement.DeadLetter:
                _logger.LogError("Dead lettering {MessageType} {MessageId}: {Reason} {Description}",
                    name, received.MessageId, result.Reason, result.Description);
                await deadLetter(received, result.Reason, result.Description, CancellationToken.None);
                break;
            default:
                _logger.LogWarning("Abandoning {MessageType} {MessageId} on delivery {DeliveryCount}: {Reason}",
                    name, received.MessageId, received.DeliveryCount, result.Reason);
                await abandon(received, AbandonProperties(result), CancellationToken.None);
                break;
        }
    }

    /// <summary>
    /// Builds the properties that an abandon adds to the message, so the reason shows in the dead letter queue after the last delivery.
    /// </summary>
    internal static IDictionary<string, object> AbandonProperties(CatSettlementResult result) => new Dictionary<string, object>
    {
        [AbandonReasonProperty] = Shorten(result.Reason),
        [AbandonDescriptionProperty] = Shorten(result.Description)
    };

    private static string Shorten(string text) =>
        text.Length <= MaxPropertyLength ? text : text.Substring(0, MaxPropertyLength);

    private Task HandleErrorAsync(ProcessErrorEventArgs args)
    {
        _status.ReportError(args.EntityPath, args.Exception);
        _logger.LogError(args.Exception, "The Service Bus processor reported an error on {EntityPath} during {Source}",
            args.EntityPath, args.ErrorSource);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        foreach (var disposable in _disposables)
        {
            await disposable.DisposeAsync();
        }

        _handlerCancellation.Dispose();
    }
}

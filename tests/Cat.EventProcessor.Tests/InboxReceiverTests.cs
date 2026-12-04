using System.Diagnostics.Metrics;
using Cat.EventProcessor.Abstractions;
using Cat.EventProcessor.Extensions;
using Cat.Inbox.Abstractions;
using Cat.ServiceRequests.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Cat.EventProcessor.Tests;

[TestFixture]
[NonParallelizable]
public class InboxReceiverTests
{
    private FakeServiceRequestProcessor _processor = null!;
    private FakeInboxStore _store = null!;
    private RecordingLoggerProvider _logs = null!;
    private MeterListener _listener = null!;
    private List<string> _inboxOutcomes = null!;

    [SetUp]
    public void SetUp()
    {
        _processor = new FakeServiceRequestProcessor();
        _store = new FakeInboxStore();
        _logs = new RecordingLoggerProvider();

        // Only a repeated message carries the inbox tag, so the measurements of other tests do not mix in.
        _inboxOutcomes = [];
        _listener = new MeterListener
        {
            InstrumentPublished = (instrument, listener) =>
            {
                if (instrument.Meter.Name == CatEventProcessorTelemetry.SourceName && instrument.Name == CatEventProcessorTelemetry.MessagesName)
                {
                    listener.EnableMeasurementEvents(instrument);
                }
            }
        };
        _listener.SetMeasurementEventCallback<long>((_, _, tags, _) =>
        {
            foreach (var tag in tags)
            {
                if (tag.Key == CatEventProcessorTelemetry.InboxTag)
                {
                    lock (_inboxOutcomes)
                    {
                        _inboxOutcomes.Add((string)tag.Value!);
                    }
                }
            }
        });
        _listener.Start();
    }

    [TearDown]
    public void TearDown()
    {
        _listener.Dispose();
        _logs.Dispose();
    }

    private ServiceProvider Build(Action<CatReceiveOptions>? configure, bool withStore = true, Dictionary<string, string?>? settings = null)
    {
        var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
        services.AddLogging(logging => logging.AddProvider(_logs).SetMinimumLevel(LogLevel.Trace));
        services.AddScoped<ICatServiceRequestProcessor>(_ => _processor);
        if (withStore)
        {
            services.AddScoped<ICatHandledMessages>(_ => _store);
        }

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings ?? new Dictionary<string, string?>()).Build();
        services.AddCatEventProcessor(configuration, builder => builder.Receive<OrderPlaced>(configure));
        return services.BuildServiceProvider();
    }

    private static CatIncomingMessage MessageOf(string id = "message-1", int deliveryCount = 1) => new()
    {
        Body = Json.Of(new { orderNumber = "ORD-1" }),
        ContentType = "application/json",
        MessageId = id,
        DeliveryCount = deliveryCount
    };

    private static Task<CatSettlementResult> ReceiveAsync(ServiceProvider provider, CatIncomingMessage message,
        CancellationToken cancellationToken = default) =>
        provider.GetRequiredService<ICatMessageReceiver>().ReceiveAsync(typeof(OrderPlaced), message, cancellationToken);

    [Test]
    public async Task Receive_ClaimsANewMessageAndMarksItBeforeTheHandler()
    {
        using var provider = Build(options => options.UseInbox = true);

        var result = await ReceiveAsync(provider, MessageOf());

        Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
        Assert.That(_processor.SeenRequest, Is.Not.Null);
        Assert.That(_store.Claims, Is.EqualTo(new[] { ("message-1", "OrderPlaced") }));
        Assert.That(_store.MarkedBeforeHandler, Is.True);
        Assert.That(_store.Releases, Is.Zero);
        Assert.That(_inboxOutcomes, Is.Empty, "A new message is no repeat.");
    }

    [Test]
    public async Task Receive_SavesThePendingMarkAfterASuccess()
    {
        using var provider = Build(options => options.UseInbox = true);

        await ReceiveAsync(provider, MessageOf());

        Assert.That(_store.SaveCalls, Is.EqualTo(1));
        Assert.That(_store.State("message-1"), Is.EqualTo(CatHandledMessageClaim.Handled));
    }

    [Test]
    public async Task Receive_ReleasesTheClaimAndDoesNotSaveAfterAFailure()
    {
        _processor.Respond = _ => Cat.Responses.CatResponse.NotFound();
        using var provider = Build(options => options.UseInbox = true);

        await ReceiveAsync(provider, MessageOf());

        Assert.That(_store.SaveCalls, Is.Zero);
        Assert.That(_store.Releases, Is.EqualTo(1));
        Assert.That(_store.State("message-1"), Is.EqualTo(CatHandledMessageClaim.Released));
    }

    [Test]
    public async Task Receive_ReleasesTheClaimWhenTheHandlerThrows()
    {
        _processor.Respond = _ => throw new InvalidOperationException("boom");
        using var provider = Build(options => options.UseInbox = true);

        var result = await ReceiveAsync(provider, MessageOf());

        Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Abandon));
        Assert.That(_store.State("message-1"), Is.EqualTo(CatHandledMessageClaim.Released));
    }

    [Test]
    public async Task Receive_ReleasesTheClaimWhenTheHandlingIsCancelled()
    {
        using var cancellation = new CancellationTokenSource();
        _processor.Respond = _ =>
        {
            cancellation.Cancel();
            throw new OperationCanceledException(cancellation.Token);
        };
        using var provider = Build(options => options.UseInbox = true);

        await Assert.ThrowsAsync<OperationCanceledException>(() => ReceiveAsync(provider, MessageOf(), cancellation.Token));

        Assert.That(_store.State("message-1"), Is.EqualTo(CatHandledMessageClaim.Released));
    }

    [Test]
    public async Task Receive_SkipsAHandledMessageWithoutRunningTheHandler()
    {
        _store.Rows["message-1"] = (CatHandledMessageClaim.Handled, "earlier");
        using var provider = Build(options => options.UseInbox = true);

        var result = await ReceiveAsync(provider, MessageOf());

        Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
        Assert.That(_processor.SeenRequest, Is.Null);
        Assert.That(_inboxOutcomes, Is.EqualTo(new[] { CatEventProcessorTelemetry.InboxSkipped }));
        var log = _logs.Entries.Single();
        Assert.That(log.Level, Is.EqualTo(LogLevel.Debug));
        Assert.That(log.Message, Does.Contain("message-1").And.Contain("handled before"));
    }

    [Test]
    public async Task Receive_OfADuplicateWhileAClaimRuns_CompletesItWithAWarning()
    {
        _store.Rows["message-1"] = (CatHandledMessageClaim.Held, "first delivery");
        using var provider = Build(options => options.UseInbox = true);

        var result = await ReceiveAsync(provider, MessageOf(deliveryCount: 1));

        Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
        Assert.That(_processor.SeenRequest, Is.Null);
        Assert.That(_store.TakeOvers, Is.Empty);
        var warning = _logs.Entries.Single(entry => entry.Level == LogLevel.Warning);
        Assert.That(warning.Message, Does.Contain("message-1").And.Contain("duplicate send"));
        Assert.That(_inboxOutcomes, Is.EqualTo(new[] { CatEventProcessorTelemetry.InboxBusy }));
    }

    [Test]
    public async Task Receive_OfARedeliveryWhileAClaimRuns_TakesTheClaimOverAndRunsTheHandler()
    {
        _store.Rows["message-1"] = (CatHandledMessageClaim.Held, "crashed delivery");
        using var provider = Build(options => options.UseInbox = true);

        var result = await ReceiveAsync(provider, MessageOf(deliveryCount: 2));

        Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
        Assert.That(_processor.SeenRequest, Is.Not.Null);
        Assert.That(_store.TakeOvers, Is.EqualTo(new[] { true }));
        Assert.That(_store.State("message-1"), Is.EqualTo(CatHandledMessageClaim.Handled));
        Assert.That(_inboxOutcomes, Is.EqualTo(new[] { CatEventProcessorTelemetry.InboxTakenOver }));
        var warning = _logs.Entries.Single(entry => entry.Level == LogLevel.Warning);
        Assert.That(warning.Message, Does.Contain("message-1").And.Contain("takes over the claim"));
    }

    [Test]
    public async Task Receive_OfAReleasedMessage_RetriesItOnTheFirstDeliveryToo()
    {
        _store.Rows["message-1"] = (CatHandledMessageClaim.Released, "failed delivery");
        using var provider = Build(options => options.UseInbox = true);

        await ReceiveAsync(provider, MessageOf(deliveryCount: 1));

        Assert.That(_processor.SeenRequest, Is.Not.Null);
        Assert.That(_store.TakeOvers, Is.EqualTo(new[] { false }));
        Assert.That(_inboxOutcomes, Is.EqualTo(new[] { CatEventProcessorTelemetry.InboxRetried }));
        Assert.That(_logs.Entries.Single(entry => entry.Level == LogLevel.Debug).Message, Does.Contain("failed before"));
    }

    [Test]
    public async Task Receive_OfARedeliveryOfAMessageThatGotHandledMeanwhile_CountsItAsSkipped()
    {
        _store.Rows["message-1"] = (CatHandledMessageClaim.Held, "first delivery");
        _store.HandleBeforeTakeOver = true;
        using var provider = Build(options => options.UseInbox = true);

        var result = await ReceiveAsync(provider, MessageOf(deliveryCount: 2));

        Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
        Assert.That(_processor.SeenRequest, Is.Null);
        Assert.That(_inboxOutcomes, Is.EqualTo(new[] { CatEventProcessorTelemetry.InboxSkipped }));
    }

    [Test]
    public async Task Receive_DoesNotUseTheInboxWithoutTheSetting()
    {
        _store.Rows["message-1"] = (CatHandledMessageClaim.Handled, "earlier");
        using var provider = Build(null);

        await ReceiveAsync(provider, MessageOf());

        Assert.That(_processor.SeenRequest, Is.Not.Null);
        Assert.That(_store.Claims, Is.Empty);
        Assert.That(_store.SaveCalls, Is.Zero);
    }

    [Test]
    public async Task Receive_SwitchesTheInboxOnFromTheConfiguration()
    {
        _store.Rows["message-1"] = (CatHandledMessageClaim.Handled, "earlier");
        using var provider = Build(null, settings: new Dictionary<string, string?> { ["CatEventProcessor:Messages:OrderPlaced:UseInbox"] = "true" });

        await ReceiveAsync(provider, MessageOf());

        Assert.That(_processor.SeenRequest, Is.Null);
    }

    [Test]
    public async Task Receive_SwitchesTheInboxOffFromTheConfiguration()
    {
        _store.Rows["message-1"] = (CatHandledMessageClaim.Handled, "earlier");
        using var provider = Build(options => options.UseInbox = true,
            settings: new Dictionary<string, string?> { ["CatEventProcessor:Messages:OrderPlaced:UseInbox"] = "false" });

        await ReceiveAsync(provider, MessageOf());

        Assert.That(_processor.SeenRequest, Is.Not.Null);
    }

    [Test]
    public async Task Receive_PrefersAnInboxOfYourOwnOverTheInboxStore()
    {
        var inboxStore = new RecordingInboxStore();
        var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
        services.AddScoped<ICatServiceRequestProcessor>(_ => _processor);
        services.AddScoped<ICatInboxStore>(_ => inboxStore);
        services.AddScoped<ICatHandledMessages>(_ => _store);
        services.AddCatEventProcessor(new ConfigurationBuilder().Build(),
            builder => builder.Receive<OrderPlaced>(options => options.UseInbox = true));
        using var provider = services.BuildServiceProvider();

        await ReceiveAsync(provider, MessageOf());

        Assert.That(_store.Claims, Has.Count.EqualTo(1));
        Assert.That(inboxStore.Calls, Is.Empty);
    }

    [Test]
    public async Task Receive_UsesTheInboxStoreWithoutAnInboxOfYourOwn()
    {
        var inboxStore = new RecordingInboxStore();
        var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
        services.AddScoped<ICatServiceRequestProcessor>(_ => _processor);
        services.AddScoped<ICatInboxStore>(_ => inboxStore);
        services.AddCatEventProcessor(new ConfigurationBuilder().Build(),
            builder => builder.Receive<OrderPlaced>(options => options.UseInbox = true));
        using var provider = services.BuildServiceProvider();

        var result = await ReceiveAsync(provider, MessageOf());

        Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
        Assert.That(_processor.SeenRequest, Is.Not.Null);
        Assert.That(inboxStore.Calls, Is.EqualTo(new[] { "Claim message-1 OrderPlaced", "MarkHandled message-1", "SavePending" }));
    }

    /// <summary>
    /// An inbox store of <c>Cat.Inbox</c> that claims every message and records the calls.
    /// </summary>
    private sealed class RecordingInboxStore : ICatInboxStore
    {
        public List<string> Calls { get; } = new();

        public Task<bool> ExistsAsync(string messageId, CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public void Add(string messageId, string messageType) => throw new NotSupportedException();

        public Task<CatInboxClaimResult> ClaimAsync(string messageId, string messageType, string holder, TimeSpan? claimDuration,
            CancellationToken cancellationToken = default)
        {
            Calls.Add($"Claim {messageId} {messageType}");
            return Task.FromResult(CatInboxClaimResult.Claimed);
        }

        public Task<CatInboxTakeOverResult> TakeOverAsync(string messageId, string holder, TimeSpan? claimDuration, CatInboxTakeOverRule rule,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public void MarkHandled(string messageId) => Calls.Add($"MarkHandled {messageId}");

        public Task<bool> SavePendingAsync(CancellationToken cancellationToken = default)
        {
            Calls.Add("SavePending");
            return Task.FromResult(true);
        }

        public Task<int> DeleteOlderThanAsync(DateTimeOffset handledBefore, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task ReleaseAsync(string messageId, string holder, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Keeps the state of each claim like the real inbox does, without a database.
    /// </summary>
    private sealed class FakeInboxStore : ICatHandledMessages
    {
        private readonly Dictionary<string, CatHandledMessageClaim> _pendingMarks = new();

        public Dictionary<string, (CatHandledMessageClaim State, string Holder)> Rows { get; } = new();

        public List<(string Id, string Type)> Claims { get; } = new();

        public List<bool> TakeOvers { get; } = new();

        public int SaveCalls { get; private set; }

        public int Releases { get; private set; }

        public bool MarkedBeforeHandler { get; private set; }

        public bool HandleBeforeTakeOver { get; set; }

        public CatHandledMessageClaim State(string messageId) => Rows[messageId].State;

        public Task<CatHandledMessageClaim> ClaimAsync(string messageId, string messageType, string holder, CancellationToken cancellationToken = default)
        {
            Claims.Add((messageId, messageType));
            if (Rows.TryGetValue(messageId, out var row))
            {
                return Task.FromResult(row.State);
            }

            Rows[messageId] = (CatHandledMessageClaim.Held, holder);
            return Task.FromResult(CatHandledMessageClaim.Claimed);
        }

        public Task<CatHandledMessageTakeOver> TakeOverAsync(string messageId, string holder, bool redelivery, CancellationToken cancellationToken = default)
        {
            TakeOvers.Add(redelivery);
            if (HandleBeforeTakeOver)
            {
                // The first delivery finished between the claim and the take over of this copy.
                Rows[messageId] = (CatHandledMessageClaim.Handled, Rows[messageId].Holder);
            }

            var state = Rows[messageId].State;
            if (state == CatHandledMessageClaim.Released)
            {
                Rows[messageId] = (CatHandledMessageClaim.Held, holder);
                return Task.FromResult(CatHandledMessageTakeOver.Retried);
            }

            if (state == CatHandledMessageClaim.Held && redelivery)
            {
                Rows[messageId] = (CatHandledMessageClaim.Held, holder);
                return Task.FromResult(CatHandledMessageTakeOver.TakenOver);
            }

            return Task.FromResult(CatHandledMessageTakeOver.None);
        }

        public void MarkHandled(string messageId)
        {
            MarkedBeforeHandler = true;
            _pendingMarks[messageId] = CatHandledMessageClaim.Handled;
        }

        public Task ReleaseAsync(string messageId, string holder, CancellationToken cancellationToken = default)
        {
            Releases++;
            _pendingMarks.Remove(messageId);
            if (Rows.TryGetValue(messageId, out var row) && row.Holder == holder)
            {
                Rows[messageId] = (CatHandledMessageClaim.Released, holder);
            }

            return Task.CompletedTask;
        }

        public Task SavePendingAsync(CancellationToken cancellationToken = default)
        {
            SaveCalls++;
            foreach (var (id, state) in _pendingMarks)
            {
                Rows[id] = (state, Rows[id].Holder);
            }

            _pendingMarks.Clear();
            return Task.CompletedTask;
        }
    }

    private sealed class RecordingLoggerProvider : ILoggerProvider
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = new();

        public ILogger CreateLogger(string categoryName) => new RecordingLogger(Entries);

        public void Dispose()
        {
        }

        private sealed class RecordingLogger(List<(LogLevel Level, string Message)> entries) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                lock (entries)
                {
                    entries.Add((logLevel, formatter(state, exception)));
                }
            }
        }
    }
}

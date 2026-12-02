using System.Diagnostics.Metrics;
using Cat.Messaging.Abstractions;
using Cat.Messaging.Extensions;
using Cat.Outbox.Abstractions;
using Cat.Outbox.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace Cat.Outbox.Tests;

[TestFixture]
public class OutboxTests
{
    private static readonly DateTimeOffset Start = new(2030, 1, 1, 8, 0, 0, TimeSpan.Zero);

    private FakeTransport _transport = null!;
    private InMemoryOutboxStore _store = null!;
    private FakeTimeProvider _time = null!;
    private ServiceProvider _provider = null!;

    [SetUp]
    public void SetUp()
    {
        _transport = new FakeTransport();
        _store = new InMemoryOutboxStore();
        _time = new FakeTimeProvider(Start);

        var services = new ServiceCollection();
        services.AddSingleton<ICatMessageTransport>(_transport);
        services.AddSingleton<ICatOutboxStore>(_store);
        services.AddCatMessagingModule();
        services.AddCatOutbox();
        _provider = services.BuildServiceProvider();
    }

    [TearDown]
    public void TearDown() => _provider.Dispose();

    [Test]
    public async Task Sender_StoresTheMessageAndDoesNotSendIt()
    {
        using var scope = _provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ICatMessageSender>();

        await sender.PublishAsync(new OrderPlaced());

        Assert.That(_store.Items, Has.Count.EqualTo(1));
        Assert.That(_transport.Sent, Is.Empty);
    }

    [Test]
    public async Task OutboxSender_SendsPendingMessagesOnceAndMarksThemSent()
    {
        _store.Add("OrderPlaced");
        _store.Add("ReserveStock");
        var outboxSender = CreateOutboxSender();

        var first = await outboxSender.SendPendingAsync(CancellationToken.None);
        var second = await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(first, Is.EqualTo(2));
        Assert.That(second, Is.EqualTo(0));
        Assert.That(_transport.Sent.Select(m => m.EntityName), Is.EqualTo(new[] { "OrderPlaced", "ReserveStock" }));
    }

    [Test]
    public async Task OutboxSender_WhenTheTransportFails_RecordsTheTryAndWaitsThePollInterval()
    {
        var item = _store.Add("orders");
        _transport.FailFor("orders");
        var outboxSender = CreateOutboxSender();

        var sent = await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(sent, Is.EqualTo(0));
        Assert.That(item.SentAt, Is.Null);
        Assert.That(item.FailedAt, Is.Null);
        Assert.That(item.AttemptCount, Is.EqualTo(1));
        Assert.That(item.NextAttemptAt, Is.EqualTo(Start + TimeSpan.FromSeconds(5)));
        Assert.That(item.LastError, Is.EqualTo("System.InvalidOperationException: The entity orders is missing."));
    }

    [Test]
    public async Task OutboxSender_PerEntitySession_AFailingEntityHoldsBackOnlyItsOwnMessages()
    {
        _store.Add("orders", subject: "o1");
        _store.Add("payments", subject: "p1");
        _store.Add("orders", subject: "o2");
        _store.Add("payments", subject: "p2");
        _transport.FailFor("orders");
        var outboxSender = CreateOutboxSender();

        await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(_transport.Sent.Select(m => m.Subject), Is.EqualTo(new[] { "p1", "p2" }));
        Assert.That(_transport.Tried.Count(m => m.EntityName == "orders"), Is.EqualTo(1));
    }

    [Test]
    public async Task OutboxSender_PerEntitySession_AnotherSessionOfTheSameEntityStillGoes()
    {
        _store.Add("orders", subject: "a1", sessionId: "a");
        _store.Add("orders", subject: "b1", sessionId: "b");
        _store.Add("orders", subject: "a2", sessionId: "a");
        _transport.FailForSubject("a1");
        var outboxSender = CreateOutboxSender();

        await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(_transport.Sent.Select(m => m.Subject), Is.EqualTo(new[] { "b1" }));
    }

    [Test]
    public async Task OutboxSender_Global_AFailingMessageHoldsBackEverything()
    {
        _store.Add("orders", subject: "o1");
        _store.Add("payments", subject: "p1");
        _transport.FailFor("orders");
        var outboxSender = CreateOutboxSender(options => options.OrderScope = CatOutboxOrderScope.Global);

        await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(_transport.Sent, Is.Empty);
    }

    [Test]
    public async Task OutboxSender_None_AFailingMessageHoldsBackNothing()
    {
        _store.Add("orders", subject: "o1");
        _store.Add("orders", subject: "o2");
        _transport.FailForSubject("o1");
        var outboxSender = CreateOutboxSender(options => options.OrderScope = CatOutboxOrderScope.None);

        await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(_transport.Sent.Select(m => m.Subject), Is.EqualTo(new[] { "o2" }));
    }

    [Test]
    public async Task OutboxSender_OnTheLastTry_MarksTheMessageAsFailedAndLetsTheNextOneGo()
    {
        var broken = _store.Add("orders", subject: "o1");
        broken.AttemptCount = 2;
        _store.Add("orders", subject: "o2");
        _transport.FailForSubject("o1");
        var outboxSender = CreateOutboxSender(options => options.MaxAttempts = 3);

        await outboxSender.SendPendingAsync(CancellationToken.None);
        Assert.That(broken.FailedAt, Is.EqualTo(Start));
        Assert.That(broken.AttemptCount, Is.EqualTo(3));
        Assert.That(_transport.Sent, Is.Empty, "The key waits for the rest of the round.");

        await outboxSender.SendPendingAsync(CancellationToken.None);
        Assert.That(_transport.Sent.Select(m => m.Subject), Is.EqualTo(new[] { "o2" }));
    }

    [Test]
    public async Task OutboxSender_WithoutMaxAttempts_NeverGivesUp()
    {
        var broken = _store.Add("orders");
        broken.AttemptCount = 1000;
        _transport.FailFor("orders");
        var outboxSender = CreateOutboxSender(options => options.MaxAttempts = null);

        await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(broken.FailedAt, Is.Null);
        Assert.That(broken.AttemptCount, Is.EqualTo(1001));
        Assert.That(broken.NextAttemptAt, Is.EqualTo(Start + TimeSpan.FromMinutes(5)));
    }

    [Test]
    public async Task OutboxSender_ARowThatCannotBeRead_IsMarkedAsFailedAtOnceAndTheOthersGo()
    {
        var broken = _store.Add("orders", subject: "o1");
        broken.ReadError = "System.Text.Json.JsonException: broken";
        _store.Add("orders", subject: "o2");
        var logger = new ListLogger<OutboxSender>();
        var outboxSender = CreateOutboxSender(logger: logger);

        await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(broken.FailedAt, Is.EqualTo(Start));
        Assert.That(broken.LastError, Is.EqualTo("System.Text.Json.JsonException: broken"));
        Assert.That(_transport.Tried.Select(m => m.Subject), Is.EqualTo(new[] { "o2" }));
        var error = logger.Lines.Single(line => line.Level == LogLevel.Error);
        Assert.That(error.Text, Does.Contain(broken.Id.ToString()));
        Assert.That(error.Text, Does.Contain(broken.Message.MessageId.ToString()));
        Assert.That(error.Text, Does.Contain("orders"));
    }

    [Test]
    public async Task OutboxSender_WithoutTheLease_SendsNothing()
    {
        _store.Add("orders");
        _store.LeaseHolder = "another instance";
        var outboxSender = CreateOutboxSender();

        var sent = await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(sent, Is.EqualTo(0));
        Assert.That(_transport.Tried, Is.Empty);
    }

    [Test]
    public async Task OutboxSender_WhenItLosesTheLease_StopsTheRound()
    {
        _store.Add("orders", subject: "o1");
        _store.Add("orders", subject: "o2");
        // The send takes more than half of the lease, so the sender renews before o2 and finds the lease taken.
        _transport.AfterSend = _ =>
        {
            _time.Advance(TimeSpan.FromSeconds(61));
            _store.LeaseHolder = "another instance";
        };
        var outboxSender = CreateOutboxSender();

        var sent = await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(sent, Is.EqualTo(1));
        Assert.That(_transport.Sent.Select(m => m.Subject), Is.EqualTo(new[] { "o1" }));
    }

    [Test]
    public async Task OutboxSender_WhileMoreThanHalfOfTheLeaseIsLeft_DoesNotRenewIt()
    {
        _store.Add("orders", subject: "o1");
        _store.Add("orders", subject: "o2");
        _store.Add("orders", subject: "o3");
        _transport.AfterSend = _ => _time.Advance(TimeSpan.FromSeconds(20));
        var outboxSender = CreateOutboxSender();

        await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(_transport.Sent, Has.Count.EqualTo(3));
        Assert.That(_store.LeaseCalls, Is.EqualTo(1), "Only the start of the round takes the lease. 40 seconds is less than half of 2 minutes.");
        Assert.That(_store.LeaseHolder, Is.EqualTo(outboxSender.Holder));
    }

    [Test]
    public async Task OutboxSender_WhenHalfOfTheLeaseHasPassed_RenewsItBeforeTheNextMessage()
    {
        _store.Add("orders", subject: "o1");
        _store.Add("orders", subject: "o2");
        _store.Add("orders", subject: "o3");
        _transport.AfterSend = _ => _time.Advance(TimeSpan.FromSeconds(61));
        var outboxSender = CreateOutboxSender();

        await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(_transport.Sent, Has.Count.EqualTo(3));
        Assert.That(_store.LeaseCalls, Is.EqualTo(3), "The start of the round, then before o2 and before o3.");
    }

    [Test]
    public async Task OutboxSender_AnErrorThatIsFinal_MarksTheRowAsFailedAtOnceAndLetsTheKeyGo()
    {
        var broken = _store.Add("orders", subject: "o1");
        _store.Add("orders", subject: "o2");
        _transport.FailForSubject("o1");
        var outboxSender = CreateOutboxSender(options => options.IsFinalError = exception => exception is InvalidOperationException);

        await outboxSender.SendPendingAsync(CancellationToken.None);
        Assert.That(broken.FailedAt, Is.EqualTo(Start));
        Assert.That(broken.AttemptCount, Is.EqualTo(1));
        Assert.That(broken.NextAttemptAt, Is.Null);

        await outboxSender.SendPendingAsync(CancellationToken.None);
        Assert.That(_transport.Sent.Select(m => m.Subject), Is.EqualTo(new[] { "o2" }));
    }

    [Test]
    public async Task OutboxSender_AnErrorThatIsNotFinal_IsTriedAgain()
    {
        var broken = _store.Add("orders");
        _transport.FailFor("orders");
        var outboxSender = CreateOutboxSender(options => options.IsFinalError = exception => exception is TimeoutException);

        await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(broken.FailedAt, Is.Null);
        Assert.That(broken.NextAttemptAt, Is.EqualTo(Start + TimeSpan.FromSeconds(5)));
    }

    [Test]
    public async Task OutboxSender_WhenIsFinalErrorThrows_TriesAgainAndLogsAWarning()
    {
        var broken = _store.Add("orders");
        _transport.FailFor("orders");
        var logger = new ListLogger<OutboxSender>();
        var outboxSender = CreateOutboxSender(options => options.IsFinalError = _ => throw new FormatException("bad check"), logger);

        await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(broken.FailedAt, Is.Null);
        Assert.That(broken.AttemptCount, Is.EqualTo(1));
        Assert.That(logger.Lines.Any(line => line.Level == LogLevel.Warning && line.Text.Contains("IsFinalError")), Is.True);
    }

    [Test]
    public async Task PendingAge_ABlockedKey_KeepsGrowingWhileTheRowWaitsForItsNextTry()
    {
        _store.Add("orders", subject: "o1");
        _store.Add("orders", subject: "o2");
        _transport.FailForSubject("o1");
        var outboxSender = CreateOutboxSender(options => options.MaxAttempts = null);

        await outboxSender.SendPendingAsync(CancellationToken.None);
        _time.Advance(TimeSpan.FromSeconds(3));
        await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(_store.Items[0].NextAttemptAt, Is.GreaterThan(_time.GetUtcNow()), "The store did not hand out the row in the second round.");
        Assert.That(ReadPendingAge(), Is.EqualTo(3).Within(0.001));
    }

    [Test]
    public async Task PendingAge_AfterTheBlockedRowWent_DropsToZero()
    {
        _store.Add("orders", subject: "o1");
        _transport.FailForSubject("o1");
        var outboxSender = CreateOutboxSender();
        await outboxSender.SendPendingAsync(CancellationToken.None);

        _transport.StopFailing();
        _time.Advance(TimeSpan.FromSeconds(10));
        await outboxSender.SendPendingAsync(CancellationToken.None);
        Assert.That(_transport.Sent.Select(m => m.Subject), Is.EqualTo(new[] { "o1" }));

        await outboxSender.SendPendingAsync(CancellationToken.None);
        Assert.That(ReadPendingAge(), Is.EqualTo(0));
    }

    [Test]
    public async Task PendingAge_WithoutTheLease_IsNotReported()
    {
        _store.Add("orders");
        var outboxSender = CreateOutboxSender();
        await outboxSender.SendPendingAsync(CancellationToken.None);
        _store.LeaseHolder = "another instance";

        await outboxSender.SendPendingAsync(CancellationToken.None);

        Assert.That(ReadPendingAgeValues(), Is.Empty);
    }

    [Test]
    public async Task RunRound_AfterAFullBatchThatWasSent_StartsTheNextRoundAtOnce()
    {
        _store.Add("orders", subject: "o1");
        _store.Add("orders", subject: "o2");
        _store.Add("orders", subject: "o3");
        var outboxSender = CreateOutboxSender(options => options.BatchSize = 2);

        Assert.That(await outboxSender.RunRoundAsync(CancellationToken.None), Is.True, "A full batch went out.");
        Assert.That(await outboxSender.RunRoundAsync(CancellationToken.None), Is.False, "The last batch was not full.");
        Assert.That(_transport.Sent, Has.Count.EqualTo(3));
    }

    [Test]
    public async Task RunRound_AfterAFullBatchWithAFailure_WaitsThePollInterval()
    {
        _store.Add("orders", subject: "o1");
        _store.Add("payments", subject: "p1");
        _transport.FailFor("orders");
        var outboxSender = CreateOutboxSender(options => options.BatchSize = 2);

        Assert.That(await outboxSender.RunRoundAsync(CancellationToken.None), Is.False);
        Assert.That(_transport.Sent.Select(m => m.Subject), Is.EqualTo(new[] { "p1" }));
    }

    [Test]
    public async Task RoundAge_WhenRoundsThrow_KeepsGrowing()
    {
        var outboxSender = CreateOutboxSender();
        await outboxSender.RunRoundAsync(CancellationToken.None);
        _store.Throw = new InvalidOperationException("The database is down.");

        _time.Advance(TimeSpan.FromSeconds(30));
        Assert.That(await outboxSender.RunRoundAsync(CancellationToken.None), Is.False);
        _time.Advance(TimeSpan.FromSeconds(30));
        await outboxSender.RunRoundAsync(CancellationToken.None);

        Assert.That(ReadRoundAge(), Is.EqualTo(60));
    }

    [Test]
    public async Task RoundAge_AfterARoundThatEnds_StartsAgainAtZero()
    {
        var outboxSender = CreateOutboxSender();
        await outboxSender.RunRoundAsync(CancellationToken.None);
        _time.Advance(TimeSpan.FromSeconds(30));
        Assert.That(ReadRoundAge(), Is.EqualTo(30));

        await outboxSender.RunRoundAsync(CancellationToken.None);

        Assert.That(ReadRoundAge(), Is.EqualTo(0));
    }

    [TestCase(1, 5)]
    [TestCase(2, 10)]
    [TestCase(3, 20)]
    [TestCase(6, 160)]
    [TestCase(7, 300)]
    [TestCase(15, 300)]
    [TestCase(int.MaxValue, 300)]
    public void RetryDelay_DoublesFromThePollIntervalUpToTheMaximum(int attemptCount, int expectedSeconds)
    {
        var delay = OutboxSender.RetryDelay(attemptCount, new CatOutboxOptions());

        Assert.That(delay, Is.EqualTo(TimeSpan.FromSeconds(expectedSeconds)));
    }

    [Test]
    public void RetryDelay_WithTheDefaults_GivesUpAfterAbout45Minutes()
    {
        var options = new CatOutboxOptions();
        var total = Enumerable.Range(1, options.MaxAttempts!.Value - 1)
            .Aggregate(TimeSpan.Zero, (sum, attempt) => sum + OutboxSender.RetryDelay(attempt, options));

        Assert.That(total.TotalMinutes, Is.EqualTo(45).Within(1));
    }

    [Test]
    public void AddCatOutbox_RejectsAMaxAttemptsBelowOne()
    {
        var services = new ServiceCollection();
        services.AddCatOutbox(options => options.MaxAttempts = 0);
        using var provider = services.BuildServiceProvider();

        Assert.Throws<OptionsValidationException>(() => _ = provider.GetRequiredService<IOptions<CatOutboxOptions>>().Value);
    }

    // IStartupValidator runs the checks of ValidateOnStart, as the host does at startup. .NET 11 marks it obsolete
    // in favor of IAsyncStartupValidator, which .NET 10 does not have, and this project tests both.
#pragma warning disable SYSLIB0066
    [Test]
    public void AddCatOutbox_ChecksTheSettingsAtStartup()
    {
        var services = new ServiceCollection();
        services.AddCatOutbox(options => options.BatchSize = 0);
        using var provider = services.BuildServiceProvider();

        var exception = Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IStartupValidator>().Validate());
        Assert.That(exception!.Message, Does.Contain("BatchSize"));
    }

    [Test]
    public void AddCatOutbox_PassesTheStartupCheckWithTheDefaults()
    {
        var services = new ServiceCollection();
        services.AddCatOutbox();
        using var provider = services.BuildServiceProvider();

        Assert.DoesNotThrow(() => provider.GetRequiredService<IStartupValidator>().Validate());
    }
#pragma warning restore SYSLIB0066

    [TestCase(0, 120)]
    [TestCase(-1, 120)]
    [TestCase(300, 0)]
    [TestCase(300, -1)]
    public void AddCatOutbox_RejectsAMaxRetryDelayOrLeaseDurationOfZeroOrLess(int maxRetryDelaySeconds, int leaseDurationSeconds)
    {
        var services = new ServiceCollection();
        services.AddCatOutbox(options =>
        {
            options.MaxRetryDelay = TimeSpan.FromSeconds(maxRetryDelaySeconds);
            options.LeaseDuration = TimeSpan.FromSeconds(leaseDurationSeconds);
        });
        using var provider = services.BuildServiceProvider();

        Assert.Throws<OptionsValidationException>(() => _ = provider.GetRequiredService<IOptions<CatOutboxOptions>>().Value);
    }

    [Test]
    public void AddCatOutbox_AcceptsAPollIntervalLongerThanTheOtherDefaults()
    {
        var services = new ServiceCollection();
        services.AddCatOutbox(options => options.PollInterval = TimeSpan.FromMinutes(10));
        using var provider = services.BuildServiceProvider();

        Assert.That(provider.GetRequiredService<IOptions<CatOutboxOptions>>().Value.PollInterval, Is.EqualTo(TimeSpan.FromMinutes(10)));
    }

    [Test]
    public void RetryDelay_WithAPollIntervalLongerThanTheMaximum_WaitsTheMaximum()
    {
        var options = new CatOutboxOptions { PollInterval = TimeSpan.FromMinutes(10) };

        Assert.That(OutboxSender.RetryDelay(1, options), Is.EqualTo(TimeSpan.FromMinutes(5)));
    }

    [Test]
    public void OutboxCreatedAt_WithTheSameClockTime_GivesWholeMicrosecondsThatAlwaysGoUp()
    {
        // A time far ahead, so the counter that other tests share does not hold a later time.
        var now = new DateTimeOffset(2999, 1, 1, 8, 0, 0, TimeSpan.Zero).AddTicks(7);

        var times = Enumerable.Range(0, 5).Select(_ => Cat.Outbox.EFCore.OutboxCreatedAt.Next(now)).ToList();

        Assert.That(times, Is.Ordered.Ascending);
        Assert.That(times.Distinct().Count(), Is.EqualTo(5));
        Assert.That(times.All(time => time.UtcTicks % 10 == 0), Is.True);
        Assert.That(times[1] - times[0], Is.EqualTo(TimeSpan.FromTicks(10)));
    }

    [Test]
    public void OutboxCreatedAt_WithALaterClockTime_FollowsTheClock()
    {
        var first = Cat.Outbox.EFCore.OutboxCreatedAt.Next(new DateTimeOffset(3000, 1, 1, 8, 0, 0, TimeSpan.Zero));
        var later = Cat.Outbox.EFCore.OutboxCreatedAt.Next(new DateTimeOffset(3000, 1, 1, 9, 0, 0, TimeSpan.Zero));

        Assert.That(later - first, Is.EqualTo(TimeSpan.FromHours(1)));
    }

    [Test]
    public void CatOutboxOptions_HaveTheDecidedDefaults()
    {
        var options = new CatOutboxOptions();

        Assert.That(options.OrderScope, Is.EqualTo(CatOutboxOrderScope.PerEntitySession));
        Assert.That(options.MaxAttempts, Is.EqualTo(15));
        Assert.That(options.MaxRetryDelay, Is.EqualTo(TimeSpan.FromMinutes(5)));
        Assert.That(options.LeaseDuration, Is.EqualTo(TimeSpan.FromMinutes(2)));
    }

    private OutboxSender CreateOutboxSender(Action<CatOutboxOptions>? configure = null, ILogger<OutboxSender>? logger = null)
    {
        var options = new CatOutboxOptions();
        configure?.Invoke(options);
        return new OutboxSender(_provider.GetRequiredService<IServiceScopeFactory>(), Options.Create(options), _time,
            logger ?? NullLogger<OutboxSender>.Instance);
    }

    private static double ReadRoundAge()
    {
        var values = new List<double>();
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, meterListener) =>
        {
            if (instrument.Meter.Name == CatOutboxTelemetry.SourceName && instrument.Name == CatOutboxTelemetry.RoundAgeName)
            {
                meterListener.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<double>((_, value, _, _) => values.Add(value));
        listener.Start();
        listener.RecordObservableInstruments();
        return values.Single();
    }

    private static double ReadPendingAge() => ReadPendingAgeValues().Single();

    private static List<double> ReadPendingAgeValues()
    {
        var values = new List<double>();
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, meterListener) =>
        {
            if (instrument.Meter.Name == CatOutboxTelemetry.SourceName && instrument.Name == CatOutboxTelemetry.PendingAgeName)
            {
                meterListener.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<double>((_, value, _, _) => values.Add(value));
        listener.Start();
        listener.RecordObservableInstruments();
        return values;
    }

    /// <summary>
    /// A logger that keeps every line, so a test can check what was logged.
    /// </summary>
    private sealed class ListLogger<T> : ILogger<T>
    {
        public List<(LogLevel Level, string Text)> Lines { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => Lines.Add((logLevel, formatter(state, exception)));
    }

    /// <summary>
    /// A store in memory with the same rules as the EF Core store, so the sender can be tested without a database.
    /// </summary>
    private sealed class InMemoryOutboxStore : ICatOutboxStore
    {
        public List<StoredItem> Items { get; } = [];

        public string? LeaseHolder { get; set; }

        public int LeaseCalls { get; private set; }

        /// <summary>
        /// An exception that the lease call throws, as a store does when the database is down.
        /// </summary>
        public Exception? Throw { get; set; }

        public StoredItem Add(string entityName, string subject = "s", string? sessionId = null)
        {
            var item = new StoredItem
            {
                Id = Guid.NewGuid(),
                CreatedAt = Start.AddTicks(Items.Count),
                Message = new CatOutgoingMessage { EntityName = entityName, Subject = subject, SessionId = sessionId, MessageId = Guid.NewGuid() }
            };
            Items.Add(item);
            return item;
        }

        public Task AddAsync(CatOutgoingMessage message, CancellationToken cancellationToken = default)
        {
            Items.Add(new StoredItem { Id = Guid.NewGuid(), CreatedAt = Start.AddTicks(Items.Count), Message = message });
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<CatOutboxItem>> GetPendingAsync(int maxCount, CatOutboxOrderScope orderScope, DateTimeOffset now,
            CancellationToken cancellationToken = default)
        {
            var pending = Items.Where(i => i.SentAt is null && i.FailedAt is null).ToList();
            var due = pending
                .Where(i => i.NextAttemptAt is null || i.NextAttemptAt <= now)
                .Where(i => !pending.Any(older => older.AttemptCount > 0 && older.CreatedAt < i.CreatedAt && SameKey(older, i, orderScope)))
                .OrderBy(i => i.CreatedAt)
                .Take(maxCount)
                .Cast<CatOutboxItem>()
                .ToList();
            return Task.FromResult<IReadOnlyList<CatOutboxItem>>(due);
        }

        private static bool SameKey(StoredItem a, StoredItem b, CatOutboxOrderScope orderScope) => orderScope switch
        {
            CatOutboxOrderScope.Global => true,
            CatOutboxOrderScope.None => false,
            _ => a.Message.EntityName == b.Message.EntityName && a.Message.SessionId == b.Message.SessionId
        };

        public Task MarkSentAsync(Guid id, CancellationToken cancellationToken = default)
        {
            Find(id).SentAt = Start;
            return Task.CompletedTask;
        }

        public Task RecordFailedAttemptAsync(Guid id, string error, DateTimeOffset nextAttemptAt, CancellationToken cancellationToken = default)
        {
            var item = Find(id);
            item.AttemptCount++;
            item.LastError = error;
            item.NextAttemptAt = nextAttemptAt;
            return Task.CompletedTask;
        }

        public Task MarkFailedAsync(Guid id, string error, DateTimeOffset failedAt, CancellationToken cancellationToken = default)
        {
            var item = Find(id);
            item.AttemptCount++;
            item.LastError = error;
            item.FailedAt = failedAt;
            item.NextAttemptAt = null;
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<CatOutboxFailedItem>> GetFailedAsync(int maxCount, int skip = 0, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CatOutboxFailedItem>>([]);

        public Task<IReadOnlyList<CatOutboxRetryingItem>> GetRetryingAsync(int maxCount, int skip = 0, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CatOutboxRetryingItem>>([]);

        public Task<bool> RetryFailedAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(false);

        public Task<int> RetryAllFailedAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);

        public Task<int> DeleteOlderThanAsync(DateTimeOffset sentBefore, CancellationToken cancellationToken = default) => Task.FromResult(0);

        public Task<int> DeleteFailedOlderThanAsync(DateTimeOffset failedBefore, CancellationToken cancellationToken = default) => Task.FromResult(0);

        public Task<bool> TryAcquireLeaseAsync(string holder, TimeSpan duration, CancellationToken cancellationToken = default)
        {
            LeaseCalls++;
            if (Throw is not null)
            {
                throw Throw;
            }

            if (LeaseHolder is not null && LeaseHolder != holder)
            {
                return Task.FromResult(false);
            }

            LeaseHolder = holder;
            return Task.FromResult(true);
        }

        public Task ReleaseLeaseAsync(string holder, CancellationToken cancellationToken = default)
        {
            if (LeaseHolder == holder) LeaseHolder = null;
            return Task.CompletedTask;
        }

        private StoredItem Find(Guid id) => Items.Single(i => i.Id == id);
    }

    public class StoredItem : CatOutboxItem
    {
        public DateTimeOffset? SentAt { get; set; }

        public DateTimeOffset? NextAttemptAt { get; set; }

        public DateTimeOffset? FailedAt { get; set; }

        public string? LastError { get; set; }
    }
}

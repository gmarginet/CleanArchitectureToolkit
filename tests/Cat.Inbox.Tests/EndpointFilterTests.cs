using Cat.Inbox.Abstractions;
using Cat.Inbox.AspNetCore;
using Cat.Inbox.AspNetCore.Extensions;
using System.Diagnostics.Metrics;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Cat.Inbox.Tests;

/// <summary>
/// The endpoint filter on the real EF Core store, on SQLite.
/// </summary>
[TestFixture]
[NonParallelizable]
public class EndpointFilterTests
{
    private const string Route = "POST /webhooks/refund";

    private InboxTestDatabase _database = null!;
    private RecordingLogger _logger = null!;
    private MeterListener _listener = null!;
    private List<(string Route, string Outcome)> _repeats = null!;

    [SetUp]
    public void SetUp()
    {
        _logger = new RecordingLogger();
        _database = new InboxTestDatabase(services => services.AddSingleton<ILoggerFactory>(new RecordingLoggerFactory(_logger)));

        _repeats = [];
        _listener = new MeterListener
        {
            InstrumentPublished = (instrument, listener) =>
            {
                if (instrument.Meter.Name == CatInboxTelemetry.SourceName && instrument.Name == CatInboxTelemetry.RepeatsName)
                {
                    listener.EnableMeasurementEvents(instrument);
                }
            }
        };
        _listener.SetMeasurementEventCallback<long>((_, _, tags, _) =>
        {
            var route = "";
            var outcome = "";
            foreach (var tag in tags)
            {
                if (tag.Key == "route")
                {
                    route = (string)tag.Value!;
                }
                else if (tag.Key == "outcome")
                {
                    outcome = (string)tag.Value!;
                }
            }

            lock (_repeats)
            {
                _repeats.Add((route, outcome));
            }
        });
        _listener.Start();
    }

    [TearDown]
    public void TearDown()
    {
        _listener.Dispose();
        _database.Dispose();
    }

    /// <summary>
    /// Runs the filter in a scope of its own, as a request does. The endpoint gets the context of that scope.
    /// </summary>
    private async Task<(object? Result, int Calls)> RunAsync(string? id, Func<InboxTestContext, Task<object?>>? endpoint = null,
        int repeatStatus = 200, string path = "/webhooks/refund", Action<InboxTestContext>? beforeFilter = null)
    {
        using var scope = _database.Provider.CreateScope();
        var http = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
        http.Request.Method = "POST";
        http.Request.Path = path;
        var context = scope.ServiceProvider.GetRequiredService<InboxTestContext>();
        beforeFilter?.Invoke(context);
        var calls = 0;
        var result = await CatInboxEndpointFilter.InvokeAsync(new DefaultEndpointFilterInvocationContext(http), async _ =>
        {
            calls++;
            return endpoint == null ? Results.Ok() : await endpoint(context);
        }, _ => id, "the test id", repeatStatus, TimeSpan.FromMinutes(5));
        return (result, calls);
    }

    private static async Task<object?> SavePaymentAsync(InboxTestContext context)
    {
        context.Add(new Payment { Id = Guid.NewGuid(), Note = "refund" });
        await context.SaveChangesAsync();
        return Results.Ok();
    }

    private static int StatusOf(object? result) => ((IStatusCodeHttpResult)result!).StatusCode!.Value;

    [Test]
    public async Task AFirstCall_SavesTheMarkWithTheWorkAndPutsTheRouteInTheKey()
    {
        var (_, calls) = await RunAsync("evt-1", SavePaymentAsync);

        var row = (await _database.RowsAsync()).Single();
        Assert.That(calls, Is.EqualTo(1));
        Assert.That(row.MessageId, Is.EqualTo(Route + "|evt-1"));
        Assert.That(row.MessageType, Is.EqualTo(Route));
        Assert.That(row.ClaimExpiresAt, Is.Null, "Handled.");
        Assert.That(await _database.PaymentsAsync(), Is.EqualTo(1));
        Assert.That(_logger.Entries, Is.Empty);
        Assert.That(_repeats, Is.Empty, "A first call is no repeat.");
    }

    [Test]
    public async Task ARepeatedCall_IsSkippedAndAnswersTheRepeatStatusWithNoBody()
    {
        await RunAsync("evt-1", SavePaymentAsync);

        var (result, calls) = await RunAsync("evt-1", SavePaymentAsync, repeatStatus: 204);

        Assert.That(calls, Is.Zero);
        Assert.That(StatusOf(result), Is.EqualTo(204));
        Assert.That(await _database.PaymentsAsync(), Is.EqualTo(1));
        Assert.That(_repeats, Is.EqualTo(new[] { (Route, CatInboxTelemetry.OutcomeSkipped) }));
        Assert.That(_logger.Entries.Single(), Is.EqualTo((LogLevel.Debug,
            "The call POST /webhooks/refund with the inbox id evt-1 was handled before, so it is skipped with the status 204.")));
    }

    [Test]
    public async Task ARepeatedCall_AnswersOkByDefault()
    {
        await RunAsync("evt-1");

        var (result, _) = await RunAsync("evt-1");

        Assert.That(StatusOf(result), Is.EqualTo(200));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("  ")]
    public async Task ACallWithoutAnId_IsHandledWithoutTheInboxAndLogsAWarning(string? id)
    {
        var (_, calls) = await RunAsync(id);

        Assert.That(calls, Is.EqualTo(1));
        Assert.That(await _database.RowsAsync(), Is.Empty);
        Assert.That(_logger.Entries.Single(), Is.EqualTo((LogLevel.Warning, "The call POST /webhooks/refund has no inbox id in the test id, so it is handled without the inbox. Check the name of the header or the provider.")));
    }

    [Test]
    public async Task AnEndpointThatSavesNothing_StillGetsItsMark_SoARepeatIsSkipped()
    {
        await RunAsync("evt-1");

        var (_, calls) = await RunAsync("evt-1");

        Assert.That(calls, Is.Zero);
        Assert.That((await _database.RowsAsync()).Single().ClaimExpiresAt, Is.Null);
    }

    [Test]
    public async Task AnEndpointThatAnswersAFailure_ReleasesTheClaimAndSavesNothing_SoTheRetryRuns()
    {
        var (failed, _) = await RunAsync("evt-1", context =>
        {
            context.Add(new Payment { Id = Guid.NewGuid() });
            return Task.FromResult<object?>(Results.BadRequest());
        });

        var (retried, calls) = await RunAsync("evt-1", SavePaymentAsync);

        Assert.That(StatusOf(failed), Is.EqualTo(400));
        Assert.That(StatusOf(retried), Is.EqualTo(200));
        Assert.That(calls, Is.EqualTo(1));
        Assert.That(await _database.PaymentsAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task AnEndpointThatSavedAndThenFailed_ReleasesTheMarkedRow_SoTheRetryRuns()
    {
        await RunAsync("evt-1", async context =>
        {
            await SavePaymentAsync(context);
            return Results.Problem();
        });

        var (_, calls) = await RunAsync("evt-1");

        Assert.That(calls, Is.EqualTo(1));
    }

    [Test]
    public async Task AnEndpointThatThrows_ReleasesTheClaim_SoTheRetryRuns()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => RunAsync("evt-1", _ => throw new InvalidOperationException("boom")));

        var (_, calls) = await RunAsync("evt-1");

        Assert.That(calls, Is.EqualTo(1));
        Assert.That(_repeats, Is.EqualTo(new[] { (Route, CatInboxTelemetry.OutcomeRetried) }));
        Assert.That(_logger.Entries.Single(), Is.EqualTo((LogLevel.Debug,
            "The call POST /webhooks/refund with the inbox id evt-1 failed before, so this copy retries it.")));
    }

    [Test]
    public async Task AFailureInsideATypedUnion_ReleasesTheClaim()
    {
        await RunAsync("evt-1", _ => Task.FromResult<object?>((Results<Ok, BadRequest>)TypedResults.BadRequest()));

        var (_, calls) = await RunAsync("evt-1");

        Assert.That(calls, Is.EqualTo(1));
    }

    [Test]
    public async Task ASuccessInsideATypedUnion_MarksTheCall()
    {
        await RunAsync("evt-1", _ => Task.FromResult<object?>((Results<Ok, BadRequest>)TypedResults.Ok()));

        var (_, calls) = await RunAsync("evt-1");

        Assert.That(calls, Is.Zero);
    }

    [Test]
    public async Task TheSameIdOnTwoEndpoints_RunsBoth()
    {
        var (_, refund) = await RunAsync("evt-1", path: "/webhooks/refund");
        var (_, payout) = await RunAsync("evt-1", path: "/webhooks/payout");

        Assert.That(refund + payout, Is.EqualTo(2));
        Assert.That((await _database.RowsAsync()).Select(row => row.MessageId),
            Is.EquivalentTo(new[] { "POST /webhooks/refund|evt-1", "POST /webhooks/payout|evt-1" }));
    }

    [Test]
    public async Task AKeyLongerThanTheColumn_IsStoredAsItsHash()
    {
        var id = new string('x', 200);

        await RunAsync(id);
        var (_, calls) = await RunAsync(id);

        var row = (await _database.RowsAsync()).Single();
        Assert.That(calls, Is.Zero);
        Assert.That(row.MessageId, Does.StartWith("sha256:").And.Length.EqualTo(71));
        Assert.That(row.MessageType, Is.EqualTo(Route));
    }

    [Test]
    public void InboxKeyOf_KeepsAKeyThatFitsAndHashesALongerOne()
    {
        var fits = CatInboxEndpointFilter.InboxKeyOf(Route, new string('a', 128 - Route.Length - 1));
        var longer = CatInboxEndpointFilter.InboxKeyOf(Route, new string('a', 128 - Route.Length));

        Assert.That(fits, Has.Length.EqualTo(128).And.StartWith(Route + "|"));
        Assert.That(longer, Has.Length.EqualTo(71).And.StartWith("sha256:"));
        Assert.That(CatInboxEndpointFilter.InboxKeyOf(Route, new string('a', 128 - Route.Length)), Is.EqualTo(longer));
    }

    [Test]
    public async Task ACopyWhileTheClaimRuns_GetsAConflictAndDoesNotRun()
    {
        using (var scope = _database.Provider.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<ICatInboxStore>().ClaimAsync(Route + "|evt-1", Route, "first", TimeSpan.FromMinutes(5));
        }

        var (result, calls) = await RunAsync("evt-1");

        Assert.That(calls, Is.Zero);
        Assert.That(StatusOf(result), Is.EqualTo(409));
        Assert.That(_repeats, Is.EqualTo(new[] { (Route, CatInboxTelemetry.OutcomeBusy) }));
        Assert.That(_logger.Entries.Single(), Is.EqualTo((LogLevel.Information,
            "The call POST /webhooks/refund with the inbox id evt-1 is handled by another copy right now, so it gets 409 Conflict.")));
    }

    [Test]
    public async Task ACopyThatTakesOverAClaimThatRanOut_RunsTheWorkAndLogsAWarning()
    {
        // SQLite cannot compare times in the database, so a store stands in for a claim that ran out.
        using var services = new ServiceCollection()
            .AddSingleton<ICatInboxStore>(new RanOutStore())
            .AddSingleton<ILoggerFactory>(new RecordingLoggerFactory(_logger))
            .BuildServiceProvider();
        var http = new DefaultHttpContext { RequestServices = services };
        http.Request.Method = "POST";
        http.Request.Path = "/webhooks/refund";
        var calls = 0;

        await CatInboxEndpointFilter.InvokeAsync(new DefaultEndpointFilterInvocationContext(http), _ =>
        {
            calls++;
            return ValueTask.FromResult<object?>(Results.Ok());
        }, _ => "evt-1", "the test id", 200, TimeSpan.FromMinutes(5));

        Assert.That(calls, Is.EqualTo(1));
        Assert.That(_repeats, Is.EqualTo(new[] { (Route, CatInboxTelemetry.OutcomeTakenOver) }));
        var warning = _logger.Entries.Single();
        Assert.That(warning.Level, Is.EqualTo(LogLevel.Warning));
        Assert.That(warning.Message, Does.Contain("evt-1").And.Contain("ran out"));
    }

    /// <summary>
    /// A store whose claim is held by a copy that crashed, and whose claim ran out.
    /// </summary>
    private sealed class RanOutStore : ICatInboxStore
    {
        public Task<bool> ExistsAsync(string messageId, CancellationToken cancellationToken = default) => Task.FromResult(false);

        public void Add(string messageId, string messageType)
        {
        }

        public Task<CatInboxClaimResult> ClaimAsync(string messageId, string messageType, string holder, TimeSpan? claimDuration,
            CancellationToken cancellationToken = default) => Task.FromResult(CatInboxClaimResult.Held);

        public Task<CatInboxTakeOverResult> TakeOverAsync(string messageId, string holder, TimeSpan? claimDuration, CatInboxTakeOverRule rule,
            CancellationToken cancellationToken = default) => Task.FromResult(CatInboxTakeOverResult.TakenOver);

        public void MarkHandled(string messageId)
        {
        }

        public Task ReleaseAsync(string messageId, string holder, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<bool> SavePendingAsync(CancellationToken cancellationToken = default) => Task.FromResult(false);

        public Task<int> DeleteOlderThanAsync(DateTimeOffset handledBefore, CancellationToken cancellationToken = default) => Task.FromResult(0);
    }

    [Test]
    public async Task OtherChangesPendingBeforeTheClaim_ThrowAndNameThem()
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            RunAsync("evt-1", beforeFilter: context => context.Add(new Payment { Id = Guid.NewGuid() })));

        Assert.That(exception!.Message, Does.Contain("Payment (Added)").And.Contain("put the inbox filter earlier"));
    }

    private async Task<(WebApplication App, HttpClient Client)> StartAsync(Action<WebApplication> map)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        _database.AddTo(builder.Services);
        var app = builder.Build();
        map(app);
        await app.StartAsync();
        return (app, new HttpClient { BaseAddress = new Uri(app.Urls.Single()) });
    }

    [Test]
    public async Task TheHeaderOverload_SkipsTheSecondCallWithTheSameHeader()
    {
        var calls = 0;
        var (app, client) = await StartAsync(a => a.MapPost("/hook", async (InboxTestContext db) =>
        {
            calls++;
            await SavePaymentAsync(db);
            return Results.Ok();
        }).WithCatInbox("webhook-id", StatusCodes.Status204NoContent));
        await using var appScope = app;
        using var clientScope = client;

        var first = await Post(client, "evt-7");
        var second = await Post(client, "evt-7");
        var other = await Post(client, "evt-8");

        Assert.That(first, Is.EqualTo(200));
        Assert.That(second, Is.EqualTo(204));
        Assert.That(other, Is.EqualTo(200));
        Assert.That(calls, Is.EqualTo(2));
        Assert.That((await _database.RowsAsync()).Select(row => row.MessageId),
            Is.EquivalentTo(new[] { "POST /hook|evt-7", "POST /hook|evt-8" }));
    }

    [Test]
    public async Task TheArgumentOverload_ReadsTheIdFromTheBoundBody()
    {
        var calls = 0;
        var (app, client) = await StartAsync(a => a.MapPost("/hook", (RefundEvent body) =>
        {
            calls++;
            return Results.Ok();
        }).WithCatInbox((RefundEvent e) => e.EventId));
        await using var appScope = app;
        using var clientScope = client;

        var first = await client.PostAsJsonAsync("/hook", new RefundEvent("evt-9"));
        var second = await client.PostAsJsonAsync("/hook", new RefundEvent("evt-9"));

        Assert.That((int)first.StatusCode, Is.EqualTo(200));
        Assert.That((int)second.StatusCode, Is.EqualTo(200));
        Assert.That(calls, Is.EqualTo(1));
        Assert.That((await _database.RowsAsync()).Single().MessageId, Is.EqualTo("POST /hook|evt-9"));
    }

    private static async Task<int> Post(HttpClient client, string id)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/hook");
        request.Headers.Add("webhook-id", id);
        using var response = await client.SendAsync(request);
        return (int)response.StatusCode;
    }

    [Test]
    public void TheHeaderOverload_NeedsAHeaderName()
    {
        Assert.Throws<ArgumentException>(() => new NoOpBuilder().WithCatInbox(" "));
    }

    [Test]
    public void BothOverloads_NeedAClaimDurationLongerThanZero()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new NoOpBuilder().WithCatInbox("webhook-id", claimDuration: TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new NoOpBuilder().WithCatInbox((RefundEvent e) => e.EventId, claimDuration: TimeSpan.FromSeconds(-1)));
    }

    private sealed record RefundEvent(string EventId);

    private sealed class NoOpBuilder : IEndpointConventionBuilder
    {
        public void Add(Action<EndpointBuilder> convention)
        {
        }

        public void Finally(Action<EndpointBuilder> finallyConvention)
        {
        }
    }

    private sealed class RecordingLogger : ILogger
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, formatter(state, exception)));
    }

    private sealed class RecordingLoggerFactory(RecordingLogger logger) : ILoggerFactory
    {
        public void AddProvider(ILoggerProvider provider)
        {
        }

        // Only the logs of the filter. EF Core logs to the same factory.
        public ILogger CreateLogger(string categoryName) =>
            categoryName == "Cat.Inbox.AspNetCore" ? logger : Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance;

        public void Dispose()
        {
        }
    }
}

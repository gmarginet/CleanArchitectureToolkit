using System.Diagnostics.Metrics;
using Cat.Responses;
using Cat.Scheduling.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;

namespace Cat.Scheduling.Tests;

[TestFixture]
public class SchedulerServiceTests
{
    private ProcessorState _state = null!;
    private FakeTimeProvider _clock = null!;
    private InMemoryJobClaimStore _store = null!;

    [SetUp]
    public void SetUp()
    {
        _state = new ProcessorState();
        _clock = TestHost.NewClock();
        _store = new InMemoryJobClaimStore();
    }

    [Test]
    public async Task Job_RunsAtEveryDueTime()
    {
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), store: _store);
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(5), () => _state.Calls >= 3);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(_state.Calls, Is.GreaterThanOrEqualTo(3));
        Assert.That(_state.Requests, Is.All.TypeOf<PingRequest>());
    }

    [Test]
    public async Task Job_NothingRunsBeforeTheDueTime()
    {
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "5 0 * * *"), store: _store);
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromHours(1), () => false, TimeSpan.FromMinutes(5));
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(_state.Calls, Is.EqualTo(0));
    }

    [Test]
    public async Task Job_DueTimeInItsTimeZone_RunsAtTheRightMoment()
    {
        // Amsterdam is one hour ahead of UTC in November, so 11:30 there is 10:30 UTC. The clock starts at 10:00 UTC.
        using var provider = TestHost.Build(_state, _clock,
            builder => builder.Job<PingRequest>("ping", "30 11 * * *", options => options.TimeZoneId = "Europe/Amsterdam"), store: _store);
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromHours(1), () => _state.Calls >= 1, TimeSpan.FromMinutes(1));
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(_state.Calls, Is.EqualTo(1));
        Assert.That(_clock.GetUtcNow(), Is.GreaterThanOrEqualTo(new DateTimeOffset(2026, 11, 13, 10, 30, 0, TimeSpan.Zero)));
    }

    [Test]
    public async Task Job_Disabled_NeverRuns()
    {
        var configuration = TestHost.Configuration(("CatScheduling:Jobs:ping:Enabled", "false"));
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), configuration, _store);
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(3), () => _state.Calls > 0);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(_state.Calls, Is.EqualTo(0));
    }

    [Test]
    public async Task Job_Disabled_CanStillBeRunByTheRunner()
    {
        var configuration = TestHost.Configuration(("CatScheduling:Jobs:ping:Enabled", "false"));
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), configuration, _store);

        var result = await provider.GetRequiredService<ICatJobRunner>().RunAsync("ping");

        Assert.That(result.Status, Is.EqualTo(CatJobRunStatus.Succeeded));
    }

    [Test]
    public async Task TwoInstances_OnlyOneRunsTheJob()
    {
        var other = new ProcessorState();
        using var first = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), store: _store);
        using var second = TestHost.Build(other, _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), store: _store);
        var schedulerOne = TestHost.Scheduler(first);
        var schedulerTwo = TestHost.Scheduler(second);
        await schedulerOne.StartAsync(CancellationToken.None);
        await schedulerTwo.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromSeconds(90), () => _state.Calls + other.Calls >= 1);
        await Task.Delay(100);
        await schedulerOne.StopAsync(CancellationToken.None);
        await schedulerTwo.StopAsync(CancellationToken.None);

        Assert.That(_state.Calls + other.Calls, Is.EqualTo(1));
    }

    [Test]
    public async Task Overlap_PreviousRunStillBusy_SkipsTheNewRun()
    {
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        _state.Respond = async (_, _) =>
        {
            await gate.Task;
            return CatResponse.Ok();
        };
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), store: _store);
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(1), () => _state.Calls >= 1);
        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(3), () => false, TimeSpan.FromSeconds(5));
        var callsWhileBusy = _state.Calls;
        gate.SetResult(true);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(callsWhileBusy, Is.EqualTo(1));
    }

    [Test]
    public async Task Overlap_Allowed_RunsAgainWhileBusy()
    {
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        _state.Respond = async (_, _) =>
        {
            await gate.Task;
            return CatResponse.Ok();
        };
        using var provider = TestHost.Build(_state, _clock,
            builder => builder.Job<PingRequest>("ping", "* * * * *", options => options.AllowOverlap = true), store: _store);
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(5), () => _state.Calls >= 2);
        var callsWhileBusy = _state.Calls;
        gate.SetResult(true);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(callsWhileBusy, Is.GreaterThanOrEqualTo(2));
    }

    [Test]
    public async Task MissedRun_RunOnce_RunsOnceForTheLatestMissedDueTime()
    {
        // The job last ran on the 10th. Its due times of the 11th, 12th and 13th (00:05) were missed. It runs once.
        await SeedLastRunAsync("ping", new DateTimeOffset(2026, 11, 10, 0, 5, 0, TimeSpan.Zero));
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "5 0 * * *"), store: _store);
        var scheduler = TestHost.Scheduler(provider);

        await scheduler.StartAsync(CancellationToken.None);
        await TestHost.WaitUntilAsync(() => _state.Calls >= 1);
        await Task.Delay(100);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(_state.Calls, Is.EqualTo(1));
        Assert.That(await _store.GetLastDueTimeAsync("ping"), Is.EqualTo(new DateTimeOffset(2026, 11, 13, 0, 5, 0, TimeSpan.Zero)));
    }

    [Test]
    public async Task MissedRun_Skip_DoesNotRun()
    {
        await SeedLastRunAsync("ping", new DateTimeOffset(2026, 11, 10, 0, 5, 0, TimeSpan.Zero));
        using var provider = TestHost.Build(_state, _clock,
            builder => builder.Job<PingRequest>("ping", "5 0 * * *", options => options.MissedRuns = CatMissedRunBehavior.Skip), store: _store);
        var scheduler = TestHost.Scheduler(provider);

        await scheduler.StartAsync(CancellationToken.None);
        await Task.Delay(300);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(_state.Calls, Is.EqualTo(0));
    }

    [Test]
    public async Task MissedRun_JobNeverRan_DoesNotRunAtStartup()
    {
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "5 0 * * *"), store: _store);
        var scheduler = TestHost.Scheduler(provider);

        await scheduler.StartAsync(CancellationToken.None);
        await Task.Delay(300);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(_state.Calls, Is.EqualTo(0));
    }

    [Test]
    public async Task MissedRun_LastRunWasTheLatestDueTime_DoesNotRunAgain()
    {
        await SeedLastRunAsync("ping", new DateTimeOffset(2026, 11, 13, 0, 5, 0, TimeSpan.Zero));
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "5 0 * * *"), store: _store);
        var scheduler = TestHost.Scheduler(provider);

        await scheduler.StartAsync(CancellationToken.None);
        await Task.Delay(300);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(_state.Calls, Is.EqualTo(0));
    }

    [Test]
    public async Task FailedRun_DoesNotStopTheLoop()
    {
        _state.Respond = (attempt, _) => Task.FromResult(attempt == 1 ? CatResponse.BadRequest(CatError.Create("TST-001", "No")) : CatResponse.Ok());
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), store: _store);
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(5), () => _state.Calls >= 2);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(_state.Calls, Is.GreaterThanOrEqualTo(2));
    }

    [Test]
    public async Task Stop_WhileWaiting_StopsWithoutRunning()
    {
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "5 0 * * *"), store: _store);
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(_state.Calls, Is.EqualTo(0));
    }

    [Test]
    public async Task Pause_RunOnce_RunsOnceForTheLatestDueTimeThatPassed()
    {
        var logs = new ListLoggerProvider();
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), store: _store,
            more: services => services.AddSingleton<ILoggerProvider>(logs));
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);
        await Task.Delay(200);

        // The process sleeps through five due times, such as a suspended VM. The clock jumps from 10:00 to 10:05.
        _clock.Advance(TimeSpan.FromMinutes(5));
        await TestHost.WaitUntilAsync(() => _state.Calls >= 1);
        await Task.Delay(200);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(_state.Calls, Is.EqualTo(1));
        Assert.That(await _store.GetLastDueTimeAsync("ping"), Is.EqualTo(TestHost.Start.AddMinutes(5)));
        Assert.That(logs.Entries.Count(entry => entry.Level == LogLevel.Warning && entry.Message.Contains("5 due times passed")), Is.EqualTo(1));
    }

    [Test]
    public async Task Pause_Skip_RunsNoneAndGoesOnFromNow()
    {
        using var provider = TestHost.Build(_state, _clock,
            builder => builder.Job<PingRequest>("ping", "* * * * *", options => options.MissedRuns = CatMissedRunBehavior.Skip), store: _store);
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);
        await Task.Delay(200);

        _clock.Advance(TimeSpan.FromMinutes(5));
        await Task.Delay(200);
        var callsAfterThePause = _state.Calls;
        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(2), () => _state.Calls >= 1);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(callsAfterThePause, Is.EqualTo(0));
        Assert.That(_state.Calls, Is.EqualTo(1));
        Assert.That(await _store.GetLastDueTimeAsync("ping"), Is.EqualTo(TestHost.Start.AddMinutes(6)));
    }

    [Test]
    public async Task Lease_IsRenewedEveryHalfOfDeadAfterWhileTheJobRuns()
    {
        var store = new LeaseRecordingStore();
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        _state.Respond = async (_, _) =>
        {
            await gate.Task;
            return CatResponse.Ok();
        };
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), store: store);
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(1), () => _state.Calls >= 1);
        var started = _clock.GetUtcNow();
        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(3), () => store.Renewals.Count >= 2);
        gate.SetResult(true);
        await scheduler.StopAsync(CancellationToken.None);

        var renewals = store.Renewals;
        Assert.That(renewals, Has.Count.GreaterThanOrEqualTo(2));
        Assert.That(renewals.Select(renewal => renewal.DueTime), Is.All.EqualTo(TestHost.Start.AddMinutes(1)));
        Assert.That(renewals[0].LeaseUntil, Is.GreaterThanOrEqualTo(started.AddMinutes(3)).And.LessThan(started.AddMinutes(4)),
            "The first renewal comes after one minute and holds the lease for two more.");
        Assert.That(_state.Calls, Is.EqualTo(1), "The due times while the job is busy are skipped.");
    }

    [Test]
    public async Task Lease_StoreWithoutTheLease_IsNeverRenewed()
    {
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        _state.Respond = async (_, _) =>
        {
            await gate.Task;
            return CatResponse.Ok();
        };
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), store: _store);
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(1), () => _state.Calls >= 1);
        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(3), () => false, TimeSpan.FromSeconds(10));
        gate.SetResult(true);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(_state.Calls, Is.EqualTo(1), "The store in memory keeps the run busy until it ends, however long it takes.");
    }

    [Test]
    public async Task Complete_FailsTwice_IsTriedAgainAndFreesTheJob()
    {
        var store = new LeaseRecordingStore { FailingCompletes = 2 };
        var logs = new ListLoggerProvider();
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), store: store,
            more: services => services.AddSingleton<ILoggerProvider>(logs));
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(1), () => _state.Calls >= 1);
        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromSeconds(10), () => store.CompleteCalls >= 3);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(store.CompleteCalls, Is.EqualTo(3));
        Assert.That(store.Inner.BusyCount("ping"), Is.EqualTo(0));
        Assert.That(logs.Entries.Count(entry => entry.Level == LogLevel.Warning && entry.Message.Contains("could not be recorded")), Is.EqualTo(2));
    }

    [Test]
    public async Task Complete_FailsEveryTime_LogsAnErrorAndKeepsTheLoopGoing()
    {
        var store = new LeaseRecordingStore { FailingCompletes = int.MaxValue };
        var logs = new ListLoggerProvider();
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), store: store,
            more: services => services.AddSingleton<ILoggerProvider>(logs));
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(1), () => _state.Calls >= 1);
        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromSeconds(20), () => store.CompleteCalls >= 4);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(store.CompleteCalls, Is.EqualTo(1 + CatSchedulerService.CompleteRetryDelays.Length));
        Assert.That(logs.Entries.Any(entry => entry.Level == LogLevel.Error && entry.Message.Contains("could not be recorded")), Is.True);
    }

    [Test]
    public async Task FailedRun_IsLoggedAsAnErrorWithTheJobAndTheDueTime()
    {
        _state.Respond = (_, _) => Task.FromResult(CatResponse.BadRequest(CatError.Create("TST-001", "No")));
        var logs = new ListLoggerProvider();
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), store: _store,
            more: services => services.AddSingleton<ILoggerProvider>(logs));
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(1), () => _state.Calls >= 1);
        await TestHost.WaitUntilAsync(() => logs.Entries.Any(entry => entry.Level == LogLevel.Error));
        await scheduler.StopAsync(CancellationToken.None);

        var error = logs.Entries.Single(entry => entry.Level == LogLevel.Error);
        Assert.That(error.Message, Does.Contain("ping").And.Contain("TST-001").And.Contain("10:01:00"));
        Assert.That(logs.Entries.Any(entry => entry.Level == LogLevel.Warning && entry.Message.Contains("attempt 1")), Is.True,
            "The warning per try stays.");
    }

    [Test]
    public async Task Busy_IsCountedAsSkipped()
    {
        var skipped = 0;
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, meterListener) =>
        {
            if (instrument.Meter.Name == CatSchedulingTelemetry.SourceName && instrument.Name == "cat.scheduling.runs")
            {
                meterListener.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<long>((_, value, tags, _) =>
        {
            var tagList = tags.ToArray();
            if (tagList.Any(tag => tag.Key == "job" && (string?)tag.Value == "busy-job") &&
                tagList.Any(tag => tag.Key == "status" && (string?)tag.Value == CatSchedulingTelemetry.SkippedStatus))
            {
                Interlocked.Add(ref skipped, (int)value);
            }
        });
        listener.Start();

        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        _state.Respond = async (_, _) =>
        {
            await gate.Task;
            return CatResponse.Ok();
        };
        using var provider = TestHost.Build(_state, _clock, builder => builder.Job<PingRequest>("busy-job", "* * * * *"), store: _store);
        var scheduler = TestHost.Scheduler(provider);
        await scheduler.StartAsync(CancellationToken.None);

        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(1), () => _state.Calls >= 1);
        await TestHost.AdvanceUntilAsync(_clock, TimeSpan.FromMinutes(3), () => Volatile.Read(ref skipped) >= 2);
        gate.SetResult(true);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.That(Volatile.Read(ref skipped), Is.GreaterThanOrEqualTo(2));
    }

    private async Task SeedLastRunAsync(string job, DateTimeOffset due)
    {
        var claim = await _store.TryClaimAsync(job, due, due, true, TimeSpan.FromHours(1));
        await _store.CompleteAsync(claim.Claim!, new CatJobRunResult(CatJobRunStatus.Succeeded, null, 1), due.AddSeconds(1));
    }
}

using Cat.Sql.Cdc.Abstractions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

namespace Cat.Sql.Cdc.Tests;

[TestFixture]
public class CatCdcTableReaderTests
{
    private FakeCdcDatabase _database = null!;
    private RecordingSink _sink = null!;
    private CatCdcSettings _settings = null!;

    [SetUp]
    public void SetUp()
    {
        _database = new FakeCdcDatabase();
        _sink = new RecordingSink();
        _settings = new CatCdcSettings { BatchSize = 10 };
    }

    private CatCdcTableReader CreateReader(Func<CatChange, object>? map = null, TimeProvider? timeProvider = null)
    {
        var builder = new CatCdcBuilder();
        builder.AddTable("dbo_BookPrice");
        var table = map == null ? builder.Tables[0] : CreateTable(map);
        return new CatCdcTableReader(table, _database, _sink, _settings, "owner", NullLogger.Instance, timeProvider);
    }

    private static CatCdcTable CreateTable(Func<CatChange, object> map)
    {
        var builder = new CatCdcBuilder();
        builder.AddTable<string>("dbo_BookPrice", t => t.Map(c => (string)map(c)));
        return builder.Tables[0];
    }

    private static CatChange Change(int lsn, int seq, CatChangeOperation operation = CatChangeOperation.Insert) => new()
    {
        Table = "dbo_BookPrice",
        Operation = operation,
        Lsn = Lsn.Of(lsn),
        SequenceValue = Lsn.Of(seq)
    };

    [Test]
    public async Task Poll_FirstStart_ReadsFromTheOldestChangeAndSavesThePosition()
    {
        _database.Changes.AddRange([Change(2, 1), Change(2, 2), Change(5, 1)]);

        var count = await CreateReader().PollAsync(CancellationToken.None);

        Assert.That(count, Is.EqualTo(3));
        Assert.That(_sink.Received, Has.Count.EqualTo(3));
        Assert.That(_database.Saved, Has.Count.EqualTo(3), "The position is saved after every change.");
        Assert.That(_database.Saved[^1].Lsn, Is.EqualTo(Lsn.Of(5)));
        Assert.That(_database.Saved[^1].SequenceValue, Is.EqualTo(Lsn.Of(1)));
    }

    [Test]
    public async Task Poll_SecondRound_DoesNotSendTheSameChangesAgain()
    {
        _database.Changes.AddRange([Change(2, 1), Change(5, 1)]);
        var reader = CreateReader();

        await reader.PollAsync(CancellationToken.None);
        var second = await reader.PollAsync(CancellationToken.None);

        Assert.That(second, Is.EqualTo(0));
        Assert.That(_sink.Received, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task Poll_NothingNew_MovesThePositionToTheNewestLsn()
    {
        var count = await CreateReader().PollAsync(CancellationToken.None);

        Assert.That(count, Is.EqualTo(0));
        Assert.That(_database.Position!.Lsn, Is.EqualTo(Lsn.Of(100)));
    }

    [Test]
    public async Task Poll_SinkFails_DoesNotMoveThePosition_AndTheNextRoundRepeats()
    {
        _database.Changes.Add(Change(2, 1));
        _sink.FailWith = new InvalidOperationException("bus down");
        var reader = CreateReader();

        await Assert.ThrowsAsync<CatCdcChangeFailedException>(() => reader.PollAsync(CancellationToken.None));
        Assert.That(_database.Saved, Is.Empty);

        _sink.FailWith = null;
        var count = await reader.PollAsync(CancellationToken.None);

        Assert.That(count, Is.EqualTo(1));
        Assert.That(_sink.Received, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task Poll_ChangeFailsInTheMiddle_SavesTheOnesBefore_AndDoesNotSendThemAgain()
    {
        _database.Changes.AddRange([Change(2, 1), Change(3, 1), Change(4, 1)]);
        _sink.FailWith = new InvalidOperationException("mapping broke");
        _sink.FailWhen = c => c.Lsn.SequenceEqual(Lsn.Of(3));
        var reader = CreateReader();

        await Assert.ThrowsAsync<CatCdcChangeFailedException>(() => reader.PollAsync(CancellationToken.None));
        Assert.That(_database.Position!.Lsn, Is.EqualTo(Lsn.Of(2)));

        _sink.FailWith = null;
        await reader.PollAsync(CancellationToken.None);

        Assert.That(_sink.Received.Select(r => r.Change.Lsn[9]), Is.EqualTo(new byte[] { 2, 3, 4 }));
    }

    [Test]
    public async Task Poll_FailingMapping_IsHandledLikeAFailingSend()
    {
        _database.Changes.Add(Change(2, 1));

        var exception = await Assert.ThrowsAsync<CatCdcChangeFailedException>(() =>
            CreateReader(_ => throw new KeyNotFoundException("Id")).PollAsync(CancellationToken.None));

        Assert.That(exception!.InnerException, Is.TypeOf<KeyNotFoundException>());
        Assert.That(exception.Message, Does.Contain(exception.Change.MessageId.ToString()));
        Assert.That(_database.Saved, Is.Empty);
    }

    [Test]
    public async Task Poll_SameChangeKeepsFailing_WaitsLongerEveryTime_UpToTheLongestWait()
    {
        _settings.RetryDelay = TimeSpan.FromSeconds(1);
        _settings.MaxRetryDelay = TimeSpan.FromSeconds(5);
        _database.Changes.Add(Change(2, 1));
        _sink.FailWith = new InvalidOperationException("bus down");
        var reader = CreateReader();

        var waits = new List<TimeSpan>();
        for (var i = 0; i < 5; i++)
        {
            var exception = await Assert.ThrowsAsync<CatCdcChangeFailedException>(() => reader.PollAsync(CancellationToken.None));
            waits.Add(exception!.RetryAfter);
        }

        Assert.That(waits.Select(w => w.TotalSeconds), Is.EqualTo(new double[] { 1, 2, 4, 5, 5 }));
    }

    [Test]
    public async Task Poll_ChangeReachesMaxAttempts_GivesUpButStaysOnIt_ByDefault()
    {
        _settings.MaxAttempts = 3;
        _database.Changes.AddRange([Change(2, 1), Change(3, 1)]);
        _sink.FailWith = new InvalidOperationException("mapping broke");
        _sink.FailWhen = c => c.Lsn.SequenceEqual(Lsn.Of(2));
        var reader = CreateReader();

        var results = new List<bool>();
        for (var i = 0; i < 4; i++)
        {
            var exception = await Assert.ThrowsAsync<CatCdcChangeFailedException>(() => reader.PollAsync(CancellationToken.None));
            results.Add(exception!.GivenUp);
        }

        Assert.That(results, Is.EqualTo(new[] { false, false, true, true }));
        Assert.That(_sink.Received, Is.Empty, "The change behind it is not sent.");
        Assert.That(_database.Saved, Is.Empty);
    }

    [Test]
    public async Task Poll_ChangeReachesMaxAttempts_IsSkipped_WhenTheSettingSaysSkip()
    {
        _settings.MaxAttempts = 2;
        _settings.OnPoisonChange = CatCdcPoisonBehavior.Skip;
        _database.Changes.AddRange([Change(2, 1), Change(3, 1)]);
        _sink.FailWith = new InvalidOperationException("mapping broke");
        _sink.FailWhen = c => c.Lsn.SequenceEqual(Lsn.Of(2));
        var reader = CreateReader();

        await Assert.ThrowsAsync<CatCdcChangeFailedException>(() => reader.PollAsync(CancellationToken.None));
        var count = await reader.PollAsync(CancellationToken.None);

        Assert.That(count, Is.EqualTo(2));
        Assert.That(_sink.Received.Select(r => r.Change.Lsn[9]), Is.EqualTo(new byte[] { 3 }));
        Assert.That(_database.Position!.Lsn, Is.EqualTo(Lsn.Of(3)));
    }

    [Test]
    public async Task Poll_AnotherChangeFails_StartsCountingAgain()
    {
        _settings.MaxAttempts = 2;
        _database.Changes.AddRange([Change(2, 1), Change(3, 1)]);
        _sink.FailWith = new InvalidOperationException("bus hiccup");
        _sink.FailWhen = c => c.Lsn.SequenceEqual(Lsn.Of(2));
        var reader = CreateReader();

        await Assert.ThrowsAsync<CatCdcChangeFailedException>(() => reader.PollAsync(CancellationToken.None));
        _sink.FailWhen = c => c.Lsn.SequenceEqual(Lsn.Of(3));
        var exception = await Assert.ThrowsAsync<CatCdcChangeFailedException>(() => reader.PollAsync(CancellationToken.None));

        Assert.That(exception!.Attempts, Is.EqualTo(1));
        Assert.That(exception.GivenUp, Is.False);
    }

    [Test]
    public async Task Poll_EverySaveRenewsTheLease()
    {
        _settings.ClaimLease = TimeSpan.FromSeconds(45);
        _database.Changes.AddRange([Change(2, 1), Change(3, 1)]);

        await CreateReader().PollAsync(CancellationToken.None);

        Assert.That(_database.SavedLeases, Is.EqualTo(new[] { TimeSpan.FromSeconds(45), TimeSpan.FromSeconds(45) }));
    }

    [Test]
    public async Task Poll_SlowReadBeforeTheFirstSend_RenewsTheClaimFirst()
    {
        var clock = new FakeTimeProvider();
        _settings.ClaimLease = TimeSpan.FromSeconds(30);
        _database.Changes.Add(Change(2, 1));
        _database.OnRead = () => clock.Advance(TimeSpan.FromSeconds(20));

        await CreateReader(timeProvider: clock).PollAsync(CancellationToken.None);

        Assert.That(_database.Claims, Is.EqualTo(2), "More than half the lease passed, so the reader renews before it sends.");
    }

    [Test]
    public async Task Poll_RenewalFailsDuringTheRound_StopsBeforeItSends()
    {
        var clock = new FakeTimeProvider();
        _settings.ClaimLease = TimeSpan.FromSeconds(30);
        _database.Changes.AddRange([Change(2, 1), Change(3, 1)]);
        _database.OnRead = () =>
        {
            clock.Advance(TimeSpan.FromSeconds(20));
            _database.ClaimAvailable = false;
        };
        var reader = CreateReader(timeProvider: clock);

        var count = await reader.PollAsync(CancellationToken.None);

        Assert.That(count, Is.EqualTo(-1));
        Assert.That(_sink.Received, Is.Empty);
        Assert.That(reader.HoldsClaim, Is.False);
    }

    [Test]
    public async Task Poll_StartAtNewest_SkipsWhatTheChangeTableHolds_OnTheFirstStartOnly()
    {
        _settings.StartAt = CatCdcStartAt.Newest;
        _database.Max = Lsn.Of(10);
        _database.Changes.AddRange([Change(2, 1), Change(5, 1)]);
        var reader = CreateReader();

        var first = await reader.PollAsync(CancellationToken.None);
        _database.Max = Lsn.Of(20);
        _database.Changes.Add(Change(15, 1));
        await reader.PollAsync(CancellationToken.None);

        Assert.That(first, Is.EqualTo(0));
        Assert.That(_sink.Received.Select(r => r.Change.Lsn[9]), Is.EqualTo(new byte[] { 15 }));
    }

    [Test]
    public async Task Poll_StartAtNewest_DoesNotSkipWhenTheTableHasAPosition()
    {
        _settings.StartAt = CatCdcStartAt.Newest;
        _database.Position = new CatCdcPosition(Lsn.Of(1), Lsn.Of(1));
        _database.Changes.AddRange([Change(2, 1), Change(5, 1)]);

        var count = await CreateReader().PollAsync(CancellationToken.None);

        Assert.That(count, Is.EqualTo(2));
    }

    [Test]
    public async Task Poll_FullBatch_ReportsTheLagOfTheLastChange_AndCaughtUpReportsZero()
    {
        var table = "dbo_BookPrice";
        _settings.BatchSize = 2;
        var old = DateTimeOffset.UtcNow.AddMinutes(-10);
        _database.Changes.AddRange([Change(2, 1), Change(3, 1), Change(4, 1)]);
        foreach (var change in _database.Changes)
        {
            change.TransactionTime = old;
        }

        var reader = CreateReader();
        await reader.PollAsync(CancellationToken.None);
        var behind = LagOf(table);
        await reader.PollAsync(CancellationToken.None);
        var caughtUp = LagOf(table);

        Assert.That(behind, Is.GreaterThan(500));
        Assert.That(caughtUp, Is.EqualTo(0));
    }

    [Test]
    public async Task Poll_ChangeThatKeepsFailing_KeepsTheLagGrowing()
    {
        var table = "dbo_BookPrice";
        _database.Changes.Add(Change(2, 1));
        _database.Changes[0].TransactionTime = DateTimeOffset.UtcNow.AddMinutes(-5);
        _sink.FailWith = new InvalidOperationException("bus down");

        await Assert.ThrowsAsync<CatCdcChangeFailedException>(() => CreateReader().PollAsync(CancellationToken.None));

        Assert.That(LagOf(table), Is.GreaterThan(250));
    }

    [Test]
    public void Lag_ChangeFromTheFuture_CountsAsZero()
    {
        CatSqlCdcTelemetry.SetPending("dbo_Future", DateTimeOffset.UtcNow.AddMinutes(5));

        Assert.That(LagOf("dbo_Future"), Is.EqualTo(0));
        CatSqlCdcTelemetry.Forget("dbo_Future");
    }

    private static double LagOf(string table) =>
        CatSqlCdcTelemetry.Measure(DateTimeOffset.UtcNow).Single(m => Equals(m.Tags.ToArray().Single().Value, table)).Value;

    [Test]
    public async Task Service_Stop_ReleasesTheClaim()
    {
        _settings.PollInterval = TimeSpan.FromMilliseconds(10);
        _database.Changes.Add(Change(2, 1));
        var builder = new CatCdcBuilder();
        builder.AddTable("dbo_BookPrice");
        var service = new CatCdcService(builder.Tables, _database, _sink, _settings, new CatCdcStatus(), NullLogger<CatCdcService>.Instance);

        await service.StartAsync(CancellationToken.None);
        await WaitUntilAsync(() => _sink.Received.Count == 1);
        await service.StopAsync(CancellationToken.None);

        Assert.That(_database.Released, Is.EqualTo(1));
    }

    [Test]
    public async Task Service_Stop_DoesNotReleaseAClaimItDoesNotHold()
    {
        _settings.PollInterval = TimeSpan.FromMilliseconds(10);
        _database.ClaimAvailable = false;
        var builder = new CatCdcBuilder();
        builder.AddTable("dbo_BookPrice");
        var service = new CatCdcService(builder.Tables, _database, _sink, _settings, new CatCdcStatus(), NullLogger<CatCdcService>.Instance);

        await service.StartAsync(CancellationToken.None);
        await WaitUntilAsync(() => _database.Claims >= 2);
        await service.StopAsync(CancellationToken.None);

        Assert.That(_database.Released, Is.EqualTo(0));
    }

    [Test]
    public async Task Poll_SetsTheSourceToTheDatabaseName_OrToTheSetting()
    {
        _database.Changes.Add(Change(2, 1));
        var reader = CreateReader();
        await reader.InitializeAsync(CancellationToken.None);
        await reader.PollAsync(CancellationToken.None);

        _settings.Source = "orders";
        _database.Changes.Add(Change(3, 1));
        var named = CreateReader();
        await named.InitializeAsync(CancellationToken.None);
        await named.PollAsync(CancellationToken.None);

        Assert.That(_sink.Received.Select(r => r.Change.Source), Is.EqualTo(new[] { "Bookshop", "orders" }));
    }

    [Test]
    public async Task Poll_OtherInstanceHoldsTheClaim_ReadsNothing()
    {
        _database.ClaimAvailable = false;
        _database.Changes.Add(Change(2, 1));

        var count = await CreateReader().PollAsync(CancellationToken.None);

        Assert.That(count, Is.EqualTo(-1));
        Assert.That(_sink.Received, Is.Empty);
    }

    [Test]
    public async Task Poll_ClaimLostBeforeSave_StopsTheRound()
    {
        _database.Changes.AddRange([Change(2, 1), Change(3, 1)]);
        _database.SaveSucceeds = false;
        var reader = CreateReader();

        var count = await reader.PollAsync(CancellationToken.None);

        Assert.That(count, Is.EqualTo(-1));
        Assert.That(_sink.Received, Has.Count.EqualTo(1), "The round stops after the first change it could not save.");
        Assert.That(reader.HoldsClaim, Is.False);
    }

    [Test]
    public async Task Poll_PositionOlderThanTheOldestChange_FailsByDefault()
    {
        _database.Min = Lsn.Of(50);
        _database.Position = new CatCdcPosition(Lsn.Of(10), Lsn.Of(1));

        await Assert.ThrowsAsync<CatCdcGapException>(() => CreateReader().PollAsync(CancellationToken.None));
    }

    [Test]
    public async Task Poll_PositionOlderThanTheOldestChange_CanSkipToTheOldest()
    {
        _settings.OnRetentionGap = CatCdcGapBehavior.SkipToOldest;
        _database.Min = Lsn.Of(50);
        _database.Position = new CatCdcPosition(Lsn.Of(10), Lsn.Of(1));
        _database.Changes.AddRange([Change(20, 1), Change(60, 1)]);

        var count = await CreateReader().PollAsync(CancellationToken.None);

        Assert.That(count, Is.EqualTo(1));
        Assert.That(_sink.Received[0].Change.Lsn, Is.EqualTo(Lsn.Of(60)));
    }

    [Test]
    public async Task Poll_CaptureInstanceMissing_Throws()
    {
        _database.Min = null;

        await Assert.ThrowsAsync<InvalidOperationException>(() => CreateReader().PollAsync(CancellationToken.None));
    }

    [Test]
    public async Task Poll_UsesTheMappingOfTheTable()
    {
        _database.Changes.Add(Change(2, 1));

        await CreateReader(change => "changed:" + change.Table).PollAsync(CancellationToken.None);

        Assert.That(_sink.Received[0].Message, Is.EqualTo("changed:dbo_BookPrice"));
    }

    [Test]
    public async Task Poll_WithoutMapping_SendsTheChangeAsTheMessage()
    {
        _database.Changes.Add(Change(2, 1));

        await CreateReader().PollAsync(CancellationToken.None);

        Assert.That(_sink.Received[0].Message, Is.SameAs(_sink.Received[0].Change));
    }

    [Test]
    public async Task Service_DeliversChanges_AndStopsAReaderThatHitsAGap()
    {
        _settings.PollInterval = TimeSpan.FromMilliseconds(10);
        _database.Changes.Add(Change(2, 1));
        var builder = new CatCdcBuilder();
        builder.AddTable("dbo_BookPrice");
        var status = new CatCdcStatus();
        var service = new CatCdcService(builder.Tables, _database, _sink, _settings, status, NullLogger<CatCdcService>.Instance);

        await service.StartAsync(CancellationToken.None);
        await WaitUntilAsync(() => _sink.Received.Count == 1);

        Assert.That(_database.Initialized, Is.EqualTo(1));
        Assert.That(status.Stopped, Is.EqualTo(0));

        _database.Min = Lsn.Of(500);
        _database.Max = Lsn.Of(600);
        await WaitUntilAsync(() => status.Stopped == 1);
        await service.StopAsync(CancellationToken.None);

        Assert.That(status.Stopped, Is.EqualTo(1));
    }

    [Test]
    public async Task Service_ChangeReachesMaxAttempts_ReportsUnhealthy_AndRecoversWhenItGoesThrough()
    {
        _settings.PollInterval = TimeSpan.FromMilliseconds(10);
        _settings.RetryDelay = TimeSpan.FromMilliseconds(10);
        _settings.MaxRetryDelay = TimeSpan.FromMilliseconds(20);
        _settings.MaxAttempts = 2;
        _database.Changes.Add(Change(2, 1));
        _sink.FailWith = new InvalidOperationException("mapping broke");
        var builder = new CatCdcBuilder();
        builder.AddTable("dbo_BookPrice");
        var status = new CatCdcStatus();
        var health = new CatCdcHealthCheck(status);
        var context = new HealthCheckContext { Registration = new HealthCheckRegistration("cdc", health, HealthStatus.Unhealthy, null) };
        var service = new CatCdcService(builder.Tables, _database, _sink, _settings, status, NullLogger<CatCdcService>.Instance);

        await service.StartAsync(CancellationToken.None);
        await WaitUntilAsync(() => status.Stuck == 1);
        var whileStuck = await health.CheckHealthAsync(context);

        _sink.FailWith = null;
        await WaitUntilAsync(() => _sink.Received.Count == 1 && status.Failing == 0);
        var afterwards = await health.CheckHealthAsync(context);
        await service.StopAsync(CancellationToken.None);

        Assert.That(whileStuck.Status, Is.EqualTo(HealthStatus.Unhealthy));
        Assert.That(whileStuck.Description, Does.Contain(Change(2, 1).MessageId.ToString()));
        Assert.That(afterwards.Status, Is.EqualTo(HealthStatus.Healthy));
    }

    [Test]
    public async Task Service_WaitsToTryAChangeAgain_AndRenewsTheClaimWhileItWaits()
    {
        _settings.PollInterval = TimeSpan.FromMilliseconds(10);
        _settings.ClaimLease = TimeSpan.FromMilliseconds(100);
        _settings.RetryDelay = TimeSpan.FromMilliseconds(500);
        _settings.MaxRetryDelay = TimeSpan.FromMilliseconds(500);
        _database.Changes.Add(Change(2, 1));
        _sink.FailWith = new InvalidOperationException("bus down");
        var builder = new CatCdcBuilder();
        builder.AddTable("dbo_BookPrice");
        var service = new CatCdcService(builder.Tables, _database, _sink, _settings, new CatCdcStatus(), NullLogger<CatCdcService>.Instance);

        await service.StartAsync(CancellationToken.None);
        await WaitUntilAsync(() => _sink.Attempts >= 2);
        await service.StopAsync(CancellationToken.None);

        // One claim per round, plus a renewal every 50 ms of the 500 ms wait.
        Assert.That(_database.Claims, Is.GreaterThan(_sink.Attempts * 3));
    }

    [Test]
    public async Task Service_SinkFails_ReportsFailingAndRecovers()
    {
        _settings.PollInterval = TimeSpan.FromMilliseconds(10);
        _settings.RetryDelay = TimeSpan.FromMilliseconds(10);
        _database.Changes.Add(Change(2, 1));
        _sink.FailWith = new InvalidOperationException("bus down");
        var builder = new CatCdcBuilder();
        builder.AddTable("dbo_BookPrice");
        var status = new CatCdcStatus();
        var service = new CatCdcService(builder.Tables, _database, _sink, _settings, status, NullLogger<CatCdcService>.Instance);

        await service.StartAsync(CancellationToken.None);
        await WaitUntilAsync(() => status.Failing == 1);

        _sink.FailWith = null;
        await WaitUntilAsync(() => _sink.Received.Count == 1 && status.Failing == 0);
        await service.StopAsync(CancellationToken.None);

        Assert.That(_sink.Received, Has.Count.EqualTo(1));
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        var until = DateTime.UtcNow.AddSeconds(5);
        while (!condition() && DateTime.UtcNow < until)
        {
            await Task.Delay(10);
        }

        Assert.That(condition(), Is.True, "The condition was not met in time.");
    }
}

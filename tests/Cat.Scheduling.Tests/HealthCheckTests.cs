using Cat.Scheduling.Abstractions;
using Cat.Scheduling.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Time.Testing;

namespace Cat.Scheduling.Tests;

[TestFixture]
public class HealthCheckTests
{
    private FakeTimeProvider _clock = null!;
    private InMemoryJobClaimStore _store = null!;

    [SetUp]
    public void SetUp()
    {
        _clock = TestHost.NewClock();
        _store = new InMemoryJobClaimStore();
    }

    private ServiceProvider Build(Action<CatSchedulerBuilder> declare, ICatJobClaimStore? store = null)
    {
        return TestHost.Build(new ProcessorState(), _clock, declare, store: store ?? _store,
            more: services => services.AddHealthChecks().AddCatSchedulingHealthCheck());
    }

    private ServiceProvider BuildStrict(ICatJobClaimStore store)
    {
        return TestHost.Build(new ProcessorState(), _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"), store: store,
            more: services => services.AddHealthChecks().AddCatSchedulingHealthCheck(failureStatus: HealthStatus.Unhealthy));
    }

    private static async Task<HealthReportEntry> CheckAsync(ServiceProvider provider)
    {
        var report = await provider.GetRequiredService<HealthCheckService>().CheckHealthAsync();
        return report.Entries["cat-scheduling"];
    }

    private async Task SeedAsync(string job, DateTimeOffset due)
    {
        var claim = (await _store.TryClaimAsync(job, due, due, true, TimeSpan.FromMinutes(2))).Claim!;
        await _store.CompleteAsync(claim, new CatJobRunResult(CatJobRunStatus.Succeeded, null, 1), due);
    }

    [Test]
    public async Task JobThatNeverRan_IsHealthy()
    {
        using var provider = Build(builder => builder.Job<PingRequest>("ping", "* * * * *"));

        Assert.That((await CheckAsync(provider)).Status, Is.EqualTo(HealthStatus.Healthy));
    }

    [Test]
    public async Task JobTwoDueTimesBehind_IsHealthy()
    {
        // The clock is at 10:00. The job ran at 09:58, so 09:59 and 10:00 passed since.
        await SeedAsync("ping", TestHost.Start.AddMinutes(-2));
        using var provider = Build(builder => builder.Job<PingRequest>("ping", "* * * * *"));

        Assert.That((await CheckAsync(provider)).Status, Is.EqualTo(HealthStatus.Healthy));
    }

    [Test]
    public async Task JobMoreThanTwoDueTimesBehind_IsDegradedWithTheName()
    {
        await SeedAsync("ping", TestHost.Start.AddMinutes(-3));
        using var provider = Build(builder => builder.Job<PingRequest>("ping", "* * * * *").Job("greet", "* * * * *", () => new GreetRequest("Ada")));

        var entry = await CheckAsync(provider);

        Assert.That(entry.Status, Is.EqualTo(HealthStatus.Degraded));
        Assert.That(entry.Description, Does.Contain("ping").And.Not.Contain("greet"));
    }

    [Test]
    public async Task JobFarBehind_IsDegradedByDefault()
    {
        await SeedAsync("ping", TestHost.Start.AddDays(-30));
        using var provider = Build(builder => builder.Job<PingRequest>("ping", "* * * * *"));

        Assert.That((await CheckAsync(provider)).Status, Is.EqualTo(HealthStatus.Degraded));
    }

    [Test]
    public async Task LateJob_IsUnhealthyOnRequest()
    {
        await SeedAsync("ping", TestHost.Start.AddDays(-30));
        using var provider = BuildStrict(_store);

        var entry = await CheckAsync(provider);

        Assert.That(entry.Status, Is.EqualTo(HealthStatus.Unhealthy));
        Assert.That(entry.Description, Does.Contain("ping"));
    }

    [Test]
    public async Task StoreThatThrows_StaysDegradedWhenUnhealthyIsRequested()
    {
        using var provider = BuildStrict(new ThrowingStore());

        Assert.That((await CheckAsync(provider)).Status, Is.EqualTo(HealthStatus.Degraded));
    }

    [Test]
    public async Task DisabledJob_IsNotChecked()
    {
        await SeedAsync("ping", TestHost.Start.AddDays(-30));
        using var provider = TestHost.Build(new ProcessorState(), _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"),
            TestHost.Configuration(("CatScheduling:Jobs:ping:Enabled", "false")), _store,
            services => services.AddHealthChecks().AddCatSchedulingHealthCheck());

        Assert.That((await CheckAsync(provider)).Status, Is.EqualTo(HealthStatus.Healthy));
    }

    [Test]
    public async Task StoreThatThrows_IsDegraded()
    {
        using var provider = Build(builder => builder.Job<PingRequest>("ping", "* * * * *"), new ThrowingStore());

        Assert.That((await CheckAsync(provider)).Status, Is.EqualTo(HealthStatus.Degraded));
    }

    [Test]
    public void AddCatSchedulingHealthCheck_TakesANameAndTags()
    {
        using var provider = TestHost.Build(new ProcessorState(), _clock, builder => builder.Job<PingRequest>("ping", "* * * * *"),
            store: _store, more: services => services.AddHealthChecks().AddCatSchedulingHealthCheck("jobs", tags: ["ready"]));

        var registration = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<HealthCheckServiceOptions>>().Value.Registrations.Single();
        Assert.That(registration.Name, Is.EqualTo("jobs"));
        Assert.That(registration.FailureStatus, Is.EqualTo(HealthStatus.Degraded));
        Assert.That(registration.Tags, Is.EquivalentTo(new[] { "ready" }));
    }

    private sealed class ThrowingStore : ICatJobClaimStore
    {
        public Task<CatJobClaimResult> TryClaimAsync(string jobName, DateTimeOffset dueTime, DateTimeOffset now, bool allowOverlap,
            TimeSpan deadAfter, CancellationToken cancellationToken = default) => throw new InvalidOperationException("down");

        public Task CompleteAsync(CatJobClaim claim, CatJobRunResult result, DateTimeOffset finishedAt, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("down");

        public Task<DateTimeOffset?> GetLastDueTimeAsync(string jobName, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("down");
    }
}

using Cat.Sql.Cdc.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace Cat.Sql.Cdc.Tests;

[TestFixture]
public class CatCdcHealthCheckTests
{
    [Test]
    public async Task NothingFailing_IsHealthy()
    {
        var entry = await CheckAsync(new CatCdcStatus());

        Assert.That(entry.Status, Is.EqualTo(HealthStatus.Healthy));
    }

    [TestCase(null, HealthStatus.Degraded)]
    [TestCase(HealthStatus.Unhealthy, HealthStatus.Unhealthy)]
    public async Task StoppedTable_FollowsTheFailureStatus(HealthStatus? failureStatus, HealthStatus expected)
    {
        var status = new CatCdcStatus();
        status.Stop("dbo_BookPrice", "gap");

        var entry = await CheckAsync(status, failureStatus);

        Assert.That(entry.Status, Is.EqualTo(expected));
        Assert.That(entry.Description, Does.Contain("dbo_BookPrice"));
    }

    [TestCase(null, HealthStatus.Degraded)]
    [TestCase(HealthStatus.Unhealthy, HealthStatus.Unhealthy)]
    public async Task StuckTable_FollowsTheFailureStatus(HealthStatus? failureStatus, HealthStatus expected)
    {
        var status = new CatCdcStatus();
        status.Fail("dbo_BookPrice", new InvalidOperationException("mapping broke"), unhealthy: true);

        var entry = await CheckAsync(status, failureStatus);

        Assert.That(entry.Status, Is.EqualTo(expected));
        Assert.That(entry.Description, Does.Contain("mapping broke"));
    }

    [Test]
    public async Task FailedPoll_StaysDegradedWhenUnhealthyIsRequested()
    {
        var status = new CatCdcStatus();
        status.Fail("dbo_BookPrice", new InvalidOperationException("timeout"));

        var entry = await CheckAsync(status, HealthStatus.Unhealthy);

        Assert.That(entry.Status, Is.EqualTo(HealthStatus.Degraded));
    }

    [Test]
    public void AddCatSqlCdcHealthCheck_TakesANameAndTags()
    {
        var services = new ServiceCollection();
        services.AddHealthChecks().AddCatSqlCdcHealthCheck("capture", tags: ["ready"]);
        using var provider = services.BuildServiceProvider();

        var registration = provider.GetRequiredService<IOptions<HealthCheckServiceOptions>>().Value.Registrations.Single();

        Assert.That(registration.Name, Is.EqualTo("capture"));
        Assert.That(registration.FailureStatus, Is.EqualTo(HealthStatus.Degraded));
        Assert.That(registration.Tags, Is.EquivalentTo(new[] { "ready" }));
    }

    // Runs the check as an application does, through its registration. Without a failure status the default applies.
    private static async Task<HealthReportEntry> CheckAsync(CatCdcStatus status, HealthStatus? failureStatus = null)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(status);
        var checks = services.AddHealthChecks();
        if (failureStatus is { } requested)
        {
            checks.AddCatSqlCdcHealthCheck(failureStatus: requested);
        }
        else
        {
            checks.AddCatSqlCdcHealthCheck();
        }

        await using var provider = services.BuildServiceProvider();
        var report = await provider.GetRequiredService<HealthCheckService>().CheckHealthAsync();
        return report.Entries["cat-sql-cdc"];
    }
}

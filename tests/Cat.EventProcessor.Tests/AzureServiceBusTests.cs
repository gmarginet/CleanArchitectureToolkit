using Azure.Messaging.ServiceBus;
using Cat.EventProcessor.AzureServiceBus;
using Cat.EventProcessor.AzureServiceBus.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace Cat.EventProcessor.Tests;

[TestFixture]
public class AzureServiceBusTests
{
    [Test]
    public void Mapper_CopiesTheBodyTheIdsAndTheProperties()
    {
        var received = ServiceBusModelFactory.ServiceBusReceivedMessage(
            body: BinaryData.FromString("{\"orderNumber\":\"ORD-1\"}"),
            messageId: "id-1",
            contentType: "application/json",
            deliveryCount: 3,
            properties: new Dictionary<string, object> { ["tenant"] = "a" });

        var incoming = CatServiceBusIncomingMessageMapper.ToIncomingMessage(received);

        Assert.That(incoming.MessageId, Is.EqualTo("id-1"));
        Assert.That(incoming.ContentType, Is.EqualTo("application/json"));
        Assert.That(incoming.DeliveryCount, Is.EqualTo(3));
        Assert.That(incoming.Properties["tenant"], Is.EqualTo("a"));
        Assert.That(System.Text.Encoding.UTF8.GetString(incoming.Body), Does.Contain("ORD-1"));
    }

    [Test]
    public async Task HealthCheck_IsHealthyWhenAllListenersRun()
    {
        var status = new ListenerStatus();
        status.Add(() => true);

        var result = await CheckAsync(status, HealthStatus.Unhealthy);

        Assert.That(result.Status, Is.EqualTo(HealthStatus.Healthy));
    }

    [Test]
    public async Task HealthCheck_IsUnhealthyWhenAListenerStopped()
    {
        var status = new ListenerStatus();
        status.Add(() => true);
        status.Add(() => false);

        var result = await CheckAsync(status, HealthStatus.Unhealthy);

        Assert.That(result.Status, Is.EqualTo(HealthStatus.Unhealthy));
    }

    [Test]
    public async Task HealthCheck_IsDegradedRightAfterAnError()
    {
        var status = new ListenerStatus();
        status.Add(() => true);
        status.ReportError("orders", new InvalidOperationException("The connection dropped."));

        var result = await CheckAsync(status, HealthStatus.Unhealthy);

        Assert.That(result.Status, Is.EqualTo(HealthStatus.Degraded));
    }

    [Test]
    public async Task HealthCheck_IsUnhealthyWhileAnEntityIsMissing()
    {
        var status = new ListenerStatus();
        status.Add(() => true);
        status.ReportError("orders/inventory", new ServiceBusException("gone", ServiceBusFailureReason.MessagingEntityNotFound));

        var result = await CheckAsync(status, HealthStatus.Unhealthy);

        Assert.That(result.Status, Is.EqualTo(HealthStatus.Unhealthy));
        Assert.That(result.Description, Does.Contain("orders/inventory"));
    }

    [Test]
    public async Task HealthCheck_IsUnhealthyWhileTheRightIsMissing()
    {
        var status = new ListenerStatus();
        status.Add(() => true);
        status.ReportError("orders", new UnauthorizedAccessException("no listen right"));

        var result = await CheckAsync(status, HealthStatus.Unhealthy);

        Assert.That(result.Status, Is.EqualTo(HealthStatus.Unhealthy));
    }

    [Test]
    public async Task HealthCheck_TurnsHealthyWhenTheFatalErrorStopsRepeating()
    {
        var now = new DateTimeOffset(2026, 12, 1, 8, 0, 0, TimeSpan.Zero);
        var status = new ListenerStatus { Clock = () => now };
        status.Add(() => true);
        status.ReportError("orders/inventory", new ServiceBusException("gone", ServiceBusFailureReason.MessagingEntityNotFound));

        now = now.Add(ListenerStatus.FatalWindow);
        var result = await CheckAsync(status, HealthStatus.Unhealthy);

        Assert.That(result.Status, Is.EqualTo(HealthStatus.Healthy));
    }

    [Test]
    public async Task HealthCheck_StaysUnhealthyWhileTheErrorRepeats()
    {
        var now = new DateTimeOffset(2026, 12, 1, 8, 0, 0, TimeSpan.Zero);
        var status = new ListenerStatus { Clock = () => now };
        status.Add(() => true);
        var missing = new ServiceBusException("gone", ServiceBusFailureReason.MessagingEntityNotFound);
        status.ReportError("orders/inventory", missing);

        now = now.AddMinutes(4);
        status.ReportError("orders/inventory", missing);
        now = now.AddMinutes(4);
        var result = await CheckAsync(status, HealthStatus.Unhealthy);

        Assert.That(result.Status, Is.EqualTo(HealthStatus.Unhealthy));
    }

    [Test]
    public async Task HealthCheck_IsDegradedByDefaultWhenAListenerStopped()
    {
        var status = new ListenerStatus();
        status.Add(() => false);

        var result = await CheckAsync(status);

        Assert.That(result.Status, Is.EqualTo(HealthStatus.Degraded));
        Assert.That(result.Description, Does.Contain("not processing"));
    }

    [Test]
    public async Task HealthCheck_IsDegradedByDefaultWhileAnEntityIsMissing()
    {
        var status = new ListenerStatus();
        status.Add(() => true);
        status.ReportError("orders/inventory", new ServiceBusException("gone", ServiceBusFailureReason.MessagingEntityNotFound));

        var result = await CheckAsync(status);

        Assert.That(result.Status, Is.EqualTo(HealthStatus.Degraded));
        Assert.That(result.Description, Does.Contain("orders/inventory"));
    }

    [Test]
    public void AddCatEventProcessorHealthCheck_TakesANameAndTags()
    {
        var services = new ServiceCollection();
        services.AddHealthChecks().AddCatEventProcessorHealthCheck("listeners", tags: ["ready"]);
        using var provider = services.BuildServiceProvider();

        var registration = provider.GetRequiredService<IOptions<HealthCheckServiceOptions>>().Value.Registrations.Single();

        Assert.That(registration.Name, Is.EqualTo("listeners"));
        Assert.That(registration.FailureStatus, Is.EqualTo(HealthStatus.Degraded));
        Assert.That(registration.Tags, Is.EquivalentTo(new[] { "ready" }));
    }

    // Runs the check as an application does, through its registration. Without a failure status the default applies.
    private static async Task<HealthReportEntry> CheckAsync(ListenerStatus status, HealthStatus? failureStatus = null)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(status);
        var checks = services.AddHealthChecks();
        if (failureStatus is { } requested)
        {
            checks.AddCatEventProcessorHealthCheck(failureStatus: requested);
        }
        else
        {
            checks.AddCatEventProcessorHealthCheck();
        }

        await using var provider = services.BuildServiceProvider();
        var report = await provider.GetRequiredService<HealthCheckService>().CheckHealthAsync();
        return report.Entries["cat-event-processor"];
    }
}

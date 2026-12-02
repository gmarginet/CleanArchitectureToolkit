using System.Diagnostics.Metrics;
using Cat.Messaging.AzureServiceBus;
using Cat.Messaging.AzureServiceBus.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

// IStartupValidator runs the checks of ValidateOnStart, as the host does at startup. .NET 11 marks it obsolete
// in favor of IAsyncStartupValidator, which .NET 10 does not have, and this project tests both.
#pragma warning disable SYSLIB0066

namespace Cat.Messaging.Tests;

[TestFixture]
public class DeadLetterMetricsTests
{
    [Test]
    public async Task ReadCounts_AnEntityThatCannotBeRead_IsLeftOutAndTheOthersAreStillRead()
    {
        var admin = new FakeAdministrationClient { BrokenQueues = { "broken" } };
        var options = new CatDeadLetterMetricsOptions { Queues = { "broken", "orders" } };
        options.Subscriptions.Add(new CatDeadLetterSubscription("placed", "inventory"));
        using var service = new DeadLetterMetricsService(admin, Options.Create(options), NullLogger<DeadLetterMetricsService>.Instance);

        var counts = await service.ReadCountsAsync(CancellationToken.None);

        Assert.That(counts, Is.EquivalentTo(new Dictionary<string, long>
        {
            ["queue:orders"] = 3,
            ["subscription:placed/inventory"] = 3
        }));
    }

    [Test]
    public async Task ReadCounts_AnEntityThatCannotBeRead_IsCountedOnTheFailureCounter()
    {
        var admin = new FakeAdministrationClient { BrokenQueues = { "broken" } };
        var options = new CatDeadLetterMetricsOptions { Queues = { "broken", "orders" } };
        using var service = new DeadLetterMetricsService(admin, Options.Create(options), NullLogger<DeadLetterMetricsService>.Instance);

        var failures = new List<string>();
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, meterListener) =>
        {
            if (instrument.Meter.Name == CatMessagingTelemetry.MeterName && instrument.Name == CatMessagingTelemetry.DeadLetterReadFailuresName)
            {
                meterListener.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<long>((_, value, tags, _) =>
        {
            foreach (var tag in tags)
            {
                if (tag.Key == "entity")
                {
                    failures.Add($"{tag.Value}={value}");
                }
            }
        });
        listener.Start();

        await service.ReadCountsAsync(CancellationToken.None);

        Assert.That(failures, Is.EqualTo(new[] { "queue:broken=1" }));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void AddCatDeadLetterMetric_APollIntervalOfZeroOrLess_FailsAtStartup(int seconds)
    {
        var services = new ServiceCollection();
        services.AddCatDeadLetterMetric(options => options.PollInterval = TimeSpan.FromSeconds(seconds));
        using var provider = services.BuildServiceProvider();

        var exception = Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IStartupValidator>().Validate());

        Assert.That(exception!.Message, Does.Contain("PollInterval"));
    }

    [Test]
    public void AddCatDeadLetterMetric_TheDefaultPollInterval_PassesTheCheck()
    {
        var services = new ServiceCollection();
        services.AddCatDeadLetterMetric(options => options.Queues.Add("orders"));
        using var provider = services.BuildServiceProvider();

        Assert.DoesNotThrow(() => provider.GetRequiredService<IStartupValidator>().Validate());
    }
}

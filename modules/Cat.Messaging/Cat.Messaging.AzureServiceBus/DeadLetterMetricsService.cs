using System.Diagnostics.Metrics;
using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Cat.Messaging.AzureServiceBus;

/// <summary>
/// Reads the dead letter counts on an interval and publishes them as the gauge <c>cat.messaging.dead_letters</c>
/// on the meter <c>Cat.Messaging</c>. A dashboard that listens to the meter, such as the Aspire dashboard, shows it.
/// Each queue and subscription is read on its own. One that cannot be read is left out of the gauge for that round,
/// logged as a warning, and counted on the counter <c>cat.messaging.dead_letters.read_failures</c>.
/// </summary>
internal sealed class DeadLetterMetricsService : BackgroundService
{
    /// <summary>
    /// The name of the meter.
    /// </summary>
    public const string MeterName = "Cat.Messaging";

    /// <summary>
    /// The name of the counter of the entities that could not be read.
    /// </summary>
    public const string ReadFailuresName = "cat.messaging.dead_letters.read_failures";

    private readonly ServiceBusAdministrationClient _admin;
    private readonly IOptions<CatDeadLetterMetricsOptions> _options;
    private readonly ILogger<DeadLetterMetricsService> _logger;
    private readonly Meter _meter = new(MeterName);
    private readonly Counter<long> _readFailures;
    private volatile IReadOnlyDictionary<string, long> _counts = new Dictionary<string, long>();

    /// <summary>
    /// Creates the service.
    /// </summary>
    /// <param name="admin">The administration client that reads the counts.</param>
    /// <param name="options">The entities to watch.</param>
    /// <param name="logger">The logger.</param>
    public DeadLetterMetricsService(ServiceBusAdministrationClient admin, IOptions<CatDeadLetterMetricsOptions> options, ILogger<DeadLetterMetricsService> logger)
    {
        _admin = admin;
        _options = options;
        _logger = logger;

        _meter.CreateObservableGauge(
            "cat.messaging.dead_letters",
            () => _counts.Select(count => new Measurement<long>(count.Value, new KeyValuePair<string, object?>("entity", count.Key))),
            unit: "{message}",
            description: "The number of dead letter messages per queue or subscription.");

        _readFailures = _meter.CreateCounter<long>(
            ReadFailuresName,
            unit: "{failure}",
            description: "The number of times the dead letter count of a queue or subscription could not be read.");
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _counts = await ReadCountsAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            try
            {
                await Task.Delay(_options.Value.PollInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    /// <summary>
    /// Reads the count of every queue and subscription. One that fails is left out, so a frozen count never hides a broken entity.
    /// </summary>
    internal async Task<IReadOnlyDictionary<string, long>> ReadCountsAsync(CancellationToken cancellationToken)
    {
        var counts = new Dictionary<string, long>();

        foreach (var queue in _options.Value.Queues)
        {
            await ReadOneAsync(counts, $"queue:{queue}", async () =>
                (await _admin.GetQueueRuntimePropertiesAsync(queue, cancellationToken)).Value.DeadLetterMessageCount, cancellationToken);
        }

        foreach (var (topic, subscription) in _options.Value.Subscriptions)
        {
            await ReadOneAsync(counts, $"subscription:{topic}/{subscription}", async () =>
                (await _admin.GetSubscriptionRuntimePropertiesAsync(topic, subscription, cancellationToken)).Value.DeadLetterMessageCount, cancellationToken);
        }

        return counts;
    }

    private async Task ReadOneAsync(Dictionary<string, long> counts, string entity, Func<Task<long>> read, CancellationToken cancellationToken)
    {
        try
        {
            counts[entity] = await read();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Reading the dead letter count of {Entity} failed. It is left out of the metric until it can be read again.", entity);
            _readFailures.Add(1, new KeyValuePair<string, object?>("entity", entity));
        }
    }

    /// <inheritdoc />
    public override void Dispose()
    {
        _meter.Dispose();
        base.Dispose();
    }
}

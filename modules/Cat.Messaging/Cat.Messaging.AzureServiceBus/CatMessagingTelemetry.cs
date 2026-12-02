namespace Cat.Messaging.AzureServiceBus;

/// <summary>
/// The names of the meter and the metrics of the messaging module, for an alert, a dashboard or a test that listens to the meter.
/// The dead letter metric of <see cref="Extensions.ServiceCollectionExtensions.AddCatDeadLetterMetric"/> publishes them.
/// </summary>
public static class CatMessagingTelemetry
{
    /// <summary>
    /// The name of the meter. Add it to the metrics of your OpenTelemetry setup. <c>AddCatTelemetry</c> of <c>Cat.Telemetry</c> does it for you.
    /// </summary>
    public const string MeterName = "Cat.Messaging";

    /// <summary>
    /// The name of the gauge of the dead letter messages per queue or subscription, tagged with <see cref="EntityTag"/>.
    /// </summary>
    public const string DeadLettersName = "cat.messaging.dead_letters";

    /// <summary>
    /// The name of the counter of the queues and subscriptions whose dead letter count could not be read, tagged with <see cref="EntityTag"/>.
    /// Alert on it, so a metric that stopped working does not look like a quiet queue.
    /// </summary>
    public const string DeadLetterReadFailuresName = "cat.messaging.dead_letters.read_failures";

    /// <summary>
    /// The tag with the queue or subscription, such as <c>queue:Orders.Contracts.Messages.ReserveStock</c>
    /// or <c>subscription:Orders.Contracts.Messages.OrderPlaced/inventory</c>.
    /// </summary>
    public const string EntityTag = "entity";
}

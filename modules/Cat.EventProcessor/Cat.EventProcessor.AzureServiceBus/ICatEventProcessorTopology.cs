namespace Cat.EventProcessor.AzureServiceBus;

/// <summary>
/// The easy way to create the subscriptions of this service. A subscription belongs to the receiving service,
/// so the service creates its own, while the topic comes from the sender, see <c>ICatServiceBusTopology</c>.
/// Nothing is created when the service starts. It needs the manage right on the namespace.
/// </summary>
public interface ICatEventProcessorTopology
{
    /// <summary>
    /// Creates the subscription of this service on the topic of every declared event, and skips what exists.
    /// The topic must exist already. All declared message types are checked before the first call to the bus.
    /// A subscription that another deploy made in the meantime counts as skipped. An event that needs sessions gets a subscription with sessions.
    /// The <c>SubscriptionName</c> is needed only when an event is declared.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The names of the subscriptions that were created, as <c>subscription:Topic/Name</c>.</returns>
    /// <exception cref="InvalidOperationException">
    /// A declared message type cannot get a queue or topic, and the error names every bad type, or an event is declared and the <c>SubscriptionName</c> is empty.
    /// Nothing is created then.
    /// </exception>
    public Task<IReadOnlyList<string>> EnsureSubscriptionsAsync(CancellationToken cancellationToken = default);
}

using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Cat.EventProcessor.Abstractions;
using Cat.Messaging.Abstractions;
using Microsoft.Extensions.Options;

namespace Cat.EventProcessor.AzureServiceBus;

/// <summary>
/// Default <see cref="ICatEventProcessorTopology"/>, on the administration client.
/// </summary>
internal sealed class EventProcessorTopology : ICatEventProcessorTopology
{
    private readonly ServiceBusAdministrationClient _admin;
    private readonly ICatReceiveRegistry _registry;
    private readonly ICatMessageNameResolver _nameResolver;
    private readonly IOptions<CatEventProcessorServiceBusOptions> _options;

    /// <summary>
    /// Creates the topology helper.
    /// </summary>
    /// <param name="admin">The administration client. It needs the manage right.</param>
    /// <param name="registry">The declared message types.</param>
    /// <param name="nameResolver">Finds the topic name and the kind of a message type.</param>
    /// <param name="options">The settings of the listener, with the subscription name.</param>
    public EventProcessorTopology(ServiceBusAdministrationClient admin, ICatReceiveRegistry registry,
        ICatMessageNameResolver nameResolver, IOptions<CatEventProcessorServiceBusOptions> options)
    {
        _admin = admin;
        _registry = registry;
        _nameResolver = nameResolver;
        _options = options;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> EnsureSubscriptionsAsync(CancellationToken cancellationToken = default)
    {
        // Every declared type is checked before the first call to the bus, so a bad type never leaves the subscriptions half made.
        var events = DeclaredEntities.Plan(_registry.Registrations, _nameResolver)
            .Where(entity => entity.Kind == CatMessageKind.Event)
            .ToList();
        var created = new List<string>();
        if (events.Count == 0)
        {
            return created;
        }

        var subscription = _options.Value.SubscriptionName;
        if (string.IsNullOrWhiteSpace(subscription))
        {
            throw new InvalidOperationException("Set the SubscriptionName before the subscriptions are created.");
        }

        foreach (var entity in events)
        {
            var topic = entity.Name;
            try
            {
                if (await _admin.SubscriptionExistsAsync(topic, subscription, cancellationToken))
                {
                    continue;
                }

                await _admin.CreateSubscriptionAsync(
                    BuildSubscriptionOptions(topic, subscription, entity.RequiresSession, _options.Value.ConfigureSubscription), cancellationToken);
                created.Add($"subscription:{topic}/{subscription}");
            }
            catch (ServiceBusException exception) when (exception.Reason == ServiceBusFailureReason.MessagingEntityAlreadyExists)
            {
                // Another deploy made it between the check and the create. It exists, so it counts as skipped.
            }
        }

        return created;
    }

    /// <summary>
    /// Builds the options of a subscription. The module sets only the names and the session setting, so the defaults of
    /// Azure Service Bus apply until the callback changes them. The session setting is applied after the callback,
    /// because the message type decides it.
    /// </summary>
    internal static CreateSubscriptionOptions BuildSubscriptionOptions(string topic, string subscription, bool requiresSession = false,
        Action<CreateSubscriptionOptions>? configure = null)
    {
        var options = new CreateSubscriptionOptions(topic, subscription) { RequiresSession = requiresSession };
        configure?.Invoke(options);
        options.RequiresSession = requiresSession;
        return options;
    }
}

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Cat.EventProcessor.AzureServiceBus.Extensions;

/// <summary>
/// Registration helpers for the Azure Service Bus listener.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the listener that starts a processor for every declared message type.
    /// Call it after <c>AddCatEventProcessor</c> and <c>AddCatMessagingAzureServiceBus</c>, which holds the connection.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="configure">Sets the subscription name of this service.</param>
    /// <returns>The same service collection, so calls can be chained.</returns>
    public static IServiceCollection AddCatEventProcessorAzureServiceBus(this IServiceCollection services,
        Action<CatEventProcessorServiceBusOptions> configure)
    {
        services.AddOptions<CatEventProcessorServiceBusOptions>().Configure(configure);
        services.TryAddSingleton<ListenerStatus>();
        services.TryAddSingleton<ICatEventProcessorTopology, EventProcessorTopology>();
        services.AddSingleton<ServiceBusListener>();
        services.AddHostedService(provider => provider.GetRequiredService<ServiceBusListener>());

        return services;
    }

    /// <summary>
    /// Adds the health check of the listeners. It fails when a listener has stopped, or while a queue or subscription is missing
    /// or cannot be read for lack of a right. A failure gives <paramref name="failureStatus"/>.
    /// The check is always <c>Degraded</c> for a minute after another error.
    /// Ask for <c>Unhealthy</c> when a failure should take the instance out, such as on a host that only runs workers.
    /// Do not use the check for liveness, because a restart does not bring back a missing queue or subscription.
    /// </summary>
    /// <param name="builder">The health checks builder.</param>
    /// <param name="name">The name of the check. The default is <c>cat-event-processor</c>.</param>
    /// <param name="failureStatus">The status of a failure. The default is <c>Degraded</c>, so the API keeps its traffic.</param>
    /// <param name="tags">The tags of the check, to filter it on an endpoint.</param>
    /// <returns>The same builder, so calls can be chained.</returns>
    public static IHealthChecksBuilder AddCatEventProcessorHealthCheck(this IHealthChecksBuilder builder,
        string name = "cat-event-processor",
        HealthStatus failureStatus = HealthStatus.Degraded,
        IEnumerable<string>? tags = null)
    {
        builder.Services.TryAddSingleton<ListenerStatus>();
        return builder.AddCheck<EventProcessorHealthCheck>(name, failureStatus, tags ?? Array.Empty<string>());
    }
}

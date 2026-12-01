using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Cat.Messaging.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Cat.Messaging.AzureServiceBus.Extensions;

/// <summary>
/// Registration helpers for the Azure Service Bus transport.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Azure Service Bus transport, and the helper that creates the queues and topics on request.
    /// Nothing is created at startup. Call <see cref="ICatServiceBusTopology.EnsureTopologyAsync"/> when you want the entities.
    /// The administration client connects only when it is used, so a service that never creates entities needs no manage right.
    /// The options are checked when the host starts: they need a connection string, or a namespace with a credential.
    /// To use your own clients, register your <see cref="ServiceBusClient"/> and <see cref="ServiceBusAdministrationClient"/>
    /// before this call. The module then keeps them and skips the check.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="configure">Sets the connection, and the optional callbacks that change the options of the SDK.</param>
    /// <returns>The same service collection, so calls can be chained.</returns>
    public static IServiceCollection AddCatMessagingAzureServiceBus(this IServiceCollection services,
        Action<CatServiceBusOptions> configure)
    {
        var options = services.AddOptions<CatServiceBusOptions>().Configure(configure);

        // A developer who registered their own client before this call does not need the connection of the module.
        if (!services.Any(descriptor => descriptor.ServiceType == typeof(ServiceBusClient)))
        {
            options
                .Validate(value => value.CanConnect(),
                    "The Azure Service Bus transport needs a ConnectionString, or a FullyQualifiedNamespace with a Credential.")
                .ValidateOnStart();
        }

        services.TryAddSingleton(provider => CreateClient(provider.GetRequiredService<IOptions<CatServiceBusOptions>>().Value));
        services.TryAddSingleton(provider => CreateAdministrationClient(provider.GetRequiredService<IOptions<CatServiceBusOptions>>().Value));
        services.TryAddSingleton<ICatMessageTransport, ServiceBusMessageTransport>();
        services.TryAddSingleton<ICatServiceBusTopology, ServiceBusTopology>();

        return services;
    }

    internal static ServiceBusClient CreateClient(CatServiceBusOptions options)
    {
        var clientOptions = new ServiceBusClientOptions();
        options.ConfigureClient?.Invoke(clientOptions);

        return string.IsNullOrWhiteSpace(options.ConnectionString)
            ? new ServiceBusClient(options.FullyQualifiedNamespace, RequireCredential(options), clientOptions)
            : new ServiceBusClient(options.ConnectionString, clientOptions);
    }

    internal static ServiceBusAdministrationClient CreateAdministrationClient(CatServiceBusOptions options)
    {
        var clientOptions = new ServiceBusAdministrationClientOptions();
        options.ConfigureAdministrationClient?.Invoke(clientOptions);

        var connectionString = options.ResolveAdministrationConnectionString();
        return string.IsNullOrWhiteSpace(connectionString)
            ? new ServiceBusAdministrationClient(options.FullyQualifiedNamespace, RequireCredential(options), clientOptions)
            : new ServiceBusAdministrationClient(connectionString, clientOptions);
    }

    private static Azure.Core.TokenCredential RequireCredential(CatServiceBusOptions options) =>
        options.Credential ?? throw new InvalidOperationException(
            "The Azure Service Bus transport needs a ConnectionString, or a FullyQualifiedNamespace with a Credential.");

    /// <summary>
    /// Turns the dead letter metric on. It is off by default, because reading the counts needs the manage right on the namespace.
    /// The metric is the gauge <c>cat.messaging.dead_letters</c> on the meter <c>Cat.Messaging</c>, and the counter
    /// <c>cat.messaging.dead_letters.read_failures</c> counts the entities that could not be read.
    /// The options are checked at startup. Call it after <see cref="AddCatMessagingAzureServiceBus"/>.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="configure">Sets the queues and subscriptions to watch.</param>
    /// <returns>The same service collection, so calls can be chained.</returns>
    public static IServiceCollection AddCatDeadLetterMetric(this IServiceCollection services,
        Action<CatDeadLetterMetricsOptions> configure)
    {
        services.AddOptions<CatDeadLetterMetricsOptions>()
            .Configure(configure)
            .Validate(value => value.PollInterval > TimeSpan.Zero, "PollInterval of the dead letter metric must be longer than zero.")
            .ValidateOnStart();
        services.AddHostedService<DeadLetterMetricsService>();

        return services;
    }
}

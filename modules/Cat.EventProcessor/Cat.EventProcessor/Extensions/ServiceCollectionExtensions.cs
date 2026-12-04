using System;
using Cat.EventProcessor.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace Cat.EventProcessor.Extensions;

/// <summary>
/// Registration helpers for the event processor.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// The configuration section that holds the settings per message type, in the form
    /// <c>CatEventProcessor:Messages:OrderPlaced:MaxConcurrentCalls</c>. The name of a message type is its class name,
    /// or <see cref="CatReceiveOptions.ConfigurationName"/> when that is set.
    /// </summary>
    public const string ConfigurationSectionName = "CatEventProcessor:Messages";

    /// <summary>
    /// Registers the receiver and the message types the service receives.
    /// The message types come from the code. The settings per message type come from the code too,
    /// and the configuration wins, so whoever runs the service can change a setting without a build.
    /// A second call adds its message types to the first, so a saga can declare its answers in a file of its own.
    /// A message type that two calls declare throws, and so do two calls that disagree on <see cref="CatEventProcessorBuilder.ApplySenderCulture"/>,
    /// because that is one setting for the whole service.
    /// Register a broker too, such as <c>Cat.EventProcessor.AzureServiceBus</c>, and the service request module.
    /// The start of the service fails, for every transport, when a message type uses the inbox and no inbox is registered,
    /// or has a policy or a rule and no <see cref="ICatMessageAuthorizer"/> is registered.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="configuration">The configuration of the service.</param>
    /// <param name="declare">Declares the message types.</param>
    /// <returns>The same service collection, so calls can be chained.</returns>
    /// <exception cref="InvalidOperationException">A message type is declared twice, two message types share a configuration name,
    /// or two calls disagree on the culture of the sender.</exception>
    public static IServiceCollection AddCatEventProcessor(this IServiceCollection services,
        IConfiguration configuration,
        Action<CatEventProcessorBuilder> declare)
    {
        var builder = new CatEventProcessorBuilder();
        declare(builder);

        foreach (var registration in builder.Registrations)
        {
            configuration.GetSection(ConfigurationSectionName).GetSection(registration.ConfigurationName).Bind(registration.Options);
        }

        var registry = FindInstance<ReceiveRegistry>(services);
        var culture = FindInstance<CatMessageCultureOptions>(services);
        if (registry == null)
        {
            registry = new ReceiveRegistry();
            services.AddSingleton<ICatReceiveRegistry>(registry);
            services.AddSingleton(new CatMessageCultureOptions { ApplySenderCulture = builder.SenderCultureApplied });
        }
        else if (culture != null && culture.ApplySenderCulture != builder.SenderCultureApplied)
        {
            throw new InvalidOperationException(
                "Two calls of AddCatEventProcessor disagree on ApplySenderCulture. It is one setting for the whole service, so call it in every call or in none.");
        }

        registry.Add(builder.Registrations);
        services.TryAddSingleton<ICatMessageReceiver, CatMessageReceiver>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IHostedService, ReceiveStartupCheck>());

        return services;
    }

    private static T? FindInstance<T>(IServiceCollection services) where T : class
    {
        foreach (var descriptor in services)
        {
            if (!descriptor.IsKeyedService && descriptor.ImplementationInstance is T instance)
            {
                return instance;
            }
        }

        return null;
    }
}

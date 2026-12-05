using System;
using System.Linq;
using Cat.Messaging.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Sagas;

/// <summary>
/// Tells whether the registered <see cref="ICatOutgoingMessageSink"/> is an <see cref="ICatStoringMessageSink"/>.
/// It reads the registration and builds the sink only when the registration is a factory, so a test with a fake sender
/// needs nothing that the default sink needs, such as a transport.
/// </summary>
internal sealed class CatSagaSinkCheck
{
    private readonly IServiceCollection _services;

    public CatSagaSinkCheck(IServiceCollection services)
    {
        _services = services;
    }

    /// <summary>Reads the registration that wins, at the time of the call, so the order of the registrations does not matter.</summary>
    /// <param name="serviceProvider">The provider of the scope, for a sink that a factory builds.</param>
    /// <returns>True when the sink stores the message until the next save.</returns>
    public bool StoresUntilSave(IServiceProvider serviceProvider)
    {
        var descriptor = _services.LastOrDefault(item => item.ServiceType == typeof(ICatOutgoingMessageSink) && !item.IsKeyedService);
        if (descriptor?.ImplementationType != null)
        {
            return typeof(ICatStoringMessageSink).IsAssignableFrom(descriptor.ImplementationType);
        }

        if (descriptor?.ImplementationInstance != null)
        {
            return descriptor.ImplementationInstance is ICatStoringMessageSink;
        }

        // A factory, or a registration that only the container knows.
        return serviceProvider.GetService(typeof(ICatOutgoingMessageSink)) is ICatStoringMessageSink;
    }
}

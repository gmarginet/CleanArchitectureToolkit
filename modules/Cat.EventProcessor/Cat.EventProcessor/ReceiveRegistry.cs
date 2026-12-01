using System;
using System.Collections.Generic;
using System.Linq;
using Cat.EventProcessor.Abstractions;

namespace Cat.EventProcessor;

/// <summary>
/// Default <see cref="ICatReceiveRegistry"/>. Every call to <c>AddCatEventProcessor</c> adds its message types to the one registry of the service.
/// </summary>
internal sealed class ReceiveRegistry : ICatReceiveRegistry
{
    private readonly List<CatReceiveRegistration> _registrations = new List<CatReceiveRegistration>();

    /// <summary>
    /// Creates an empty registry.
    /// </summary>
    public ReceiveRegistry()
    {
    }

    /// <summary>
    /// Creates the registry with the given message types.
    /// </summary>
    /// <param name="registrations">The declared message types.</param>
    public ReceiveRegistry(IEnumerable<CatReceiveRegistration> registrations)
    {
        Add(registrations);
    }

    /// <inheritdoc />
    public IReadOnlyList<CatReceiveRegistration> Registrations => _registrations;

    /// <summary>
    /// Adds the message types of one call. It runs at registration, before the host starts, so it needs no lock.
    /// </summary>
    /// <param name="registrations">The message types of the call.</param>
    /// <exception cref="InvalidOperationException">A message type is declared twice, or two message types get the same configuration name.</exception>
    public void Add(IEnumerable<CatReceiveRegistration> registrations)
    {
        foreach (var registration in registrations)
        {
            if (_registrations.Any(existing => existing.MessageType == registration.MessageType))
            {
                throw new InvalidOperationException(
                    $"{registration.MessageType.FullName} is declared in two calls of AddCatEventProcessor. Declare a message type once, because its settings would clash.");
            }

            var clash = _registrations.FirstOrDefault(existing =>
                string.Equals(existing.ConfigurationName, registration.ConfigurationName, StringComparison.OrdinalIgnoreCase));
            if (clash != null)
            {
                throw new InvalidOperationException(
                    $"{clash.MessageType.FullName} and {registration.MessageType.FullName} share the configuration name {registration.ConfigurationName}, " +
                    "so they would share one configuration section and one development endpoint. Give one of them its own name, " +
                    $"such as Receive<{registration.MessageType.Name}>(receive => receive.ConfigurationName = \"Other{registration.MessageType.Name}\").");
            }

            _registrations.Add(registration);
        }
    }
}

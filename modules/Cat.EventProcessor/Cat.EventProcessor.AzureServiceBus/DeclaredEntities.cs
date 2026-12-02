using Cat.EventProcessor.Abstractions;
using Cat.Messaging.Abstractions;

namespace Cat.EventProcessor.AzureServiceBus;

/// <summary>
/// Works out the queue or topic of every declared message type before the listener or the topology helper calls the bus,
/// so a bad type never leaves the processors or the subscriptions half made. Throws one error that names every bad type,
/// like <c>EnsureTopologyAsync</c> of <c>Cat.Messaging</c>.
/// </summary>
internal static class DeclaredEntities
{
    /// <summary>
    /// Asks the name, the kind and the session setting of every declared message type from the name resolver.
    /// </summary>
    /// <param name="registrations">The declared message types.</param>
    /// <param name="nameResolver">The name resolver of the service, which a developer can replace.</param>
    /// <returns>One entity per declared message type, in the order of the declaration.</returns>
    /// <exception cref="InvalidOperationException">A message type cannot get a queue or topic. The error names every bad type.</exception>
    internal static IReadOnlyList<DeclaredEntity> Plan(IEnumerable<CatReceiveRegistration> registrations, ICatMessageNameResolver nameResolver)
    {
        var entities = new List<DeclaredEntity>();
        var problems = new List<string>();

        foreach (var registration in registrations)
        {
            try
            {
                var type = registration.MessageType;
                entities.Add(new DeclaredEntity(registration, nameResolver.GetName(type), nameResolver.GetKind(type),
                    nameResolver.RequiresSession(type)));
            }
            catch (ArgumentException exception)
            {
                problems.Add(exception.Message);
            }
        }

        if (problems.Count > 0)
        {
            throw new InvalidOperationException(
                "Some declared message types cannot get a queue or topic, so nothing was started or created:" + Environment.NewLine + "- " +
                string.Join(Environment.NewLine + "- ", problems));
        }

        return entities;
    }
}

/// <summary>
/// The queue or topic of one declared message type.
/// </summary>
internal sealed class DeclaredEntity
{
    /// <summary>
    /// Creates the entity of one declared message type.
    /// </summary>
    /// <param name="registration">The declared message type with its settings.</param>
    /// <param name="name">The name of the queue or topic.</param>
    /// <param name="kind">Whether the type is read from a queue or from a subscription on a topic.</param>
    /// <param name="requiresSession">Whether the queue or the subscription needs sessions.</param>
    public DeclaredEntity(CatReceiveRegistration registration, string name, CatMessageKind kind, bool requiresSession)
    {
        Registration = registration;
        Name = name;
        Kind = kind;
        RequiresSession = requiresSession;
    }

    /// <summary>
    /// The declared message type with its settings.
    /// </summary>
    public CatReceiveRegistration Registration { get; }

    /// <summary>
    /// The name of the queue or topic.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Whether the type is read from a queue or from a subscription on a topic.
    /// </summary>
    public CatMessageKind Kind { get; }

    /// <summary>
    /// Whether the queue or the subscription needs sessions.
    /// </summary>
    public bool RequiresSession { get; }
}

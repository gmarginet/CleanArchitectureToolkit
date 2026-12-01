using System.Reflection;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Cat.Messaging.Abstractions;
using Microsoft.Extensions.Options;

namespace Cat.Messaging.AzureServiceBus;

/// <summary>
/// Default <see cref="ICatServiceBusTopology"/>, on the administration client.
/// </summary>
internal sealed class ServiceBusTopology : ICatServiceBusTopology
{
    private readonly ServiceBusAdministrationClient _admin;
    private readonly ICatMessageNameResolver _nameResolver;
    private readonly IOptions<CatServiceBusOptions> _options;

    /// <summary>
    /// Creates the topology helper.
    /// </summary>
    /// <param name="admin">The administration client. It needs the manage right.</param>
    /// <param name="nameResolver">Finds the entity name and the kind of a message type.</param>
    /// <param name="options">The settings of the transport, with the callbacks that change the queue and topic options.</param>
    public ServiceBusTopology(ServiceBusAdministrationClient admin, ICatMessageNameResolver nameResolver,
        IOptions<CatServiceBusOptions> options)
    {
        _admin = admin;
        _nameResolver = nameResolver;
        _options = options;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> EnsureTopologyAsync(IEnumerable<Assembly> assemblies, CancellationToken cancellationToken = default)
    {
        var entities = PlanEntities(FindMessageTypes(assemblies), _nameResolver);
        var created = new List<string>();

        foreach (var entity in entities)
        {
            try
            {
                if (entity.Kind == CatMessageKind.Command)
                {
                    if (await _admin.QueueExistsAsync(entity.Name, cancellationToken))
                    {
                        continue;
                    }

                    await _admin.CreateQueueAsync(
                        BuildQueueOptions(entity.Name, entity.RequiresSession, _options.Value.ConfigureQueue),
                        cancellationToken);
                    created.Add($"queue:{entity.Name}");
                }
                else
                {
                    if (await _admin.TopicExistsAsync(entity.Name, cancellationToken))
                    {
                        continue;
                    }

                    await _admin.CreateTopicAsync(BuildTopicOptions(entity.Name, _options.Value.ConfigureTopic), cancellationToken);
                    created.Add($"topic:{entity.Name}");
                }
            }
            catch (ServiceBusException exception) when (exception.Reason == ServiceBusFailureReason.MessagingEntityAlreadyExists)
            {
                // Another deploy made it between the check and the create. It exists, so it counts as skipped.
            }
        }

        return created;
    }

    /// <summary>
    /// Works out the queue or topic of every message type before the first call to the bus, so a bad type never leaves
    /// the topology half made. Throws one error that names every bad type.
    /// </summary>
    internal static IReadOnlyList<PlannedEntity> PlanEntities(IEnumerable<Type> messageTypes, ICatMessageNameResolver nameResolver)
    {
        var entities = new List<PlannedEntity>();
        var problems = new List<string>();

        foreach (var type in messageTypes)
        {
            if (type.IsValueType)
            {
                problems.Add($"{type.FullName} is a value type. A message is a class, records included.");
                continue;
            }

            try
            {
                entities.Add(new PlannedEntity(nameResolver.GetName(type), nameResolver.GetKind(type), nameResolver.RequiresSession(type)));
            }
            catch (ArgumentException exception)
            {
                problems.Add(exception.Message);
            }
        }

        if (problems.Count > 0)
        {
            throw new InvalidOperationException(
                "Some message types cannot get a queue or topic, so nothing was created:" + Environment.NewLine + "- " +
                string.Join(Environment.NewLine + "- ", problems));
        }

        return entities;
    }

    /// <summary>
    /// Builds the options of a queue. Duplicate detection is on, so the bus drops a repeated message with the same
    /// message ID. The time window keeps the default of Azure Service Bus. The callback runs next, and the session
    /// setting is applied after it, because the message type decides it.
    /// </summary>
    internal static CreateQueueOptions BuildQueueOptions(string name, bool requiresSession, Action<CreateQueueOptions>? configure = null)
    {
        var options = new CreateQueueOptions(name) { RequiresSession = requiresSession, RequiresDuplicateDetection = true };
        configure?.Invoke(options);
        options.RequiresSession = requiresSession;
        return options;
    }

    /// <summary>
    /// Builds the options of a topic. Duplicate detection is on, so the bus drops a repeated message with the same
    /// message ID. The time window keeps the default of Azure Service Bus. The callback runs last.
    /// </summary>
    internal static CreateTopicOptions BuildTopicOptions(string name, Action<CreateTopicOptions>? configure = null)
    {
        var options = new CreateTopicOptions(name) { RequiresDuplicateDetection = true };
        configure?.Invoke(options);
        return options;
    }

    /// <summary>
    /// Finds the concrete message types. A value type is found too, so <see cref="PlanEntities"/> can report it.
    /// Two types with the same name on the bus give one entity.
    /// </summary>
    internal static IEnumerable<Type> FindMessageTypes(IEnumerable<Assembly> assemblies)
    {
        return assemblies
            .SelectMany(GetTypesSafely)
            .Where(type => (type.IsClass || type.IsValueType) && type is { IsAbstract: false, IsGenericTypeDefinition: false }
                           && (typeof(ICatEventMessage).IsAssignableFrom(type) || typeof(ICatCommandMessage).IsAssignableFrom(type)))
            .Distinct();
    }

    /// <summary>
    /// A queue or topic that <see cref="EnsureTopologyAsync"/> makes when it does not exist.
    /// </summary>
    internal sealed record PlannedEntity(string Name, CatMessageKind Kind, bool RequiresSession);

    private static IEnumerable<Type> GetTypesSafely(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            return exception.Types.Where(type => type is not null)!;
        }
    }
}

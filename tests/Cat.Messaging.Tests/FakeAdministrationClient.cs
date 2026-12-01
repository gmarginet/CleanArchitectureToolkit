using Azure;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;

namespace Cat.Messaging.Tests;

/// <summary>
/// An administration client that talks to no bus. It records the calls, and can fail on purpose.
/// </summary>
public class FakeAdministrationClient : ServiceBusAdministrationClient
{
    public List<string> Calls { get; } = [];

    /// <summary>
    /// Queues whose runtime properties cannot be read.
    /// </summary>
    public HashSet<string> BrokenQueues { get; } = [];

    /// <summary>
    /// When true, every create fails as if another deploy made the entity first.
    /// </summary>
    public bool CreateFindsTheEntity { get; set; }

    public long DeadLetterCount { get; set; } = 3;

    public override Task<Response<bool>> QueueExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        Calls.Add($"exists queue:{name}");
        return Task.FromResult(Response.FromValue(false, null!));
    }

    public override Task<Response<bool>> TopicExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        Calls.Add($"exists topic:{name}");
        return Task.FromResult(Response.FromValue(false, null!));
    }

    public override Task<Response<QueueProperties>> CreateQueueAsync(CreateQueueOptions options, CancellationToken cancellationToken = default)
    {
        Calls.Add($"create queue:{options.Name}");
        throw CreateFindsTheEntity
            ? new ServiceBusException("It exists.", ServiceBusFailureReason.MessagingEntityAlreadyExists, options.Name)
            : new NotSupportedException("The fake makes no entities.");
    }

    public override Task<Response<TopicProperties>> CreateTopicAsync(CreateTopicOptions options, CancellationToken cancellationToken = default)
    {
        Calls.Add($"create topic:{options.Name}");
        throw CreateFindsTheEntity
            ? new ServiceBusException("It exists.", ServiceBusFailureReason.MessagingEntityAlreadyExists, options.Name)
            : new NotSupportedException("The fake makes no entities.");
    }

    public override Task<Response<QueueRuntimeProperties>> GetQueueRuntimePropertiesAsync(string name, CancellationToken cancellationToken = default)
    {
        Calls.Add($"read queue:{name}");
        if (BrokenQueues.Contains(name))
        {
            throw new ServiceBusException("The queue cannot be read.", ServiceBusFailureReason.MessagingEntityNotFound, name);
        }

        var properties = ServiceBusModelFactory.QueueRuntimeProperties(name, deadLetterMessageCount: DeadLetterCount);
        return Task.FromResult(Response.FromValue(properties, null!));
    }

    public override Task<Response<SubscriptionRuntimeProperties>> GetSubscriptionRuntimePropertiesAsync(string topicName, string subscriptionName,
        CancellationToken cancellationToken = default)
    {
        Calls.Add($"read subscription:{topicName}/{subscriptionName}");
        var properties = ServiceBusModelFactory.SubscriptionRuntimeProperties(topicName, subscriptionName, deadLetterMessageCount: DeadLetterCount);
        return Task.FromResult(Response.FromValue(properties, null!));
    }
}

using System;
using System.Linq;
using Cat.FluentWorkflows.Abstractions;
using Cat.Messaging.Abstractions;
using Cat.Sagas.Abstractions;
using Cat.Sagas.Steps;
using Cat.ServiceRequests.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Cat.Sagas.Extensions;

/// <summary>
/// Registration helpers for the sagas module.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the runner, the dispatcher, the JSON serializer and the wait step.
    /// Register a store too, such as <see cref="AddCatSagasInMemoryStore"/>. The module needs the fluent workflows module and the messaging module as well.
    /// Call it after <c>AddCatMessagingModule</c>, because it wraps the name resolver of the messaging module, so <see cref="CatSagaTimeout"/>
    /// goes to the queue of this service.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="timeoutQueueName">
    /// The name of the queue of the timeout messages of this service, such as <c>Orders.SagaTimeout</c>. Every service with sagas needs a name of its own,
    /// or the services take each other's timeouts.
    /// </param>
    /// <exception cref="ArgumentException">The name is empty or longer than 260 characters.</exception>
    public static void AddCatSagasModule(this IServiceCollection services, string timeoutQueueName)
    {
        if (string.IsNullOrWhiteSpace(timeoutQueueName) || timeoutQueueName.Length > MaxQueueNameLength)
        {
            throw new ArgumentException(
                $"Give the timeout queue a name of 1 to {MaxQueueNameLength} characters that belongs to this service, such as Orders.SagaTimeout.",
                nameof(timeoutQueueName));
        }

        AddTimeoutName(services, timeoutQueueName);
        services.TryAddSingleton<ICatSagaSerializer, SystemTextJsonSagaSerializer>();
        services.TryAddScoped<CatSagaContext>();
        services.TryAddScoped<ICatSagaContext>(provider => provider.GetRequiredService<CatSagaContext>());
        services.TryAddSingleton(new CatSagaOptions());
        services.TryAddSingleton<CatSagaRegistry>();
        services.TryAddScoped<CatSagaEngine>();
        services.TryAddScoped<ICatSagaRunner, CatSagaRunner>();
        services.TryAddScoped<ICatSagaDispatcher, CatSagaDispatcher>();
        services.TryAddTransient(typeof(CatSendAndWaitStep<,>));
        services.TryAddScoped<ICatServiceRequestHandler<CatSagaTimeout>, CatSagaTimeoutHandler>();
    }

    /// <summary>
    /// The longest name that Azure Service Bus accepts for a queue.
    /// </summary>
    private const int MaxQueueNameLength = 260;

    private static void AddTimeoutName(IServiceCollection services, string timeoutQueueName)
    {
        var existing = services.LastOrDefault(descriptor => descriptor.ServiceType == typeof(ICatMessageNameResolver) && !descriptor.IsKeyedService);
        if (existing == null)
        {
            // A test with a fake sender needs no names. A service that adds the messaging module later gets a clear error at the first name.
            services.AddSingleton<ICatMessageNameResolver>(new CatSagaTimeoutNameResolver(null, timeoutQueueName));
            return;
        }

        services.Remove(existing);
        services.Add(ServiceDescriptor.Describe(typeof(ICatMessageNameResolver),
            provider => new CatSagaTimeoutNameResolver(CreateInner(provider, existing), timeoutQueueName), existing.Lifetime));
    }

    private static ICatMessageNameResolver CreateInner(IServiceProvider provider, ServiceDescriptor descriptor)
    {
        if (descriptor.ImplementationInstance != null)
        {
            return (ICatMessageNameResolver)descriptor.ImplementationInstance;
        }

        if (descriptor.ImplementationFactory != null)
        {
            return (ICatMessageNameResolver)descriptor.ImplementationFactory(provider);
        }

        return (ICatMessageNameResolver)ActivatorUtilities.CreateInstance(provider, descriptor.ImplementationType!);
    }

    /// <summary>
    /// Registers the store that keeps the instances in memory. Use it for tests and for trying a saga, not for a real service.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    public static void AddCatSagasInMemoryStore(this IServiceCollection services)
    {
        services.TryAddSingleton<CatInMemorySagaStore>();
        services.TryAddSingleton<ICatSagaStore>(provider => provider.GetRequiredService<CatInMemorySagaStore>());
        services.TryAddSingleton<ICatSagaMaintenanceStore>(provider => provider.GetRequiredService<CatInMemorySagaStore>());
    }

    /// <summary>
    /// Tells the engine that the outbox of <c>Cat.Messaging</c> is on. The engine then hands the request to the sender first and saves once,
    /// so the instance and the outbox row commit together. Call it next to the outbox registration, in any order with <see cref="AddCatSagasModule"/>.
    /// Without the outbox, do not call it. The request would go out before the instance is saved.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    public static void AddCatSagasOutbox(this IServiceCollection services)
    {
        services.RemoveAll<CatSagaOptions>();
        services.AddSingleton(new CatSagaOptions { SendBeforeSave = true });
    }

    /// <summary>
    /// Registers a workflow as a saga, so the runner can start it and the dispatcher can resume it.
    /// The workflow itself is registered by the fluent workflows module.
    /// </summary>
    /// <typeparam name="TWorkflow">The workflow.</typeparam>
    /// <typeparam name="TWorkflowState">The state of the workflow. It must be serializable.</typeparam>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="name">
    /// The name every instance stores, so the dispatcher finds the workflow again. Leave it empty to use the full name of the workflow class.
    /// Give a name when you want to be free to rename or move the class. Never change the name while instances wait.
    /// </param>
    public static void AddCatSaga<TWorkflow, TWorkflowState>(this IServiceCollection services, string? name = null)
        where TWorkflow : ICatWorkflow<TWorkflowState>
        where TWorkflowState : class, ICatWorkflowState<TWorkflowState>
    {
        services.AddSingleton<ICatSagaDefinition>(new CatSagaDefinition<TWorkflow, TWorkflowState>(name));
    }

    /// <summary>
    /// Registers the handler that gives an answer message to the waiting saga. Declare the message type with <c>Receive</c> on the event processor too.
    /// </summary>
    /// <typeparam name="TAnswer">The answer message. It is a message and a service request at the same time.</typeparam>
    /// <param name="services">The service collection to add to.</param>
    public static void AddCatSagaAnswer<TAnswer>(this IServiceCollection services)
        where TAnswer : class, ICatMessage, ICatServiceRequest
    {
        services.AddScoped<ICatServiceRequestHandler<TAnswer>, CatSagaAnswerHandler<TAnswer>>();
    }
}

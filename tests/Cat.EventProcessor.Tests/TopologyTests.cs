using Azure;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Cat.EventProcessor.Abstractions;
using Cat.EventProcessor.AzureServiceBus;
using Cat.Messaging.Abstractions;
using Cat.Messaging.Extensions;
using Cat.ServiceRequests.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Cat.EventProcessor.Tests;

/// <summary>
/// The check of the declared message types, and <see cref="EventProcessorTopology.EnsureSubscriptionsAsync"/> on a fake administration client.
/// </summary>
[TestFixture]
public class TopologyTests
{
    private static readonly ICatMessageNameResolver Resolver =
        new ServiceCollection().AddCatMessagingModule().BuildServiceProvider().GetRequiredService<ICatMessageNameResolver>();

    [Test]
    public void Plan_NamesEveryBadTypeInOneError()
    {
        var registrations = new[]
        {
            Register<OrderPlaced>(),
            Register<StatusChanged<OrderPlaced>>(),
            Register<EventAndCommand>()
        };

        var exception = Assert.Throws<InvalidOperationException>(() => DeclaredEntities.Plan(registrations, Resolver));

        Assert.That(exception!.Message, Does.Contain("generic").And.Contain(nameof(EventAndCommand)));
        Assert.That(exception.Message.Split(Environment.NewLine), Has.Length.EqualTo(3));
    }

    [Test]
    public void Plan_GivesTheNameTheKindAndTheSessionOfEveryType()
    {
        var entities = DeclaredEntities.Plan([Register<OrderPlaced>(), Register<ReserveStock>(), Register<OrderStatusChanged>()], Resolver);

        Assert.That(entities.Select(entity => (entity.Name, entity.Kind, entity.RequiresSession)), Is.EqualTo(new[]
        {
            (typeof(OrderPlaced).FullName!, CatMessageKind.Event, false),
            (typeof(ReserveStock).FullName!, CatMessageKind.Command, false),
            (typeof(OrderStatusChanged).FullName!, CatMessageKind.Event, true)
        }));
    }

    [Test]
    public async Task EnsureSubscriptions_CreatesNothingWhenOneTypeIsBad()
    {
        var admin = new FakeAdministrationClient();
        var topology = CreateTopology(admin, "inventory", Register<OrderPlaced>(), Register<EventAndCommand>());

        await Assert.ThrowsAsync<InvalidOperationException>(() => topology.EnsureSubscriptionsAsync());

        Assert.That(admin.Calls, Is.Empty);
    }

    [Test]
    public async Task EnsureSubscriptions_CountsASubscriptionThatAnotherDeployMadeAsSkipped()
    {
        var admin = new FakeAdministrationClient { CreateFindsTheEntity = true };
        var topology = CreateTopology(admin, "inventory", Register<OrderPlaced>(), Register<OrderStatusChanged>());

        var created = await topology.EnsureSubscriptionsAsync();

        Assert.That(created, Is.Empty);
        Assert.That(admin.Calls.Count(call => call.StartsWith("create")), Is.EqualTo(2));
    }

    [Test]
    public async Task EnsureSubscriptions_TurnsSessionsOnForAnEventThatNeedsThem()
    {
        var admin = new FakeAdministrationClient();
        var topology = CreateTopology(admin, "inventory", Register<OrderPlaced>(), Register<OrderStatusChanged>());

        await topology.EnsureSubscriptionsAsync();

        Assert.That(admin.Calls, Does.Contain($"create subscription:{typeof(OrderPlaced).FullName}/inventory session:False"));
        Assert.That(admin.Calls, Does.Contain($"create subscription:{typeof(OrderStatusChanged).FullName}/inventory session:True"));
    }

    [Test]
    public async Task EnsureSubscriptions_NeedsNoSubscriptionNameWithoutEvents()
    {
        var admin = new FakeAdministrationClient();
        var topology = CreateTopology(admin, "", Register<ReserveStock>());

        var created = await topology.EnsureSubscriptionsAsync();

        Assert.That(created, Is.Empty);
        Assert.That(admin.Calls, Is.Empty);
    }

    [Test]
    public async Task EnsureSubscriptions_NeedsASubscriptionNameForAnEvent()
    {
        var topology = CreateTopology(new FakeAdministrationClient(), "", Register<OrderPlaced>());

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => topology.EnsureSubscriptionsAsync());

        Assert.That(exception!.Message, Does.Contain("SubscriptionName"));
    }

    [Test]
    public async Task Start_StartsNoProcessorWhenOneTypeIsBad()
    {
        var status = new ListenerStatus();
        await using var listener = new ServiceBusListener(
            new ServiceBusClient("Endpoint=sb://unused.servicebus.windows.net/;SharedAccessKeyName=a;SharedAccessKey=YQ=="),
            new ReceiveRegistry([Register<OrderPlaced>(), Register<StatusChanged<OrderPlaced>>()]), Resolver, null!,
            Options.Create(new CatEventProcessorServiceBusOptions { SubscriptionName = "inventory" }), status,
            NullLogger<ServiceBusListener>.Instance,
            new ServiceCollection().BuildServiceProvider().GetRequiredService<IServiceProviderIsService>());

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => listener.StartAsync(CancellationToken.None));

        Assert.That(exception!.Message, Does.Contain("generic"));
        Assert.That(status.Count, Is.Zero);
    }

    [Test]
    public async Task Start_NamesEveryEventWhenTheSubscriptionNameIsMissing()
    {
        await using var listener = new ServiceBusListener(
            new ServiceBusClient("Endpoint=sb://unused.servicebus.windows.net/;SharedAccessKeyName=a;SharedAccessKey=YQ=="),
            new ReceiveRegistry([Register<ReserveStock>(), Register<OrderPlaced>(), Register<OrderStatusChanged>()]), Resolver, null!,
            Options.Create(new CatEventProcessorServiceBusOptions()), new ListenerStatus(), NullLogger<ServiceBusListener>.Instance,
            new ServiceCollection().BuildServiceProvider().GetRequiredService<IServiceProviderIsService>());

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => listener.StartAsync(CancellationToken.None));

        Assert.That(exception!.Message, Does.Contain("OrderPlaced, OrderStatusChanged are events").And.Contain("SubscriptionName"));
    }

    private static CatReceiveRegistration Register<T>() => new(typeof(T), new CatReceiveOptions());

    private static EventProcessorTopology CreateTopology(ServiceBusAdministrationClient admin, string subscription,
        params CatReceiveRegistration[] registrations) =>
        new(admin, new ReceiveRegistry(registrations), Resolver,
            Options.Create(new CatEventProcessorServiceBusOptions { SubscriptionName = subscription }));

    /// <summary>
    /// An administration client that talks to no bus. It records the calls, and can fail on a create as if another deploy made the entity first.
    /// </summary>
    private sealed class FakeAdministrationClient : ServiceBusAdministrationClient
    {
        public List<string> Calls { get; } = [];

        public bool CreateFindsTheEntity { get; init; }

        public override Task<Response<bool>> SubscriptionExistsAsync(string topicName, string subscriptionName,
            CancellationToken cancellationToken = default)
        {
            Calls.Add($"exists subscription:{topicName}/{subscriptionName}");
            return Task.FromResult(Response.FromValue(false, null!));
        }

        public override Task<Response<SubscriptionProperties>> CreateSubscriptionAsync(CreateSubscriptionOptions options,
            CancellationToken cancellationToken = default)
        {
            Calls.Add($"create subscription:{options.TopicName}/{options.SubscriptionName} session:{options.RequiresSession}");
            if (CreateFindsTheEntity)
            {
                throw new ServiceBusException("It exists.", ServiceBusFailureReason.MessagingEntityAlreadyExists, options.TopicName);
            }

            return Task.FromResult(Response.FromValue<SubscriptionProperties>(null!, null!));
        }
    }
}

/// <summary>
/// An event whose subscription needs sessions.
/// </summary>
[CatMessage(RequiresSession = true)]
public class OrderStatusChanged : CatEventMessage, ICatSessionMessage, ICatServiceRequest
{
    public string SessionId { get; set; } = string.Empty;
}

/// <summary>
/// A generic event without a name, which gets no topic by convention.
/// </summary>
public class StatusChanged<T> : CatEventMessage, ICatServiceRequest;

/// <summary>
/// A type that is both an event and a command message.
/// </summary>
public class EventAndCommand : CatEventMessage, ICatCommandMessage, ICatServiceRequest;

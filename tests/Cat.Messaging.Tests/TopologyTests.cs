using Cat.Messaging.AzureServiceBus;
using Microsoft.Extensions.Options;

namespace Cat.Messaging.Tests;

[TestFixture]
public class TopologyTests
{
    private readonly CatMessageNameResolver _resolver = new();

    [Test]
    public void PlanEntities_NamesEveryBadTypeInOneError()
    {
        Type[] types = [typeof(OrderPlaced), BadMessageTypes.EventAndCommand, BadMessageTypes.ValueTypeEvent, BadMessageTypes.TooLong];

        var exception = Assert.Throws<InvalidOperationException>(() => ServiceBusTopology.PlanEntities(types, _resolver));

        Assert.That(exception!.Message, Does.Contain(BadMessageTypes.EventAndCommand.Name));
        Assert.That(exception.Message, Does.Contain(BadMessageTypes.ValueTypeEvent.FullName));
        Assert.That(exception.Message, Does.Contain("260"));
        Assert.That(exception.Message, Does.Not.Contain(typeof(OrderPlaced).FullName));
    }

    [Test]
    public void PlanEntities_GivesAQueueForACommandAndATopicForAnEvent()
    {
        var entities = ServiceBusTopology.PlanEntities([typeof(ReserveStock), typeof(OrderPlaced), typeof(PaymentExpired)], _resolver);

        Assert.That(entities, Is.EqualTo(new[]
        {
            new ServiceBusTopology.PlannedEntity("Cat.Messaging.Tests.ReserveStock", Abstractions.CatMessageKind.Command, false),
            new ServiceBusTopology.PlannedEntity("Cat.Messaging.Tests.OrderPlaced", Abstractions.CatMessageKind.Event, false),
            new ServiceBusTopology.PlannedEntity("payment-expired", Abstractions.CatMessageKind.Command, true)
        }));
    }

    [Test]
    public void FindMessageTypes_FindsAValueTypeSoItCanBeReported()
    {
        Assert.That(ServiceBusTopology.FindMessageTypes([BadMessageTypes.Assembly]), Does.Contain(BadMessageTypes.ValueTypeEvent));
    }

    [Test]
    public async Task EnsureTopology_WithABadType_CallsTheBusNever()
    {
        var admin = new FakeAdministrationClient();
        var topology = new ServiceBusTopology(admin, _resolver, Options.Create(new CatServiceBusOptions()));

        await Assert.ThrowsAsync<InvalidOperationException>(() => topology.EnsureTopologyAsync([BadMessageTypes.Assembly]));

        Assert.That(admin.Calls, Is.Empty);
    }

    [Test]
    public async Task EnsureTopology_AnEntityThatAnotherDeployMadeInTheMeantime_CountsAsSkipped()
    {
        var admin = new FakeAdministrationClient { CreateFindsTheEntity = true };
        var topology = new ServiceBusTopology(admin, _resolver, Options.Create(new CatServiceBusOptions()));

        var created = await topology.EnsureTopologyAsync([typeof(ReserveStock).Assembly]);

        Assert.That(created, Is.Empty);
        Assert.That(admin.Calls, Does.Contain("create queue:Cat.Messaging.Tests.ReserveStock"));
        Assert.That(admin.Calls, Does.Contain("create topic:Cat.Messaging.Tests.OrderPlaced"));
    }
}

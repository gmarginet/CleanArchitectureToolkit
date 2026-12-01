using Cat.Messaging.Abstractions;

namespace Cat.Messaging.Tests;

[TestFixture]
public class NameResolverTests
{
    private readonly CatMessageNameResolver _resolver = new();

    [Test]
    public void GetName_UsesTheFullNameOfTheTypeByConvention()
    {
        Assert.That(_resolver.GetName(typeof(OrderPlaced)), Is.EqualTo("Cat.Messaging.Tests.OrderPlaced"));
    }

    [Test]
    public void GetName_GivesTwoTypesWithTheSameNameInTwoNamespacesTwoNames()
    {
        Assert.That(_resolver.GetName(typeof(OrderPlaced)), Is.Not.EqualTo(_resolver.GetName(typeof(Other.OrderPlaced))));
    }

    [Test]
    public void GetName_UsesAPeriodForANestedType()
    {
        Assert.That(_resolver.GetName(typeof(Holder.Nested)), Is.EqualTo("Cat.Messaging.Tests.NameResolverTests.Holder.Nested"));
    }

    [Test]
    public void GetName_UsesTheAttributeName()
    {
        Assert.That(_resolver.GetName(typeof(PaymentExpired)), Is.EqualTo("payment-expired"));
    }

    [Test]
    public void GetName_ThrowsForAGenericTypeWithoutAName()
    {
        var exception = Assert.Throws<ArgumentException>(() => _resolver.GetName(typeof(Envelope<OrderPlaced>)));

        Assert.That(exception!.Message, Does.Contain("generic"));
    }

    [Test]
    public void GetName_UsesTheAttributeNameOfAGenericType()
    {
        Assert.That(_resolver.GetName(typeof(NamedEnvelope<OrderPlaced>)), Is.EqualTo("named-envelope"));
    }

    [Test]
    public void GetName_ThrowsForAFullNameLongerThan260Characters()
    {
        var exception = Assert.Throws<ArgumentException>(() => _resolver.GetName(BadMessageTypes.TooLong));

        Assert.That(exception!.Message, Does.Contain("260"));
    }

    [Test]
    public void GetName_KeepsAFullNameOfExactly260Characters()
    {
        Assert.That(_resolver.GetName(BadMessageTypes.LongestAllowed), Has.Length.EqualTo(260));
    }

    public static class Holder
    {
        public class Nested : CatEventMessage;
    }

    public class Envelope<T> : CatEventMessage;

    [CatMessage(Name = "named-envelope")]
    public class NamedEnvelope<T> : CatEventMessage;

    [Test]
    public void RequiresSession_IsOffByConventionAndOnFromTheAttribute()
    {
        Assert.That(_resolver.RequiresSession(typeof(ReserveStock)), Is.False);
        Assert.That(_resolver.RequiresSession(typeof(PaymentExpired)), Is.True);
    }

    [Test]
    public void GetKind_TellsEventsFromCommandMessages()
    {
        Assert.That(_resolver.GetKind(typeof(OrderPlaced)), Is.EqualTo(CatMessageKind.Event));
        Assert.That(_resolver.GetKind(typeof(ReserveStock)), Is.EqualTo(CatMessageKind.Command));
    }

    [Test]
    public void GetKind_ThrowsForATypeThatIsNotAMessage()
    {
        Assert.Throws<ArgumentException>(() => _resolver.GetKind(typeof(NotAMessage)));
    }
}

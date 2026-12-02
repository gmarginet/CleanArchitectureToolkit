using System.Globalization;
using Cat.Messaging.Abstractions;
using Cat.Messaging.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Messaging.Tests;

[TestFixture]
public class CultureSenderTests
{
    private CultureInfo _originalCulture = null!;
    private CultureInfo _originalUICulture = null!;
    private FakeTransport _transport = null!;
    private ServiceProvider _provider = null!;

    [SetUp]
    public void SetUp()
    {
        _originalCulture = CultureInfo.CurrentCulture;
        _originalUICulture = CultureInfo.CurrentUICulture;
        _transport = new FakeTransport();
        var services = new ServiceCollection();
        services.AddSingleton<ICatMessageTransport>(_transport);
        services.AddCatMessagingModule();
        _provider = services.BuildServiceProvider();
    }

    [TearDown]
    public void TearDown()
    {
        CultureInfo.CurrentCulture = _originalCulture;
        CultureInfo.CurrentUICulture = _originalUICulture;
        _provider.Dispose();
    }

    [Test]
    public async Task Send_PutsTheFormattingCultureInCultureAndTheLanguageInUICulture()
    {
        CultureInfo.CurrentCulture = new CultureInfo("nl-BE");
        CultureInfo.CurrentUICulture = new CultureInfo("en");

        await _provider.GetRequiredService<ICatMessageSender>().SendAsync(new ReserveStock { Quantity = 1 });

        var properties = _transport.Sent.Single().Properties;
        Assert.That(properties[CatMessageProperties.Culture], Is.EqualTo("nl-BE"));
        Assert.That(properties[CatMessageProperties.UICulture], Is.EqualTo("en"));
    }

    [Test]
    public async Task Publish_PutsBothCulturesOnTheMessage()
    {
        CultureInfo.CurrentCulture = new CultureInfo("en-GB");
        CultureInfo.CurrentUICulture = new CultureInfo("nl");

        await _provider.GetRequiredService<ICatMessageSender>().PublishAsync(new OrderPlaced());

        var properties = _transport.Sent.Single().Properties;
        Assert.That(properties[CatMessageProperties.Culture], Is.EqualTo("en-GB"));
        Assert.That(properties[CatMessageProperties.UICulture], Is.EqualTo("nl"));
    }

    [Test]
    public async Task Send_LeavesEachCulturePropertyOutForTheInvariantCulture()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = new CultureInfo("en");

        await _provider.GetRequiredService<ICatMessageSender>().SendAsync(new ReserveStock { Quantity = 1 });

        var properties = _transport.Sent.Single().Properties;
        Assert.That(properties.ContainsKey(CatMessageProperties.Culture), Is.False);
        Assert.That(properties[CatMessageProperties.UICulture], Is.EqualTo("en"));
    }

    [Test]
    public async Task Send_LeavesBothCulturePropertiesOutForTheInvariantCulture()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

        await _provider.GetRequiredService<ICatMessageSender>().SendAsync(new ReserveStock { Quantity = 1 });

        var properties = _transport.Sent.Single().Properties;
        Assert.That(properties.ContainsKey(CatMessageProperties.Culture), Is.False);
        Assert.That(properties.ContainsKey(CatMessageProperties.UICulture), Is.False);
    }
}

using Cat.Messaging.Abstractions;
using Cat.Messaging.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Messaging.Tests;

[TestFixture]
public class TokenSenderTests
{
    private FakeTransport _transport = null!;

    private ServiceProvider Build(ICatTokenProvider? provider)
    {
        _transport = new FakeTransport();
        var services = new ServiceCollection();
        services.AddSingleton<ICatMessageTransport>(_transport);
        if (provider != null)
        {
            services.AddSingleton(provider);
        }

        services.AddCatMessagingModule();
        return services.BuildServiceProvider();
    }

    [Test]
    public async Task Send_PutsTheTokenOfTheCurrentUserInTheAuthorizationProperty()
    {
        using var root = Build(new FakeTokenProvider());
        using var scope = root.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ICatMessageSender>().SendAsync(new ReserveStock { Quantity = 1 });

        Assert.That(_transport.Sent.Single().Properties[CatMessageProperties.Authorization], Is.EqualTo("Bearer user-token"));
    }

    [Test]
    public async Task Send_AsksForTheTokenOfTheSystemForAScheduledMessage()
    {
        using var root = Build(new FakeTokenProvider());
        using var scope = root.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ICatMessageSender>()
            .SendAsync(new ReserveStock { Quantity = 1 }, DateTimeOffset.UtcNow.AddHours(24));

        Assert.That(_transport.Sent.Single().Properties[CatMessageProperties.Authorization], Is.EqualTo("Bearer system-token"));
    }

    [Test]
    public async Task SystemSend_AsksForTheTokenOfTheSystemAlsoWhenTheMessageIsNotScheduled()
    {
        using var root = Build(new FakeTokenProvider());
        using var scope = root.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ICatSystemMessageSender>().SendAsync(new ReserveStock { Quantity = 1 });

        Assert.That(_transport.Sent.Single().Properties[CatMessageProperties.Authorization], Is.EqualTo("Bearer system-token"));
    }

    [Test]
    public async Task SystemPublish_AsksForTheTokenOfTheSystem()
    {
        using var root = Build(new FakeTokenProvider());
        using var scope = root.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ICatSystemMessageSender>().PublishAsync(new OrderPlaced());

        Assert.That(_transport.Sent.Single().Properties[CatMessageProperties.Authorization], Is.EqualTo("Bearer system-token"));
    }

    [Test]
    public async Task SystemSend_WithoutAProvider_FailsInsteadOfSendingAnAnonymousMessage()
    {
        using var root = Build(null);
        using var scope = root.CreateScope();

        await Assert.ThatAsync(() =>
            scope.ServiceProvider.GetRequiredService<ICatSystemMessageSender>().SendAsync(new ReserveStock { Quantity = 1 }),
            Throws.InvalidOperationException);

        Assert.That(_transport.Sent, Is.Empty);
    }

    [Test]
    public async Task Send_OfTheNormalSender_StillAsksForTheCurrentUser()
    {
        using var root = Build(new FakeTokenProvider());
        using var scope = root.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ICatMessageSender>().PublishAsync(new OrderPlaced());

        Assert.That(_transport.Sent.Single().Properties[CatMessageProperties.Authorization], Is.EqualTo("Bearer user-token"));
    }

    [Test]
    public async Task Send_AddsNoPropertyWithoutAProvider()
    {
        using var root = Build(null);
        using var scope = root.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ICatMessageSender>().SendAsync(new ReserveStock { Quantity = 1 });

        Assert.That(_transport.Sent.Single().Properties, Does.Not.ContainKey(CatMessageProperties.Authorization));
    }

    [Test]
    public async Task Send_AddsNoPropertyWhenTheProviderGivesNoToken()
    {
        using var root = Build(new FakeTokenProvider(returnNothing: true));
        using var scope = root.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ICatMessageSender>().SendAsync(new ReserveStock { Quantity = 1 });

        Assert.That(_transport.Sent.Single().Properties, Does.Not.ContainKey(CatMessageProperties.Authorization));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("  ")]
    public async Task SystemSend_WhenTheProviderGivesNoSystemToken_FailsInsteadOfSendingAnAnonymousMessage(string? systemToken)
    {
        using var root = Build(new FakeTokenProvider(systemToken: systemToken));
        using var scope = root.CreateScope();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            scope.ServiceProvider.GetRequiredService<ICatSystemMessageSender>().PublishAsync(new OrderPlaced()));

        Assert.That(exception!.Message, Does.Contain(typeof(OrderPlaced).FullName));
        Assert.That(_transport.Sent, Is.Empty);
    }

    [Test]
    public async Task Send_AScheduledMessageWhenTheProviderGivesNoSystemToken_Fails()
    {
        using var root = Build(new FakeTokenProvider(systemToken: null));
        using var scope = root.CreateScope();

        await Assert.ThrowsAsync<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<ICatMessageSender>()
            .SendAsync(new ReserveStock { Quantity = 1 }, DateTimeOffset.UtcNow.AddHours(24)));

        Assert.That(_transport.Sent, Is.Empty);
    }

    [Test]
    public async Task Send_WhenTheProviderGivesNoUserToken_StillSendsWithoutAToken()
    {
        using var root = Build(new FakeTokenProvider(userToken: ""));
        using var scope = root.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ICatMessageSender>().SendAsync(new ReserveStock { Quantity = 1 });

        Assert.That(_transport.Sent.Single().Properties, Does.Not.ContainKey(CatMessageProperties.Authorization));
    }

    private sealed class FakeTokenProvider : ICatTokenProvider
    {
        private readonly string? _userToken;
        private readonly string? _systemToken;

        public FakeTokenProvider(bool returnNothing = false, string? userToken = "user-token", string? systemToken = "system-token")
        {
            _userToken = returnNothing ? null : userToken;
            _systemToken = returnNothing ? null : systemToken;
        }

        public Task<string?> GetTokenAsync(CatTokenSubject subject, CancellationToken cancellationToken = default) =>
            Task.FromResult(subject == CatTokenSubject.System ? _systemToken : _userToken);
    }
}

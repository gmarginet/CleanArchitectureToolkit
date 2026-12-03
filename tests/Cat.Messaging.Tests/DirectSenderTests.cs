using Cat.Messaging.Abstractions;
using Cat.Messaging.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Cat.Messaging.Tests;

[TestFixture]
public class DirectSenderTests
{
    private FakeTransport _transport = null!;
    private StoringSink _outbox = null!;

    // Stands in for the outbox: it takes the message and only stores it.
    private sealed class StoringSink : ICatOutgoingMessageSink
    {
        public List<CatOutgoingMessage> Stored { get; } = [];

        public Task AcceptAsync(CatOutgoingMessage message, CancellationToken cancellationToken = default)
        {
            Stored.Add(message);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeTokenProvider(string? systemToken = "system-token") : ICatTokenProvider
    {
        public List<CatTokenSubject> Asked { get; } = [];

        public Task<string?> GetTokenAsync(CatTokenSubject subject, CancellationToken cancellationToken = default)
        {
            Asked.Add(subject);
            return Task.FromResult(subject == CatTokenSubject.System ? systemToken : "user-token");
        }
    }

    private ServiceProvider Build(ICatTokenProvider? provider = null, bool outbox = true)
    {
        _transport = new FakeTransport();
        _outbox = new StoringSink();
        var services = new ServiceCollection();
        services.AddSingleton<ICatMessageTransport>(_transport);
        if (provider != null)
        {
            services.AddSingleton(provider);
        }

        services.AddCatMessagingModule();
        if (outbox)
        {
            services.Replace(ServiceDescriptor.Scoped<ICatOutgoingMessageSink>(_ => _outbox));
        }

        return services.BuildServiceProvider();
    }

    [Test]
    public async Task Publish_WithTheOutboxOn_GoesStraightToTheTransport()
    {
        using var root = Build();
        using var scope = root.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ICatDirectMessageSender>().PublishAsync(new OrderPlaced { OrderNumber = "1" });

        Assert.That(_transport.Sent, Has.Count.EqualTo(1));
        Assert.That(_outbox.Stored, Is.Empty);
    }

    [Test]
    public async Task Send_WithTheOutboxOn_GoesStraightToTheTransport()
    {
        using var root = Build();
        using var scope = root.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ICatDirectMessageSender>().SendAsync(new ReserveStock { Quantity = 1 });

        Assert.That(_transport.Sent.Single().Kind, Is.EqualTo(CatMessageKind.Command));
        Assert.That(_outbox.Stored, Is.Empty);
    }

    [Test]
    public async Task Publish_BuildsTheSameMessageAsTheNormalSender()
    {
        using var root = Build(outbox: false);
        using var scope = root.CreateScope();
        var message = new OrderPlaced { OrderNumber = "1" };

        await scope.ServiceProvider.GetRequiredService<ICatDirectMessageSender>().PublishAsync(message);
        await scope.ServiceProvider.GetRequiredService<ICatMessageSender>().PublishAsync(message);

        var direct = _transport.Sent[0];
        var normal = _transport.Sent[1];
        Assert.That(direct.EntityName, Is.EqualTo(normal.EntityName));
        Assert.That(direct.Kind, Is.EqualTo(CatMessageKind.Event));
        Assert.That(direct.Body, Is.EqualTo(normal.Body));
        Assert.That(direct.MessageId, Is.EqualTo(message.MessageId));
        Assert.That(direct.ScheduledAt, Is.Null);
    }

    [Test]
    public async Task Publish_WithoutASubject_CarriesNoTokenAndDoesNotAskTheProvider()
    {
        var provider = new FakeTokenProvider();
        using var root = Build(provider);
        using var scope = root.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ICatDirectMessageSender>().PublishAsync(new OrderPlaced());

        Assert.That(_transport.Sent.Single().Properties, Does.Not.ContainKey(CatMessageProperties.Authorization));
        Assert.That(provider.Asked, Is.Empty);
    }

    [Test]
    public async Task Publish_AsTheSystem_CarriesTheTokenOfTheSystem()
    {
        using var root = Build(new FakeTokenProvider());
        using var scope = root.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ICatDirectMessageSender>().PublishAsync(new OrderPlaced(), CatTokenSubject.System);

        Assert.That(_transport.Sent.Single().Properties[CatMessageProperties.Authorization], Is.EqualTo("Bearer system-token"));
    }

    [Test]
    public async Task Publish_AsTheCurrentUser_CarriesTheTokenOfTheUser()
    {
        using var root = Build(new FakeTokenProvider());
        using var scope = root.CreateScope();

        await scope.ServiceProvider.GetRequiredService<ICatDirectMessageSender>().PublishAsync(new OrderPlaced(), CatTokenSubject.CurrentUser);

        Assert.That(_transport.Sent.Single().Properties[CatMessageProperties.Authorization], Is.EqualTo("Bearer user-token"));
    }

    [Test]
    public async Task Publish_AsTheSystemWithoutAProvider_FailsInsteadOfSendingAnAnonymousMessage()
    {
        using var root = Build();
        using var scope = root.CreateScope();

        await Assert.ThatAsync(() =>
                scope.ServiceProvider.GetRequiredService<ICatDirectMessageSender>().PublishAsync(new OrderPlaced(), CatTokenSubject.System),
            Throws.InvalidOperationException);

        Assert.That(_transport.Sent, Is.Empty);
    }

    [Test]
    public async Task Publish_AsTheSystemWhenTheProviderGivesNoToken_Fails()
    {
        using var root = Build(new FakeTokenProvider(systemToken: null));
        using var scope = root.CreateScope();

        await Assert.ThatAsync(() =>
                scope.ServiceProvider.GetRequiredService<ICatDirectMessageSender>().PublishAsync(new OrderPlaced(), CatTokenSubject.System),
            Throws.InvalidOperationException);

        Assert.That(_transport.Sent, Is.Empty);
    }
}

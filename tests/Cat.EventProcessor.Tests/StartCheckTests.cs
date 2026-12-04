using Cat.EventProcessor.Abstractions;
using Cat.EventProcessor.Extensions;
using Cat.Inbox.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Cat.EventProcessor.Tests;

/// <summary>
/// The checks that stop the start of a service, on a real host with a transport that is not Service Bus.
/// The transport is registered before the event processor, so it would start first if the check ran in <c>StartAsync</c>.
/// </summary>
[TestFixture]
public class StartCheckTests
{
    private FakeTransport _transport = null!;

    [SetUp]
    public void SetUp() => _transport = new FakeTransport();

    private IHost Build(Action<CatReceiveOptions> configure, Action<IServiceCollection>? register = null)
    {
        var builder = Host.CreateEmptyApplicationBuilder(null);
        builder.Services.AddSingleton<IHostedService>(_transport);
        builder.Services.AddCatEventProcessor(builder.Configuration, processor => processor.Receive<OrderPlaced>(configure));
        register?.Invoke(builder.Services);
        return builder.Build();
    }

    [Test]
    public async Task Start_FailsWhenTheInboxIsOnAndNoInboxIsRegistered()
    {
        using var host = Build(options => options.UseInbox = true);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => host.StartAsync());

        Assert.That(exception!.Message, Does.Contain("OrderPlaced").And.Contain("AddCatInboxEfCore"));
        Assert.That(_transport.Started, Is.False);
    }

    [Test]
    public async Task Start_FailsWhenAPolicyIsSetAndNoAuthorizerIsRegistered()
    {
        using var host = Build(options => options.Policy = "PriceAdmin");

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => host.StartAsync());

        Assert.That(exception!.Message, Does.Contain("OrderPlaced").And.Contain("ICatMessageAuthorizer"));
        Assert.That(_transport.Started, Is.False);
    }

    [Test]
    public async Task Start_PassesWithAnInboxStore()
    {
        using var host = Build(options => options.UseInbox = true,
            services => services.AddScoped<ICatInboxStore>(_ => throw new NotSupportedException("The check must not create the store.")));

        await host.StartAsync();

        Assert.That(_transport.Started, Is.True);
    }

    [Test]
    public async Task Start_PassesWithAnInboxOfYourOwn()
    {
        using var host = Build(options => options.UseInbox = true,
            services => services.AddScoped<ICatHandledMessages>(_ => throw new NotSupportedException("The check must not create the inbox.")));

        await host.StartAsync();

        Assert.That(_transport.Started, Is.True);
    }

    [Test]
    public void AddCatEventProcessor_CalledTwice_RegistersTheCheckOnce()
    {
        var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
        var configuration = new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build();

        services.AddCatEventProcessor(configuration, processor => processor.Receive<OrderPlaced>());
        services.AddCatEventProcessor(configuration, processor => processor.Receive<ReserveStock>());

        Assert.That(services.Count(service => service.ServiceType == typeof(IHostedService)), Is.EqualTo(1));
    }

    private sealed class FakeTransport : IHostedService
    {
        public bool Started { get; private set; }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            Started = true;
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}

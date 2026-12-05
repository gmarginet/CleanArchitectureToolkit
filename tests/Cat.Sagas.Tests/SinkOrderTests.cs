using Cat.Messaging.Abstractions;
using Cat.Messaging.Extensions;
using Cat.Sagas.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Sagas.Tests;

/// <summary>
/// The engine reads the registered sink to decide whether the request goes out before or after the save of the instance.
/// A test without any sink is covered by <see cref="SagaTests"/>.
/// </summary>
[TestFixture]
public class SinkOrderTests
{
    private sealed class SendingSink : ICatOutgoingMessageSink
    {
        public Task AcceptAsync(CatOutgoingMessage message, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class StoringSink : ICatStoringMessageSink
    {
        public Task AcceptAsync(CatOutgoingMessage message, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private static Task<bool> WasSavedAtTheSendAsync<TSink>() where TSink : class, ICatOutgoingMessageSink =>
        WasSavedAtTheSendAsync(services => services.AddScoped<ICatOutgoingMessageSink, TSink>());

    private static async Task<bool> WasSavedAtTheSendAsync(Action<IServiceCollection> configure)
    {
        await using var provider = SagaTestHost.Create(configure);
        using var scope = provider.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ICatSagaRunner>().StartAsync<PaymentFlow, OrderState>(new OrderState());
        return provider.GetRequiredService<CheckingSender>().Sent.Single().InstanceWasSaved;
    }

    [Test]
    public async Task Start_WithASinkThatSends_SavesTheInstanceBeforeTheRequest()
    {
        Assert.That(await WasSavedAtTheSendAsync<SendingSink>(), Is.True);
    }

    [Test]
    public async Task Start_WithASinkThatStores_HandsTheRequestOverBeforeTheSave()
    {
        Assert.That(await WasSavedAtTheSendAsync<StoringSink>(), Is.False);
    }

    [Test]
    public async Task Start_WithAStoringSinkOfAFactory_HandsTheRequestOverBeforeTheSave()
    {
        Assert.That(await WasSavedAtTheSendAsync(services => services.AddScoped<ICatOutgoingMessageSink>(_ => new StoringSink())), Is.False);
    }

    [Test]
    public async Task Start_WithAStoringSinkInstance_HandsTheRequestOverBeforeTheSave()
    {
        Assert.That(await WasSavedAtTheSendAsync(services => services.AddSingleton<ICatOutgoingMessageSink>(new StoringSink())), Is.False);
    }

    [Test]
    public async Task Start_WithTheMessagingModuleAndNoTransport_SavesFirstWithoutBuildingTheSink()
    {
        Assert.That(await WasSavedAtTheSendAsync(services => services.AddCatMessagingModule()), Is.True);
    }
}

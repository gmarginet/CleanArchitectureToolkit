using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Cat.EventProcessor.AzureServiceBus;
using Cat.EventProcessor.AzureServiceBus.Extensions;
using Cat.EventProcessor.Extensions;
using Cat.Messaging.Abstractions;
using Cat.Messaging.AzureServiceBus.Extensions;
using Cat.Messaging.Extensions;
using Cat.ServiceRequests.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Cat.EventProcessor.Tests;

/// <summary>
/// An event whose subscriptions need sessions, for the emulator tests.
/// </summary>
[CatMessage(Name = "emu-ep-session-event", RequiresSession = true)]
public class EmulatorSessionEvent : CatEventMessage, ICatSessionMessage, ICatServiceRequest
{
    public string SessionId { get; set; } = string.Empty;
}

/// <summary>
/// Tests of the Azure Service Bus listener against the Service Bus emulator of the demo AppHost.
/// They are explicit, so the normal test run and the build workflow skip them. Start the AppHost, then run:
/// <c>dotnet test tests/Cat.EventProcessor.Tests --filter "TestCategory=Emulator"</c>
/// </summary>
[TestFixture]
[Explicit("Needs the Service Bus emulator of the demo AppHost")]
[Category("Emulator")]
public class EmulatorTests
{
    private const string Connection = "Endpoint=sb://localhost:5672;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;";
    private const string AdministrationConnection = "Endpoint=sb://localhost:5300;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;";
    private const string Topic = "emu-ep-session-event";
    private const string Subscription = "emu-ep";

    private ServiceProvider _provider = null!;
    private ServiceBusAdministrationClient _admin = null!;
    private FakeServiceRequestProcessor _processor = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _processor = new FakeServiceRequestProcessor();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddScoped<ICatServiceRequestProcessor>(_ => _processor);
        services.AddCatMessagingModule();
        services.AddCatMessagingAzureServiceBus(options =>
        {
            options.ConnectionString = Connection;
            options.AdministrationConnectionString = AdministrationConnection;
        });
        services.AddCatEventProcessor(new ConfigurationBuilder().Build(), processor => processor.Receive<EmulatorSessionEvent>());
        services.AddCatEventProcessorAzureServiceBus(options => options.SubscriptionName = Subscription);
        _provider = services.BuildServiceProvider();
        _admin = _provider.GetRequiredService<ServiceBusAdministrationClient>();

        try
        {
            using var probe = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            await _admin.TopicExistsAsync(Topic, probe.Token);
        }
        catch (Exception exception)
        {
            Assert.Ignore($"The Service Bus emulator is not reachable on localhost:5300. Start the AppHost first. {exception.Message}");
        }
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        if (_provider is not null)
        {
            await _provider.DisposeAsync();
        }
    }

    /// <summary>
    /// Starts with a fresh topic, made here and not with <c>EnsureTopologyAsync</c>, because this test assembly holds bad message types on purpose.
    /// </summary>
    [SetUp]
    public async Task SetUp()
    {
        if (await _admin.TopicExistsAsync(Topic))
        {
            await _admin.DeleteTopicAsync(Topic);
        }

        await _admin.CreateTopicAsync(new CreateTopicOptions(Topic) { RequiresDuplicateDetection = true });
    }

    [Test, CancelAfter(120_000)]
    public async Task SessionEvent_GetsASubscriptionWithSessions_AndTheListenerHandlesIt()
    {
        var created = await _provider.GetRequiredService<ICatEventProcessorTopology>().EnsureSubscriptionsAsync();
        var subscription = await _admin.GetSubscriptionAsync(Topic, Subscription);

        var listener = _provider.GetServices<IHostedService>().Single();
        await listener.StartAsync(CancellationToken.None);
        try
        {
            var message = new EmulatorSessionEvent { SessionId = "order-7" };
            using (var scope = _provider.CreateScope())
            {
                await scope.ServiceProvider.GetRequiredService<ICatMessageSender>().PublishAsync(message);
            }

            for (var attempt = 0; attempt < 60 && _processor.SeenRequest is null; attempt++)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(500));
            }

            Assert.That(created, Is.EqualTo(new[] { $"subscription:{Topic}/{Subscription}" }));
            Assert.That(subscription.Value.RequiresSession, Is.True);
            Assert.That(_processor.SeenRequest, Is.InstanceOf<EmulatorSessionEvent>(), "The session processor must take the message from the subscription.");
            Assert.That(((EmulatorSessionEvent)_processor.SeenRequest!).MessageId, Is.EqualTo(message.MessageId));
        }
        finally
        {
            await listener.StopAsync(CancellationToken.None);
        }
    }
}

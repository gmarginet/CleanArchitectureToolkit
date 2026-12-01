using Azure.Messaging.ServiceBus;
using Cat.EventProcessor.Abstractions;
using Cat.EventProcessor.AzureServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Cat.EventProcessor.Tests;

/// <summary>
/// The settlement of <see cref="ServiceBusListener.HandleAsync"/>, with fake settle calls in place of the SDK.
/// </summary>
[TestFixture]
public class ListenerTests
{
    private FakeReceiver _receiver = null!;
    private CapturingLogger<ServiceBusListener> _logger = null!;
    private Settlements _settled = null!;
    private ServiceBusListener _listener = null!;

    private static readonly CatReceiveRegistration Registration = new(typeof(OrderPlaced), new CatReceiveOptions());

    private static readonly ServiceBusReceivedMessage Message = ServiceBusModelFactory.ServiceBusReceivedMessage(
        body: BinaryData.FromString("{}"), messageId: "message-1", deliveryCount: 3);

    [SetUp]
    public void SetUp()
    {
        _receiver = new FakeReceiver();
        _logger = new CapturingLogger<ServiceBusListener>();
        _settled = new Settlements();
        _listener = new ServiceBusListener(
            new ServiceBusClient("Endpoint=sb://unused.servicebus.windows.net/;SharedAccessKeyName=a;SharedAccessKey=YQ=="),
            new ReceiveRegistry([Registration]), null!, _receiver, Options.Create(new CatEventProcessorServiceBusOptions()),
            new ListenerStatus(), _logger, new ServiceCollection().BuildServiceProvider().GetRequiredService<IServiceProviderIsService>());
    }

    [TearDown]
    public async Task TearDown() => await _listener.DisposeAsync();

    private Task HandleAsync() => _listener.HandleAsync(Registration, Message, _settled.Complete, _settled.Abandon, _settled.DeadLetter);

    [Test]
    public async Task Complete_CompletesTheMessageWithATokenThatIsNotCancelled()
    {
        _receiver.Result = new CatSettlementResult(CatSettlement.Complete);

        await HandleAsync();

        Assert.That(_settled.Calls, Is.EqualTo(new[] { "complete" }));
        Assert.That(_settled.Token.CanBeCanceled, Is.False);
    }

    [Test]
    public async Task DeadLetter_MovesTheMessageWithTheReasonAndLogsAnError()
    {
        _receiver.Result = new CatSettlementResult(CatSettlement.DeadLetter, "Unauthorized", "The token of the message is not valid.");

        await HandleAsync();

        Assert.That(_settled.Calls, Is.EqualTo(new[] { "deadletter:Unauthorized:The token of the message is not valid." }));
        var entry = _logger.Entries.Single();
        Assert.That(entry.Level, Is.EqualTo(LogLevel.Error));
        Assert.That(entry.Message, Does.Contain("OrderPlaced").And.Contain("message-1").And.Contain("Unauthorized"));
    }

    [Test]
    public async Task Abandon_PutsTheReasonOnTheMessage_SoItShowsInTheDeadLetterQueue()
    {
        _receiver.Result = new CatSettlementResult(CatSettlement.Abandon, "TimeoutException", "The database did not answer.");

        await HandleAsync();

        Assert.That(_settled.Calls, Is.EqualTo(new[] { "abandon" }));
        Assert.That(_settled.Properties![ServiceBusListener.AbandonReasonProperty], Is.EqualTo("TimeoutException"));
        Assert.That(_settled.Properties[ServiceBusListener.AbandonDescriptionProperty], Is.EqualTo("The database did not answer."));
        Assert.That(_logger.Entries.Single().Level, Is.EqualTo(LogLevel.Warning));
    }

    [Test]
    public async Task Abandon_ShortensALongDescription()
    {
        _receiver.Result = new CatSettlementResult(CatSettlement.Abandon, "TimeoutException", new string('x', 5000));

        await HandleAsync();

        Assert.That(((string)_settled.Properties![ServiceBusListener.AbandonDescriptionProperty]).Length,
            Is.EqualTo(ServiceBusListener.MaxPropertyLength));
    }

    [Test]
    public async Task Stop_LetsARunningHandlerFinishWhileTheHostHasTime()
    {
        _receiver.Result = new CatSettlementResult(CatSettlement.Complete);
        _receiver.Hold = new TaskCompletionSource();
        var handling = HandleAsync();
        await _receiver.Started.Task;

        await _listener.StopAsync(CancellationToken.None);
        var cancelledAtStop = _receiver.Token.IsCancellationRequested;
        _receiver.Hold.SetResult();
        await handling;

        Assert.That(cancelledAtStop, Is.False);
        Assert.That(_settled.Calls, Is.EqualTo(new[] { "complete" }));
    }

    [Test]
    public async Task Stop_AbandonsARunningHandlerWhenTheHostRunsOutOfTime()
    {
        _receiver.Hold = new TaskCompletionSource();
        var handling = HandleAsync();
        await _receiver.Started.Task;

        await _listener.StopAsync(new CancellationToken(canceled: true));
        await handling;

        Assert.That(_settled.Calls, Is.EqualTo(new[] { "abandon" }));
        Assert.That(_settled.Properties, Is.Null);
        Assert.That(_logger.Entries.Single().Message, Does.Contain("stopped"));
    }

    private sealed class FakeReceiver : ICatMessageReceiver
    {
        public CatSettlementResult Result { get; set; } = new(CatSettlement.Complete);

        public TaskCompletionSource? Hold { get; set; }

        public TaskCompletionSource Started { get; } = new();

        public CancellationToken Token { get; private set; }

        public async Task<CatSettlementResult> ReceiveAsync(Type messageType, CatIncomingMessage message, CancellationToken cancellationToken = default)
        {
            Token = cancellationToken;
            Started.TrySetResult();
            if (Hold != null)
            {
                await Hold.Task.WaitAsync(cancellationToken);
            }

            return Result;
        }
    }

    private sealed class Settlements
    {
        public List<string> Calls { get; } = new();

        public IDictionary<string, object>? Properties { get; private set; }

        public CancellationToken Token { get; private set; }

        public Task Complete(ServiceBusReceivedMessage message, CancellationToken token)
        {
            Calls.Add("complete");
            Token = token;
            return Task.CompletedTask;
        }

        public Task Abandon(ServiceBusReceivedMessage message, IDictionary<string, object>? properties, CancellationToken token)
        {
            Calls.Add("abandon");
            Properties = properties;
            Token = token;
            return Task.CompletedTask;
        }

        public Task DeadLetter(ServiceBusReceivedMessage message, string reason, string description, CancellationToken token)
        {
            Calls.Add($"deadletter:{reason}:{description}");
            Token = token;
            return Task.CompletedTask;
        }
    }
}

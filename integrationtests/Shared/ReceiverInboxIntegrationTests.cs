using System.Text.Json;
using Cat.Commands.Extensions;
using Cat.EventProcessor.Abstractions;
using Cat.EventProcessor.Extensions;
using Cat.Inbox.EFCore;
using Cat.Inbox.EFCore.Extensions;
using Cat.Messaging.Abstractions;
using Cat.Responses;
using Cat.Responses.Abstractions;
using Cat.ServiceRequests.Abstractions;
using Cat.ServiceRequests.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.EFCore.IntegrationTests;

/// <summary>
/// A row that the handler of <see cref="RecordVisit"/> adds.
/// </summary>
public class Visit
{
    public Guid Id { get; set; }

    public string Note { get; set; } = "";
}

/// <summary>
/// The context of the receiver tests. It holds the inbox and the rows of the handler, so one save writes both.
/// </summary>
public class ReceiverDbContext : DbContext
{
    public ReceiverDbContext(DbContextOptions<ReceiverDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        Cat.Inbox.EFCore.ModelBuilderExtensions.AddCatInbox(modelBuilder);
        Cat.Outbox.EFCore.ModelBuilderExtensions.AddCatOutbox(modelBuilder);
        Cat.Sagas.EFCore.ModelBuilderExtensions.AddCatSagas(modelBuilder);
        modelBuilder.Entity<Visit>(entity =>
        {
            entity.ToTable("Visits");
            entity.HasKey(visit => visit.Id);
            entity.Property(visit => visit.Id).ValueGeneratedNever();
            entity.Property(visit => visit.Note).HasMaxLength(50);
        });
    }
}

/// <summary>
/// The message of the receiver tests. The handler adds a <see cref="Visit"/> with <see cref="VisitId"/>, or with a new id when it is empty.
/// </summary>
public class RecordVisit : CatEventMessage, ICatServiceRequest
{
    public Guid? VisitId { get; set; }

    public string Note { get; set; } = "";
}

/// <summary>
/// Lets a test hold a handler just before its save.
/// </summary>
public class HandlerGate
{
    public Func<Task>? BeforeSave { get; set; }

    /// <summary>
    /// Runs after the work of a handler that saves in a scope of its own, such as a command.
    /// </summary>
    public Func<Task>? AfterWork { get; set; }

    /// <summary>
    /// Runs in a command handler just before its save.
    /// </summary>
    public Func<Task>? BeforeCommandSave { get; set; }

    /// <summary>
    /// Runs in a command handler right after its save.
    /// </summary>
    public Func<Task>? AfterCommandSave { get; set; }

    /// <summary>
    /// The number of tries of a command that a retry runs again.
    /// </summary>
    public int Tries;

    /// <summary>
    /// The number of greetings that <see cref="SendGreetingHandler"/> sent.
    /// </summary>
    public int Greetings;
}

public class RecordVisitHandler : ICatServiceRequestHandler<RecordVisit>
{
    private readonly ReceiverDbContext _dbContext;
    private readonly HandlerGate _gate;

    public RecordVisitHandler(ReceiverDbContext dbContext, HandlerGate gate)
    {
        _dbContext = dbContext;
        _gate = gate;
    }

    public async Task<ICatResponse> HandleAsync(RecordVisit serviceRequest, CancellationToken cancellationToken = default)
    {
        _dbContext.Set<Visit>().Add(new Visit { Id = serviceRequest.VisitId ?? Guid.NewGuid(), Note = serviceRequest.Note });
        var beforeSave = _gate.BeforeSave;
        if (beforeSave != null)
        {
            await beforeSave();
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return CatResponse.Ok();
    }
}

/// <summary>
/// The message of a handler that saves nothing, such as one that only sends a mail.
/// </summary>
public class SendGreeting : CatEventMessage, ICatServiceRequest
{
    public string To { get; set; } = "";
}

/// <summary>
/// Counts the greetings it "sends" and saves nothing.
/// </summary>
public class SendGreetingHandler : ICatServiceRequestHandler<SendGreeting>
{
    private readonly HandlerGate _gate;

    public SendGreetingHandler(HandlerGate gate)
    {
        _gate = gate;
    }

    public Task<ICatResponse> HandleAsync(SendGreeting serviceRequest, CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _gate.Greetings);
        return Task.FromResult<ICatResponse>(CatResponse.Ok());
    }
}

/// <summary>
/// The message of a handler that changes data, does not save and returns a failure.
/// </summary>
public class RejectVisit : CatEventMessage, ICatServiceRequest
{
    public string Note { get; set; } = "";
}

/// <summary>
/// Adds a visit, saves nothing and returns <c>NotFound</c>, so a save after a failure would write half a change.
/// </summary>
public class RejectVisitHandler : ICatServiceRequestHandler<RejectVisit>
{
    private readonly ReceiverDbContext _dbContext;

    public RejectVisitHandler(ReceiverDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ICatResponse> HandleAsync(RejectVisit serviceRequest, CancellationToken cancellationToken = default)
    {
        _dbContext.Set<Visit>().Add(new Visit { Id = Guid.NewGuid(), Note = serviceRequest.Note });
        return Task.FromResult<ICatResponse>(CatResponse.NotFound());
    }
}

/// <summary>
/// The real receiver, the real service request processor and the real inbox on a real database.
/// The inbox row and the change of the handler must go out in one save, so they commit together or not at all.
/// Both database projects compile this file. A project adds the other part of this class: the base class with its database, and the provider.
/// </summary>
[TestFixture]
public partial class ReceiverInboxIntegrationTests
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private ServiceProvider _provider = null!;
    private HandlerGate _gate = null!;

    [OneTimeSetUp]
    public async Task CreateSchema()
    {
        await using var provider = BuildProvider(new HandlerGate());
        using var scope = provider.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ReceiverDbContext>().Database.EnsureCreatedAsync();
    }

    [SetUp]
    public async Task SetUp()
    {
        _gate = new HandlerGate();
        _provider = BuildProvider(_gate);

        using var scope = _provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ReceiverDbContext>();
        await context.Set<CatInboxMessage>().ExecuteDeleteAsync();
        await context.Set<Visit>().ExecuteDeleteAsync();
        await context.Set<Cat.Outbox.EFCore.CatOutboxMessage>().ExecuteDeleteAsync();
        await context.Set<Cat.Sagas.EFCore.CatSagaWaitRow>().ExecuteDeleteAsync();
        await context.Set<Cat.Sagas.Abstractions.CatSagaInstance>().ExecuteDeleteAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        await _provider.DisposeAsync();
    }

    private ServiceProvider BuildProvider(HandlerGate gate)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(gate);
        services.AddDbContext<ReceiverDbContext>(options => UseDatabase(options, ConnectionString));
        services.AddCatInboxEfCore<ReceiverDbContext>();
        services.AddCatServiceRequestsModule(typeof(RecordVisitHandler));
        services.AddCatCommandsModule(typeof(RecordVisitHandler));
        AddMoreServices(services);
        services.AddCatEventProcessor(new ConfigurationBuilder().Build(), processor => processor
            .Receive<RecordVisit>(options => options.UseInbox = true)
            .Receive<SendGreeting>(options => options.UseInbox = true)
            .Receive<RejectVisit>(options => options.UseInbox = true)
            .Receive<RecordVisitByCommand>(options => options.UseInbox = true)
            .Receive<RunVisitWorkflow>(options => options.UseInbox = true)
            .Receive<VisitApproved>(options => options.UseInbox = true));
        return services.BuildServiceProvider();
    }

    private Task<CatSettlementResult> ReceiveAsync<TRequest>(string messageId, TRequest request, int deliveryCount = 1)
    {
        var message = new CatIncomingMessage
        {
            Body = JsonSerializer.SerializeToUtf8Bytes(request, Json),
            ContentType = "application/json",
            MessageId = messageId,
            DeliveryCount = deliveryCount
        };

        return _provider.GetRequiredService<ICatMessageReceiver>().ReceiveAsync(typeof(TRequest), message);
    }

    [Test]
    public async Task Receive_OfAHandlerThatSavesNothing_SavesTheInboxRow_SoARepeatDoesNotRunItAgain()
    {
        var first = await ReceiveAsync("greeting-1", new SendGreeting { To = "alice" });
        var second = await ReceiveAsync("greeting-1", new SendGreeting { To = "alice" });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(first.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(second.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(_gate.Greetings, Is.EqualTo(1));
            Assert.That(await CountAsync<CatInboxMessage>(), Is.EqualTo(1));
        }
    }

    [Test]
    public async Task Receive_OfAHandlerThatFailsWithUnsavedChanges_SavesNothingAndReleasesTheClaim()
    {
        var result = await ReceiveAsync("reject-1", new RejectVisit { Note = "half" });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Settlement, Is.EqualTo(CatSettlement.DeadLetter));
            Assert.That(await CountAsync<Visit>(), Is.Zero);
            Assert.That(await HandledAsync(), Is.Zero);
            Assert.That(await CountAsync<CatInboxMessage>(), Is.EqualTo(1), "The released claim stays until the cleanup.");
        }
    }

    private async Task<int> CountAsync<TEntity>() where TEntity : class
    {
        using var scope = _provider.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ReceiverDbContext>().Set<TEntity>().CountAsync();
    }

    private async Task<int> HandledAsync()
    {
        using var scope = _provider.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ReceiverDbContext>().Set<CatInboxMessage>().CountAsync(row => row.ClaimExpiresAt == null);
    }

    [Test]
    public async Task Receive_SavesTheMarkOfTheInboxAndTheChangeOfTheHandlerTogether()
    {
        var result = await ReceiveAsync("message-1", new RecordVisit { Note = "first" });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(await CountAsync<Visit>(), Is.EqualTo(1));
            Assert.That(await HandledAsync(), Is.EqualTo(1));
        }
    }

    [Test]
    public async Task Receive_OfTheSameMessageTwice_RunsTheHandlerOnce()
    {
        await ReceiveAsync("message-1", new RecordVisit { Note = "first" });
        var second = await ReceiveAsync("message-1", new RecordVisit { Note = "first" });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(second.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(await CountAsync<Visit>(), Is.EqualTo(1));
            Assert.That(await CountAsync<CatInboxMessage>(), Is.EqualTo(1));
        }
    }

    [Test]
    public async Task Receive_WhenTheSaveOfTheHandlerFails_ReleasesTheClaim_SoTheRetryRunsTheHandlerAgain()
    {
        var taken = Guid.NewGuid();
        await ReceiveAsync("message-0", new RecordVisit { VisitId = taken, Note = "already there" });

        // The database refuses the second row with the same key, so the save of the work and the mark fails.
        var failed = await ReceiveAsync("message-1", new RecordVisit { VisitId = taken, Note = "clash" });
        var handledAfterTheFailure = await HandledAsync();
        var retried = await ReceiveAsync("message-1", new RecordVisit { Note = "retry" }, deliveryCount: 2);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(failed.Settlement, Is.EqualTo(CatSettlement.Abandon));
            Assert.That(handledAfterTheFailure, Is.EqualTo(1), "Only message-0.");
            Assert.That(retried.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(await CountAsync<Visit>(), Is.EqualTo(2));
            Assert.That(await HandledAsync(), Is.EqualTo(2));
        }
    }

    /// <summary>
    /// Runs the first delivery up to the save of its handler, then the given work, then lets the first delivery save.
    /// </summary>
    private async Task<CatSettlementResult> WhileTheFirstDeliveryRunsAsync(Func<Task> work)
    {
        var reached = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var go = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _gate.BeforeSave = async () =>
        {
            reached.TrySetResult();
            await go.Task;
        };

        var first = Task.Run(() => ReceiveAsync("message-1", new RecordVisit { Note = "first" }));
        await reached.Task.WaitAsync(TimeSpan.FromSeconds(10));
        _gate.BeforeSave = null;

        await work();
        go.SetResult();
        return await first.WaitAsync(TimeSpan.FromSeconds(10));
    }

    [Test]
    public async Task Receive_OfADuplicateWhileTheFirstDeliveryRuns_CompletesItWithoutTheHandler()
    {
        CatSettlementResult? duplicate = null;

        var first = await WhileTheFirstDeliveryRunsAsync(async () =>
            duplicate = await ReceiveAsync("message-1", new RecordVisit { Note = "duplicate" }, deliveryCount: 1));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(duplicate!.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(first.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(await CountAsync<Visit>(), Is.EqualTo(1));
            Assert.That(await HandledAsync(), Is.EqualTo(1));
        }
    }

    [Test]
    public async Task Receive_OfARedeliveryWhileTheFirstDeliveryRuns_TakesTheClaimOver_SoTheSaveOfTheFirstFails()
    {
        CatSettlementResult? redelivery = null;

        // The lock of the first delivery ran out, so the bus delivers the message again while the first still runs.
        var first = await WhileTheFirstDeliveryRunsAsync(async () =>
            redelivery = await ReceiveAsync("message-1", new RecordVisit { Note = "redelivery" }, deliveryCount: 2));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(redelivery!.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(first.Settlement, Is.EqualTo(CatSettlement.Abandon), "The mark of the first carries a token that no longer holds the row.");
            Assert.That(await CountAsync<Visit>(), Is.EqualTo(1));
            Assert.That(await HandledAsync(), Is.EqualTo(1));
        }
    }
}

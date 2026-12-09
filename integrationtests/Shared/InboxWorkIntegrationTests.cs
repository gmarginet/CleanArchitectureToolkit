using Cat.Commands.Abstractions;
using Cat.EventProcessor.Abstractions;
using Cat.FluentWorkflows.Abstractions;
using Cat.FluentWorkflows.Commands;
using Cat.FluentWorkflows.Commands.Extensions;
using Cat.FluentWorkflows.Extensions;
using Cat.Messaging.Extensions;
using Cat.Outbox.EFCore.Extensions;
using Cat.Outbox.Extensions;
using Cat.Resilience.Commands.Extensions;
using Cat.Resilience.Extensions;
using Cat.Sagas;
using Cat.Sagas.Abstractions;
using Cat.Sagas.EFCore.Extensions;
using Cat.Sagas.Extensions;
using Cat.Inbox.AspNetCore.Extensions;
using Cat.Inbox.EFCore;
using Cat.Inbox.EFCore.Extensions;
using Cat.Messaging.Abstractions;
using Cat.Minimal.Api;
using Cat.Minimal.Api.Extensions;
using Cat.Responses;
using Cat.Responses.Abstractions;
using Cat.ServiceRequests.Abstractions;
using Cat.ServiceRequests.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Cat.EFCore.IntegrationTests;

/// <summary>
/// The message of a service request handler that runs its work as a command, in a scope and a context of its own.
/// </summary>
public class RecordVisitByCommand : CatEventMessage, ICatServiceRequest
{
    public string Note { get; set; } = "";

    /// <summary>
    /// Which command runs: empty for <see cref="AddVisit"/>, <c>retry</c>, <c>transaction</c>, or <c>publish</c> for <see cref="AddVisit"/>
    /// followed by an event that the handler publishes directly.
    /// </summary>
    public string Kind { get; set; } = "";
}

/// <summary>
/// The event that a service request handler publishes directly, so the outbox adds a row to the context of the receiver.
/// </summary>
public class VisitRecorded : CatEventMessage
{
    public string Note { get; set; } = "";
}

/// <summary>
/// The command that adds a visit and saves it, in the fresh context of the command.
/// </summary>
public class AddVisit : ICatCommand
{
    public string Note { get; set; } = "";
}

public class AddVisitHandler : ICatCommandHandler<AddVisit>
{
    private readonly ReceiverDbContext _dbContext;
    private readonly HandlerGate _gate;

    public AddVisitHandler(ReceiverDbContext dbContext, HandlerGate gate)
    {
        _dbContext = dbContext;
        _gate = gate;
    }

    public async Task<ICatResponse> HandleAsync(AddVisit command, CancellationToken cancellationToken = default)
    {
        _dbContext.Set<Visit>().Add(new Visit { Id = Guid.NewGuid(), Note = command.Note });
        if (_gate.BeforeCommandSave is { } beforeSave)
        {
            await beforeSave();
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        if (_gate.AfterCommandSave is { } afterSave)
        {
            await afterSave();
        }

        return CatResponse.Ok();
    }
}

/// <summary>
/// A command that adds a visit and publishes an event. The outbox row and the visit share one save.
/// </summary>
public class AddVisitAndPublish : ICatCommand
{
    public string Note { get; set; } = "";
}

public class AddVisitAndPublishHandler : ICatCommandHandler<AddVisitAndPublish>
{
    private readonly ReceiverDbContext _dbContext;
    private readonly ICatMessageSender _sender;

    public AddVisitAndPublishHandler(ReceiverDbContext dbContext, ICatMessageSender sender)
    {
        _dbContext = dbContext;
        _sender = sender;
    }

    public async Task<ICatResponse> HandleAsync(AddVisitAndPublish command, CancellationToken cancellationToken = default)
    {
        _dbContext.Set<Visit>().Add(new Visit { Id = Guid.NewGuid(), Note = command.Note });
        await _sender.PublishAsync(new VisitRecorded { Note = command.Note }, cancellationToken: cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return CatResponse.Ok();
    }
}

/// <summary>
/// A command whose first try fails in its save, because the note is too long for the column. A retry of <c>Cat.Resilience</c> runs it again.
/// </summary>
public class AddVisitWithRetry : ICatCommand
{
    public string Note { get; set; } = "";
}

public class AddVisitWithRetryHandler : ICatCommandHandler<AddVisitWithRetry>
{
    private readonly ReceiverDbContext _dbContext;
    private readonly HandlerGate _gate;

    public AddVisitWithRetryHandler(ReceiverDbContext dbContext, HandlerGate gate)
    {
        _dbContext = dbContext;
        _gate = gate;
    }

    public async Task<ICatResponse> HandleAsync(AddVisitWithRetry command, CancellationToken cancellationToken = default)
    {
        var firstTry = Interlocked.Increment(ref _gate.Tries) == 1;
        _dbContext.Set<Visit>().Add(new Visit { Id = Guid.NewGuid(), Note = firstTry ? new string('x', 60) : command.Note });
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return CatResponse.InternalServerError();
        }

        return CatResponse.Ok();
    }
}

/// <summary>
/// A command that saves inside a transaction of its own. The first try rolls the transaction back after its save, and a retry runs it again.
/// </summary>
public class AddVisitInTransaction : ICatCommand
{
    public string Note { get; set; } = "";
}

public class AddVisitInTransactionHandler : ICatCommandHandler<AddVisitInTransaction>
{
    private readonly ReceiverDbContext _dbContext;
    private readonly HandlerGate _gate;

    public AddVisitInTransactionHandler(ReceiverDbContext dbContext, HandlerGate gate)
    {
        _dbContext = dbContext;
        _gate = gate;
    }

    public async Task<ICatResponse> HandleAsync(AddVisitInTransaction command, CancellationToken cancellationToken = default)
    {
        var firstTry = Interlocked.Increment(ref _gate.Tries) == 1;
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        _dbContext.Set<Visit>().Add(new Visit { Id = Guid.NewGuid(), Note = command.Note });
        await _dbContext.SaveChangesAsync(cancellationToken);
        if (firstTry)
        {
            // The dispose rolls the work and the mark back.
            return CatResponse.InternalServerError();
        }

        await transaction.CommitAsync(cancellationToken);
        return CatResponse.Ok();
    }
}

public class RecordVisitByCommandHandler : ICatServiceRequestHandler<RecordVisitByCommand>
{
    private readonly ICatCommandProcessor _commands;
    private readonly HandlerGate _gate;

    public RecordVisitByCommandHandler(ICatCommandProcessor commands, HandlerGate gate)
    {
        _commands = commands;
        _gate = gate;
    }

    public async Task<ICatResponse> HandleAsync(RecordVisitByCommand serviceRequest, CancellationToken cancellationToken = default)
    {
        ICatCommand command = serviceRequest.Kind switch
        {
            "retry" => new AddVisitWithRetry { Note = serviceRequest.Note },
            "transaction" => new AddVisitInTransaction { Note = serviceRequest.Note },
            "publish" => new AddVisitAndPublish { Note = serviceRequest.Note },
            _ => new AddVisit { Note = serviceRequest.Note }
        };
        var response = await _commands.ProcessAsync(command, cancellationToken);

        var afterWork = _gate.AfterWork;
        if (response.IsSucceeded && afterWork != null)
        {
            await afterWork();
        }

        return response;
    }
}

/// <summary>
/// The state of the workflow and the saga of the tests.
/// </summary>
public class VisitState : ICatWorkflowState<VisitState>
{
    public string Note { get; set; } = "";
}

/// <summary>
/// A plain workflow with two command steps, so its steps save twice.
/// </summary>
public class TwoVisitsFlow : ICatWorkflow<VisitState>
{
    public void Build(ICatWorkflowBuilder<VisitState> builder)
    {
        builder.ProcessCommand<VisitState, AddVisit>().Input(state => state.Note, step => step.Command.Note);
        builder.ProcessCommand<VisitState, AddVisit>().Input(state => state.Note, step => step.Command.Note);
    }
}

/// <summary>
/// The message that runs <see cref="TwoVisitsFlow"/>.
/// </summary>
public class RunVisitWorkflow : CatEventMessage, ICatServiceRequest
{
    public string Note { get; set; } = "";
}

public class RunVisitWorkflowHandler : ICatServiceRequestHandler<RunVisitWorkflow>
{
    private readonly ICatWorkflowProcessor _workflows;

    public RunVisitWorkflowHandler(ICatWorkflowProcessor workflows)
    {
        _workflows = workflows;
    }

    public async Task<ICatResponse> HandleAsync(RunVisitWorkflow serviceRequest, CancellationToken cancellationToken = default)
    {
        var response = await _workflows.RunAsync<TwoVisitsFlow, VisitState>(new VisitState { Note = serviceRequest.Note }, cancellationToken);
        return response.ErrorList.Count == 0 ? CatResponse.Ok() : CatResponse.InternalServerError();
    }
}

/// <summary>
/// The request of the saga.
/// </summary>
public class AskForVisit : CatCommandMessage
{
}

/// <summary>
/// The answer that resumes the saga.
/// </summary>
public class VisitApproved : CatEventMessage, ICatServiceRequest
{
}

/// <summary>
/// A saga that waits for an approval and then runs a command step.
/// </summary>
public class VisitSaga : ICatWorkflow<VisitState>
{
    public void Build(ICatWorkflowBuilder<VisitState> builder)
    {
        builder.SendAndWait<VisitState, AskForVisit, VisitApproved>("approval");
        builder.ProcessCommand<VisitState, AddVisit>().Input(state => state.Note, step => step.Command.Note);
    }
}

/// <summary>
/// The service request of a <c>MapCat</c> endpoint. The processor runs it in a scope and a context of its own.
/// </summary>
public class RecordVisitByEndpoint : ICatServiceRequest
{
    [FromHeader(Name = "note")]
    public string Note { get; set; } = "";
}

public class RecordVisitByEndpointHandler : ICatServiceRequestHandler<RecordVisitByEndpoint>
{
    private readonly ReceiverDbContext _dbContext;
    private readonly HandlerGate _gate;

    public RecordVisitByEndpointHandler(ReceiverDbContext dbContext, HandlerGate gate)
    {
        _dbContext = dbContext;
        _gate = gate;
    }

    public async Task<ICatResponse> HandleAsync(RecordVisitByEndpoint serviceRequest, CancellationToken cancellationToken = default)
    {
        _dbContext.Set<Visit>().Add(new Visit { Id = Guid.NewGuid(), Note = serviceRequest.Note });
        await _dbContext.SaveChangesAsync(cancellationToken);
        var afterWork = _gate.AfterWork;
        if (afterWork != null)
        {
            await afterWork();
        }

        return CatResponse.Created();
    }
}

/// <summary>
/// Work that runs in a scope of its own, such as a command or the service request of a <c>MapCat</c> endpoint.
/// The mark of the inbox must go out in the same save as the work, so a crash after that save can't run the work again.
/// </summary>
public partial class ReceiverInboxIntegrationTests
{
    private static void AddMoreServices(IServiceCollection services)
    {
        services.AddCatResilienceModule(options => options.AddProfile("InboxTest", profile =>
        {
            profile.Retry.Delay = TimeSpan.FromMilliseconds(10);
            profile.Retry.UseJitter = false;
        }));
        services.AddCatCommandRetry(options => options
            .Retry<AddVisitWithRetry>("InboxTest")
            .Retry<AddVisitInTransaction>("InboxTest"));

        services.AddCatMessagingModule();
        services.AddCatOutboxEfCore<ReceiverDbContext>();
        services.AddCatOutbox();

        services.AddCatFluentWorkflowsModule();
        services.AddCatBuildInCommandWorkflowStep();
        services.AddCatFluentWorkflowsFlows(typeof(TwoVisitsFlow));
        services.AddCatSagasModule("Receiver.SagaTimeout");
        services.AddCatSagasEFCore<ReceiverDbContext>();
        services.AddCatSaga<VisitSaga, VisitState>();
        services.AddCatSagaAnswer<VisitApproved>();
    }

    private async Task<int> HandledRightNowAsync(List<bool> seen, string messageId)
    {
        var handled = await IsHandledAsync(messageId);
        seen.Add(handled);
        return seen.Count;
    }

    [Test]
    public async Task Receive_OfACommandWhoseFirstTryFailsInItsSave_TheRetryCarriesTheMark()
    {
        bool? handledRightAfterTheCommand = null;
        _gate.AfterWork = async () => handledRightAfterTheCommand = await IsHandledAsync("retry-1");

        var result = await ReceiveAsync("retry-1", new RecordVisitByCommand { Note = "retried", Kind = "retry" });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(_gate.Tries, Is.EqualTo(2));
            Assert.That(handledRightAfterTheCommand, Is.True, "The failed try rolled its mark back, and the second try carried it.");
            Assert.That(await CountAsync<Visit>(), Is.EqualTo(1));
            Assert.That(await HandledAsync(), Is.EqualTo(1));
        }
    }

    [Test]
    public async Task Receive_OfACommandWhoseTransactionRollsBack_TheRetryCarriesTheMark()
    {
        bool? handledRightAfterTheCommand = null;
        _gate.AfterWork = async () => handledRightAfterTheCommand = await IsHandledAsync("transaction-1");

        var result = await ReceiveAsync("transaction-1", new RecordVisitByCommand { Note = "in a transaction", Kind = "transaction" });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(_gate.Tries, Is.EqualTo(2));
            Assert.That(handledRightAfterTheCommand, Is.True, "The rollback put the mark back to pending, and the committed try carried it.");
            Assert.That(await CountAsync<Visit>(), Is.EqualTo(1));
            Assert.That(await HandledAsync(), Is.EqualTo(1));
        }
    }

    [Test]
    public async Task Receive_WhenAnotherCopyTookTheClaimOver_TheSaveOfTheCommandFailsOnTheToken()
    {
        _gate.BeforeCommandSave = async () =>
        {
            using var scope = _provider.CreateScope();
            await scope.ServiceProvider.GetRequiredService<ReceiverDbContext>().Set<CatInboxMessage>()
                .Where(row => row.MessageId == "lost-1")
                .ExecuteUpdateAsync(setters => setters.SetProperty(row => row.ClaimedBy, "another copy"));
        };

        var result = await ReceiveAsync("lost-1", new RecordVisitByCommand { Note = "lost" });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Abandon));
            Assert.That(await CountAsync<Visit>(), Is.Zero, "The work of the command rolled back with the mark.");
            Assert.That(await HandledAsync(), Is.Zero);
        }
    }

    [Test]
    public async Task Receive_OfACommandThatPublishes_SavesTheOutboxRowWithTheVisitAndTheMark()
    {
        var result = await ReceiveAsync("publish-1", new RecordVisitByCommand { Note = "published", Kind = "publish" });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(await CountAsync<Visit>(), Is.EqualTo(1));
            Assert.That(await HandledAsync(), Is.EqualTo(1));
            Assert.That(await CountAsync<Cat.Outbox.EFCore.CatOutboxMessage>(), Is.EqualTo(1), "The command saves the outbox row with its work.");
        }
    }

    [Test]
    public async Task Receive_OfAWorkflowWithTwoCommandSteps_TheMarkComesFromTheSaveAfterTheRun()
    {
        var seen = new List<bool>();
        _gate.AfterCommandSave = () => HandledRightNowAsync(seen, "workflow-1");

        var result = await ReceiveAsync("workflow-1", new RunVisitWorkflow { Note = "workflow" });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(seen, Is.EqualTo(new[] { false, false }), "The hold of the workflow keeps the mark out of the saves of the steps.");
            Assert.That(await CountAsync<Visit>(), Is.EqualTo(2));
            Assert.That(await HandledAsync(), Is.EqualTo(1));
        }
    }

    [Test]
    public async Task Receive_OfAnAnswerToASagaWithACommandStep_TheSaveOfTheInstanceCarriesTheMark()
    {
        Guid waitId;
        using (var scope = _provider.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<ICatSagaRunner>().StartAsync<VisitSaga, VisitState>(new VisitState { Note = "saga" });
            waitId = await scope.ServiceProvider.GetRequiredService<ReceiverDbContext>().Set<Cat.Outbox.EFCore.CatOutboxMessage>()
                .Select(row => row.CorrelationId).SingleAsync();
        }

        var seen = new List<bool>();
        _gate.AfterCommandSave = () => HandledRightNowAsync(seen, "answer-1");

        var result = await ReceiveAsync("answer-1", new VisitApproved { CorrelationId = waitId });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(seen, Is.EqualTo(new[] { false }), "The command step runs in the hold of the workflow.");
            Assert.That(await CountAsync<Visit>(), Is.EqualTo(1));
            Assert.That(await HandledAsync(), Is.EqualTo(1));
            Assert.That(await CountAsync<CatSagaInstance>(), Is.EqualTo(1));
        }
    }

    [Test]
    public async Task Start_OfASagaWithTheOutbox_SavesTheInstanceAndTheRequestInOneSave()
    {
        var id = Guid.NewGuid();
        using (var scope = _provider.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<ICatSagaRunner>().StartAsync<VisitSaga, VisitState>(new VisitState { Note = "first" }, id);
        }

        // The second instance has the key of the first one, so its save fails. Its request must not stay behind.
        using (var scope = _provider.CreateScope())
        {
            var runner = scope.ServiceProvider.GetRequiredService<ICatSagaRunner>();
            await Assert.ThrowsAsync<CatSagaConcurrencyException>(() => runner.StartAsync<VisitSaga, VisitState>(new VisitState { Note = "second" }, id));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await CountAsync<CatSagaInstance>(), Is.EqualTo(1));
            Assert.That(await CountAsync<Cat.Outbox.EFCore.CatOutboxMessage>(), Is.EqualTo(1));
        }
    }

    /// <summary>
    /// Reads from a scope of its own whether the inbox row of the message is marked as handled.
    /// </summary>
    private async Task<bool> IsHandledAsync(string messageId)
    {
        using var scope = _provider.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ReceiverDbContext>().Set<CatInboxMessage>()
            .AnyAsync(row => row.MessageId == messageId && row.ClaimExpiresAt == null);
    }

    [Test]
    public async Task Receive_OfAHandlerThatRunsACommand_SavesTheMarkWithTheWorkOfTheCommand()
    {
        bool? handledRightAfterTheCommand = null;
        _gate.AfterWork = async () => handledRightAfterTheCommand = await IsHandledAsync("command-1");

        var result = await ReceiveAsync("command-1", new RecordVisitByCommand { Note = "by command" });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(handledRightAfterTheCommand, Is.True, "The save of the command carries the mark.");
            Assert.That(await CountAsync<Visit>(), Is.EqualTo(1));
            Assert.That(await HandledAsync(), Is.EqualTo(1));
        }
    }

    [Test]
    public async Task Receive_ACrashAfterTheSaveOfTheCommand_TheRedeliveryIsSkipped()
    {
        var reached = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var crashed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _gate.AfterWork = async () =>
        {
            reached.TrySetResult();

            // The process dies here: the receiver never settles the message, so the bus delivers it again.
            await crashed.Task;
            throw new InvalidOperationException("The process crashed.");
        };

        var first = Task.Run(() => ReceiveAsync("command-1", new RecordVisitByCommand { Note = "first" }));
        await reached.Task.WaitAsync(TimeSpan.FromSeconds(10));
        _gate.AfterWork = null;

        var redelivery = await ReceiveAsync("command-1", new RecordVisitByCommand { Note = "redelivery" }, deliveryCount: 2);
        crashed.SetResult();
        await first.WaitAsync(TimeSpan.FromSeconds(10));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(redelivery.Settlement, Is.EqualTo(CatSettlement.Complete));
            Assert.That(await CountAsync<Visit>(), Is.EqualTo(1), "The redelivery finds the message handled and skips the command.");
        }
    }

    private async Task<(WebApplication App, HttpClient Client)> StartCatEndpointAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        builder.Services.AddSingleton(_gate);
        builder.Services.AddDbContext<ReceiverDbContext>(options => UseDatabase(options, ConnectionString));
        builder.Services.AddCatInboxEfCore<ReceiverDbContext>();
        builder.Services.AddCatServiceRequestsModule(typeof(RecordVisitHandler));
        builder.Services.AddCatMinimalApiModule();
        var app = builder.Build();
        app.UseCatMinimalApiModule();

        app.MapCatPost<RecordVisitByEndpoint>("/cat-hook").WithCatInbox("webhook-id");

        await app.StartAsync();
        return (app, new HttpClient { BaseAddress = new Uri(app.Urls.Single()) });
    }

    [Test]
    public async Task CatEndpoint_SavesTheMarkWithTheWorkOfItsServiceRequest()
    {
        var (app, client) = await StartCatEndpointAsync();
        await using var appScope = app;
        using var clientScope = client;

        bool? handledRightAfterTheWork = null;
        _gate.AfterWork = async () => handledRightAfterTheWork = await IsHandledAsync("POST /cat-hook|evt-1");

        using var request = new HttpRequestMessage(HttpMethod.Post, "/cat-hook");
        request.Headers.Add("webhook-id", "evt-1");
        request.Headers.Add("note", "from the cat endpoint");
        using var response = await client.SendAsync(request);

        using (Assert.EnterMultipleScope())
        {
            Assert.That((int)response.StatusCode, Is.EqualTo(201));
            Assert.That(handledRightAfterTheWork, Is.True, "The save of the service request carries the mark.");
            Assert.That(await CountAsync<Visit>(), Is.EqualTo(1));
            Assert.That(await HandledAsync(), Is.EqualTo(1));
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cat.FluentWorkflows.Abstractions;
using Cat.Messaging.Abstractions;
using Cat.Responses.Abstractions;
using Cat.Sagas.Abstractions;

namespace Cat.Sagas;

/// <summary>
/// One error of a failed saga, as the column <c>Errors</c> holds it.
/// </summary>
internal sealed class CatSagaStoredError
{
    public string Code { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// The part that runner and dispatcher share. It turns the outcome of a workflow run into a saved instance,
/// and sends the request messages after the instance is saved, so an answer can never arrive before its instance exists.
/// With an <see cref="ICatStoringMessageSink"/>, such as the one of the outbox, it hands the messages over first, so one save commits both.
/// </summary>
internal sealed class CatSagaEngine
{
    private readonly ICatSagaStore _store;
    private readonly ICatSagaSerializer _serializer;
    private readonly CatSagaContext _context;
    private readonly ICatMessageSender _sender;
    private readonly CatSagaSinkCheck _sinkCheck;
    private readonly IServiceProvider _serviceProvider;

    public CatSagaEngine(ICatSagaStore store, ICatSagaSerializer serializer, CatSagaContext context, ICatMessageSender sender,
        CatSagaSinkCheck sinkCheck, IServiceProvider serviceProvider)
    {
        _store = store;
        _serializer = serializer;
        _context = context;
        _sender = sender;
        _sinkCheck = sinkCheck;
        _serviceProvider = serviceProvider;
    }

    public List<CatSagaWait> ReadWaits(CatSagaInstance instance)
    {
        return string.IsNullOrEmpty(instance.Waits)
            ? new List<CatSagaWait>()
            : (List<CatSagaWait>)_serializer.Deserialize(instance.Waits!, typeof(List<CatSagaWait>));
    }

    /// <summary>Saves the result of a run and sends the messages it collected.</summary>
    /// <param name="definition">The definition of the saga.</param>
    /// <param name="instance">The stored instance, or null for a new saga.</param>
    /// <param name="id">The instance id.</param>
    /// <param name="state">The workflow state after the run.</param>
    /// <param name="response">The workflow response of the run.</param>
    /// <param name="resolvedStep">The wait step that this run answered or timed out, or null for a new saga.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result with the status of the instance.</returns>
    public async Task<CatSagaResult> FinishAsync(ICatSagaDefinition definition, CatSagaInstance? instance, Guid id, object state,
        ICatWorkflowResponse response, string? resolvedStep, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        if (response.WorkflowResult == CatStepExecutionResult.Suspend)
        {
            var checkpoint = response.Checkpoint
                             ?? throw new InvalidOperationException("The workflow suspended without a checkpoint.");
            var isNew = instance == null;
            var before = instance == null ? new List<CatSagaWait>() : ReadWaits(instance);
            instance ??= new CatSagaInstance { Id = id, WorkflowType = definition.Name, CreatedAt = now };

            // The waits that stay open, plus the ones this run opened. A step that suspended again replaces its old wait.
            var open = before.Where(w => w.StepName != resolvedStep).Concat(_context.Waits).ToList();

            instance.Status = CatSagaStatus.Waiting;
            instance.State = _serializer.Serialize(state, definition.StateType);
            instance.Checkpoint = _serializer.Serialize(checkpoint, typeof(CatWorkflowCheckpoint));
            instance.WorkflowVersion = checkpoint.Version;
            instance.Waits = _serializer.Serialize(open, typeof(List<CatSagaWait>));
            instance.NewWaitIds = _context.Waits.Select(w => w.WaitId).ToList();
            instance.Errors = null;
            instance.UpdatedAt = now;

            // With the outbox the sender only adds a row to the context, and the save commits it together with the instance.
            // Any other sink, or none at all, as in a test with a fake sender: the engine saves first.
            var sendBeforeSave = _sinkCheck.StoresUntilSave(_serviceProvider);
            if (sendBeforeSave)
            {
                await SendPendingAsync(cancellationToken);
            }

            if (isNew)
            {
                await _store.AddAsync(instance, cancellationToken);
            }
            else
            {
                await _store.UpdateAsync(instance, cancellationToken);
            }

            if (!sendBeforeSave)
            {
                await SendPendingAsync(cancellationToken);
            }

            return new CatSagaResult(id, CatSagaStatus.Waiting, response.ErrorList);
        }

        var status = response.ErrorList.Count > 0 ? CatSagaStatus.Failed : CatSagaStatus.Completed;

        if (instance != null)
        {
            instance.Status = status;
            instance.State = _serializer.Serialize(state, definition.StateType);
            instance.Checkpoint = null;
            instance.Waits = null;
            instance.NewWaitIds = new List<Guid>();
            instance.Errors = status == CatSagaStatus.Failed ? SerializeErrors(response.ErrorList) : null;
            instance.UpdatedAt = now;
            await _store.UpdateAsync(instance, cancellationToken);
        }

        CatSagasTelemetry.RecordInstance(definition.Name,
            status == CatSagaStatus.Failed ? CatSagasTelemetry.StatusFailed : CatSagasTelemetry.StatusCompleted);
        return new CatSagaResult(id, status, response.ErrorList);
    }

    /// <summary>
    /// Writes the errors as a list of code and message, with the arguments filled into the message.
    /// </summary>
    internal string SerializeErrors(IEnumerable<ICatError> errors)
    {
        var stored = errors.Select(error => new CatSagaStoredError { Code = error.Code, Message = Format(error) }).ToList();
        return _serializer.Serialize(stored, typeof(List<CatSagaStoredError>));
    }

    internal static string Format(ICatError error)
    {
        if (error.Arguments == null || error.Arguments.Count == 0)
        {
            return error.Message;
        }

        try
        {
            return string.Format(CultureInfo.InvariantCulture, error.Message, error.Arguments.ToArray());
        }
        catch (FormatException)
        {
            return error.Message;
        }
    }

    private async Task SendPendingAsync(CancellationToken cancellationToken)
    {
        foreach (var pending in _context.Pending)
        {
            switch (pending.Message)
            {
                case ICatCommandMessage command:
                    await _sender.SendAsync(command, pending.ScheduledAt, cancellationToken);
                    break;
                case ICatEventMessage @event:
                    await _sender.PublishAsync(@event, pending.ScheduledAt, cancellationToken);
                    break;
                default:
                    throw new InvalidOperationException(
                        $"The message {pending.Message.GetType().Name} is neither an event nor a command message, so it cannot be sent.");
            }
        }

        _context.Pending.Clear();
    }
}

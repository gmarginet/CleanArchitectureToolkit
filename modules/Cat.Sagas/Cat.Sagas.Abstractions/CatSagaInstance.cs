using System;
using System.Collections.Generic;

namespace Cat.Sagas.Abstractions;

/// <summary>
/// The saved record of one saga: the state of the workflow and the place where it waits.
/// A store keeps one record per instance.
/// </summary>
public class CatSagaInstance
{
    /// <summary>
    /// The id of the instance. The timeout message carries it as its correlation id.
    /// A request carries the id of its wait instead, see <see cref="CatSagaWait.WaitId"/>.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The name of the saga, as it was registered with <c>AddCatSaga</c>. It tells the dispatcher which workflow to resume.
    /// It is the full name of the workflow class, unless the registration gave another name.
    /// </summary>
    public string WorkflowType { get; set; } = string.Empty;

    /// <summary>
    /// The version of the workflow when the instance last suspended, see <c>ICatVersionedWorkflow</c>.
    /// </summary>
    public int WorkflowVersion { get; set; }

    /// <summary>
    /// Where the instance is in its life.
    /// </summary>
    public CatSagaStatus Status { get; set; }

    /// <summary>
    /// The workflow state as JSON.
    /// </summary>
    public string State { get; set; } = string.Empty;

    /// <summary>
    /// The checkpoint of the workflow as JSON. It is empty when the instance is not waiting.
    /// </summary>
    public string? Checkpoint { get; set; }

    /// <summary>
    /// The open waits as JSON, a list of <see cref="CatSagaWait"/>. It is empty when the instance is not waiting.
    /// </summary>
    public string? Waits { get; set; }

    /// <summary>
    /// The errors of a saga that failed as JSON, a list with a <c>code</c> and a <c>message</c> per error. It is empty when the saga did not fail.
    /// </summary>
    public string? Errors { get; set; }

    /// <summary>
    /// The ids of the waits that the last run opened. It is not a column: a store saves each id with the instance, in the same save,
    /// so <see cref="ICatSagaStore.FindByWaitAsync"/> finds the instance by it. A store keeps the id until the instance is deleted.
    /// </summary>
    public IList<Guid> NewWaitIds { get; set; } = new List<Guid>();

    /// <summary>
    /// When the instance was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// When the instance was last saved.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; set; }

    /// <summary>
    /// The number of the saved version. The store raises it on every update and refuses an update that holds an older number.
    /// </summary>
    public long Version { get; set; }
}

using System;

namespace Cat.Sagas.Abstractions;

/// <summary>
/// An instance that waits, as <see cref="ICatSagaMaintenanceStore.GetWaitingAsync"/> gives it. It leaves out the state and the checkpoint.
/// </summary>
public class CatSagaWaitingItem
{
    /// <summary>
    /// The id of the instance.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The name of the saga, see <see cref="CatSagaInstance.WorkflowType"/>.
    /// </summary>
    public string WorkflowType { get; set; } = string.Empty;

    /// <summary>
    /// The version of the workflow when the instance suspended.
    /// </summary>
    public int WorkflowVersion { get; set; }

    /// <summary>
    /// The open waits as JSON, a list of <see cref="CatSagaWait"/>, with the step names and the time limits.
    /// </summary>
    public string? Waits { get; set; }

    /// <summary>
    /// When the instance was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// When the instance was last saved, which is when it started to wait.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; set; }
}

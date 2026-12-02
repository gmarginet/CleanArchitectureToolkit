namespace Cat.Sagas.EFCore;

/// <summary>
/// A row of the table <c>CatSagaWaits</c>: the id of a wait and the instance that opened it. An answer carries the id of its wait,
/// so the store finds the instance through this row. The row stays until its instance is deleted.
/// </summary>
public class CatSagaWaitRow
{
    /// <summary>
    /// The id of the wait. It is the key of the table.
    /// </summary>
    public Guid WaitId { get; set; }

    /// <summary>
    /// The id of the instance that opened the wait.
    /// </summary>
    public Guid InstanceId { get; set; }
}

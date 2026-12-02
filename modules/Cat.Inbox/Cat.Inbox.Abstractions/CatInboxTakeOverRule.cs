namespace Cat.Inbox.Abstractions;

/// <summary>
/// Which claims <see cref="ICatInboxStore.TakeOverAsync"/> may take over. A released row is always taken first.
/// </summary>
public enum CatInboxTakeOverRule
{
    /// <summary>
    /// Only a row that a failed handling released.
    /// </summary>
    ReleasedOnly,

    /// <summary>
    /// A released row, or a claim that ran out by the clock of the database. The endpoint filter uses it.
    /// </summary>
    ReleasedOrExpired,

    /// <summary>
    /// A released row, or any claim that still runs. The receiver of <c>Cat.EventProcessor</c> uses it for a redelivery,
    /// because the bus only delivers a message again when the first delivery crashed or lost its lock.
    /// </summary>
    Always
}

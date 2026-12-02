namespace Cat.Inbox.Abstractions;

/// <summary>
/// What <see cref="ICatInboxStore.TakeOverAsync"/> took.
/// </summary>
public enum CatInboxTakeOverResult
{
    /// <summary>
    /// Nothing. Another copy holds the claim, took it first, or the message is handled.
    /// </summary>
    None,

    /// <summary>
    /// A row that a failed handling released. This copy retries the work.
    /// </summary>
    Retried,

    /// <summary>
    /// A claim that ran out or that another delivery held, such as after a crash. This copy runs the work again.
    /// </summary>
    TakenOver
}

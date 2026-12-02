namespace Cat.EventProcessor.Abstractions;

/// <summary>
/// What <see cref="ICatHandledMessages.TakeOverAsync"/> took.
/// </summary>
public enum CatHandledMessageTakeOver
{
    /// <summary>
    /// Nothing. Another delivery holds the claim, took it first, or the message is handled.
    /// </summary>
    None,

    /// <summary>
    /// A claim that a failed handling released. This delivery retries the handler.
    /// </summary>
    Retried,

    /// <summary>
    /// A claim that another delivery held, such as one that crashed or lost its lock. This delivery runs the handler again.
    /// </summary>
    TakenOver
}

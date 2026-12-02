namespace Cat.EventProcessor.Abstractions;

/// <summary>
/// What <see cref="ICatHandledMessages.ClaimAsync"/> found.
/// </summary>
public enum CatHandledMessageClaim
{
    /// <summary>
    /// The message was not seen before. This delivery holds the claim now and runs the handler.
    /// </summary>
    Claimed,

    /// <summary>
    /// The message was handled before. The receiver completes it without the handler.
    /// </summary>
    Handled,

    /// <summary>
    /// A handling failed before and released its claim, so this delivery retries it.
    /// </summary>
    Released,

    /// <summary>
    /// Another delivery holds the claim. It still runs, or it crashed or lost its lock.
    /// </summary>
    Held
}

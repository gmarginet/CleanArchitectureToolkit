namespace Cat.Inbox.Abstractions;

/// <summary>
/// What <see cref="ICatInboxStore.ClaimAsync"/> found.
/// </summary>
public enum CatInboxClaimResult
{
    /// <summary>
    /// The row did not exist. This copy holds the claim now and runs the work.
    /// </summary>
    Claimed,

    /// <summary>
    /// The message was handled before. Skip the work.
    /// </summary>
    Handled,

    /// <summary>
    /// A handling failed before and released its claim. Take it over with <see cref="ICatInboxStore.TakeOverAsync"/> to retry.
    /// </summary>
    Released,

    /// <summary>
    /// Another copy holds the claim. It still runs, or it crashed and its claim did not run out yet.
    /// </summary>
    Held
}

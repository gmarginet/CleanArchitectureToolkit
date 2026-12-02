namespace Cat.Inbox.EFCore;

/// <summary>
/// One row of the inbox table: a message that the service handled, or that a copy claimed and is handling right now.
/// </summary>
public class CatInboxMessage
{
    /// <summary>
    /// The most characters of <see cref="ClaimedBy"/>.
    /// </summary>
    public const int ClaimedByMaxLength = 64;

    /// <summary>
    /// The ID of the message, as the sender set it. It is the key of the table, so a second row for the same message fails.
    /// </summary>
    public string MessageId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the message type.
    /// </summary>
    public string MessageType { get; set; } = string.Empty;

    /// <summary>
    /// When the message was handled. While the row is claimed, it is the time of the claim. The cleanup deletes the rows by this time.
    /// </summary>
    public DateTimeOffset HandledAt { get; set; }

    /// <summary>
    /// The token of the copy that claimed the row. Null for a row that was added without a claim.
    /// A release and a mark only touch a row that still carries their own token.
    /// </summary>
    public string? ClaimedBy { get; set; }

    /// <summary>
    /// When the claim runs out. Null when the message is handled. A released claim holds a fixed time long gone,
    /// and a claim that never runs out by time holds the last day of the year 9999.
    /// </summary>
    public DateTimeOffset? ClaimExpiresAt { get; set; }
}

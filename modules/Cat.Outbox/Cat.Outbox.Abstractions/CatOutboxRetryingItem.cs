using System;

namespace Cat.Outbox.Abstractions;

/// <summary>
/// A pending message that failed at least once and that the sender still tries.
/// While it waits, it holds back the messages behind it with the same key.
/// </summary>
public class CatOutboxRetryingItem
{
    /// <summary>
    /// The ID of the outbox row.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The ID of the message.
    /// </summary>
    public Guid MessageId { get; set; }

    /// <summary>
    /// The queue or topic name.
    /// </summary>
    public string EntityName { get; set; } = string.Empty;

    /// <summary>
    /// The subject of the message.
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// The session of the message, if it has one.
    /// </summary>
    public string? SessionId { get; set; }

    /// <summary>
    /// When the message was stored.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// How many times the sender tried and failed.
    /// </summary>
    public int AttemptCount { get; set; }

    /// <summary>
    /// The type and the message of the last error, at most <see cref="CatOutboxFailedItem.LastErrorMaxLength"/> characters. The stack trace is in the log.
    /// </summary>
    public string? LastError { get; set; }

    /// <summary>
    /// The earliest time of the next try.
    /// </summary>
    public DateTimeOffset? NextAttemptAt { get; set; }
}

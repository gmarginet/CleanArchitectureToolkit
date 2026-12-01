using System;

namespace Cat.Outbox.Abstractions;

/// <summary>
/// A message that the sender gave up on. It stays in the outbox until you send it again or delete it.
/// </summary>
public class CatOutboxFailedItem
{
    /// <summary>
    /// The longest <see cref="LastError"/> that a store keeps. A longer error is cut.
    /// </summary>
    public const int LastErrorMaxLength = 2000;

    /// <summary>
    /// The ID of the outbox row. Pass it to <see cref="ICatOutboxStore.RetryFailedAsync"/> to send the message again.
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
    /// When the sender gave up on the message.
    /// </summary>
    public DateTimeOffset FailedAt { get; set; }

    /// <summary>
    /// How many times the sender tried.
    /// </summary>
    public int AttemptCount { get; set; }

    /// <summary>
    /// The type and the message of the last error, at most <see cref="LastErrorMaxLength"/> characters. The stack trace is in the log.
    /// </summary>
    public string? LastError { get; set; }
}

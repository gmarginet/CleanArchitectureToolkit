using Cat.Messaging.Abstractions;

namespace Cat.Outbox.EFCore;

/// <summary>
/// One row of the outbox table.
/// </summary>
public class CatOutboxMessage
{
    /// <summary>
    /// The length of a W3C <c>traceparent</c>, which is the format that the outbox saves.
    /// </summary>
    public const int TraceParentMaxLength = 55;

    /// <summary>
    /// The ID of the row.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// When the row was added.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// When the message was sent to the transport. Null while it is pending or failed.
    /// </summary>
    public DateTimeOffset? SentAt { get; set; }

    /// <summary>
    /// How many times the sender tried and failed. It starts at 0.
    /// </summary>
    public int AttemptCount { get; set; }

    /// <summary>
    /// The earliest time of the next try after a failed try. Null when the message never failed.
    /// </summary>
    public DateTimeOffset? NextAttemptAt { get; set; }

    /// <summary>
    /// When the sender gave up on the message. Null while it is pending or sent. A failed row holds back no other row.
    /// </summary>
    public DateTimeOffset? FailedAt { get; set; }

    /// <summary>
    /// The type and the message of the last error, at most 2000 characters. Null when the message never failed.
    /// </summary>
    public string? LastError { get; set; }

    /// <summary>
    /// The queue or topic name.
    /// </summary>
    public string EntityName { get; set; } = string.Empty;

    /// <summary>
    /// Whether the message is a command message (queue) or an event (topic).
    /// </summary>
    public CatMessageKind Kind { get; set; }

    /// <summary>
    /// The serialized message.
    /// </summary>
    public byte[] Body { get; set; } = [];

    /// <summary>
    /// The content type of the body.
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// The ID of the message.
    /// </summary>
    public Guid MessageId { get; set; }

    /// <summary>
    /// The ID of the business flow.
    /// </summary>
    public Guid CorrelationId { get; set; }

    /// <summary>
    /// The subject of the message.
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// The session of the message, if it has one.
    /// </summary>
    public string? SessionId { get; set; }

    /// <summary>
    /// The moment the bus must deliver the message, if it is scheduled.
    /// </summary>
    public DateTimeOffset? ScheduledAt { get; set; }

    /// <summary>
    /// The extra properties of the message, as JSON. Null when there are none.
    /// </summary>
    public string? PropertiesJson { get; set; }

    /// <summary>
    /// The W3C <c>traceparent</c> of the activity that was running when the message was stored. The sender puts it on the
    /// message as its <c>Diagnostic-Id</c>, so the receiver continues the trace of the caller. Null when no activity ran.
    /// </summary>
    public string? TraceParent { get; set; }
}

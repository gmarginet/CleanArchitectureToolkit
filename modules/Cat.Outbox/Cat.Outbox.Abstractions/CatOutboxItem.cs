using System;
using Cat.Messaging.Abstractions;

namespace Cat.Outbox.Abstractions;

/// <summary>
/// A message that waits in the outbox to be sent.
/// </summary>
public class CatOutboxItem
{
    /// <summary>
    /// The ID of the outbox row. The store uses it to mark the row as sent or failed.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The stored message. It can be incomplete when <see cref="ReadError"/> is set, so the sender only uses it for the log.
    /// </summary>
    public CatOutgoingMessage Message { get; set; } = new CatOutgoingMessage();

    /// <summary>
    /// When the message was stored. The sender uses it for the gauge <c>cat.outbox.pending.age</c>.
    /// A store fills it. The sender leaves an item with the default value out of the gauge.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// How many times the sender tried to send the message and failed.
    /// </summary>
    public int AttemptCount { get; set; }

    /// <summary>
    /// Why the store could not turn the row into a message, such as broken JSON in the properties. Null when the row was read.
    /// The sender marks such a row as failed at once, because trying again cannot fix it.
    /// A store fills it instead of throwing, so one broken row does not stop the whole batch.
    /// </summary>
    public string? ReadError { get; set; }
}

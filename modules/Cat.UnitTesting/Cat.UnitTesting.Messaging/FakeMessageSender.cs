using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cat.Messaging;
using Cat.Messaging.Abstractions;

namespace Cat.UnitTesting.Messaging;

/// <summary>
/// A message sender for unit tests. It records the events that were published and the commands that were sent,
/// in one list and in order. It sends nothing.
/// It stands in for <see cref="ICatMessageSender"/> and for <see cref="ICatSystemMessageSender"/>, and
/// <see cref="SentMessage.AsSystem"/> tells which one was used.
/// It runs the same checks as the real sender, see <see cref="CatMessageChecks"/>, so a test fails for the same reasons as production.
/// </summary>
public class FakeMessageSender : ICatMessageSender, ICatSystemMessageSender
{
    /// <summary>
    /// Every message that was published or sent, in order.
    /// </summary>
    public List<SentMessage> Sent { get; } = new List<SentMessage>();

    /// <summary>
    /// Gives the messages of one type, in order. The type can be a message class, or <see cref="ICatEventMessage"/> or <see cref="ICatCommandMessage"/>.
    /// </summary>
    /// <typeparam name="T">The message type.</typeparam>
    /// <returns>The messages of this type.</returns>
    public IEnumerable<T> Of<T>() => Sent.Select(sent => sent.Message).OfType<T>();

    /// <summary>
    /// Clears the recorded messages.
    /// </summary>
    public void Reset() => Sent.Clear();

    /// <summary>
    /// Records an event as <see cref="ICatMessageSender"/>. Throws as the real sender does for a message that fails <see cref="CatMessageChecks"/>.
    /// </summary>
    /// <param name="message">The event.</param>
    /// <param name="scheduledAt">The time the caller asked to send it at, or <c>null</c> for now.</param>
    /// <param name="cancellationToken">Not used.</param>
    /// <returns>A completed task.</returns>
    public Task PublishAsync(ICatEventMessage message, DateTimeOffset? scheduledAt = null, CancellationToken cancellationToken = default) =>
        Record(message, scheduledAt, asSystem: false);

    /// <summary>
    /// Records a command message as <see cref="ICatMessageSender"/>. Throws as the real sender does for a message that fails <see cref="CatMessageChecks"/>.
    /// </summary>
    /// <param name="message">The command message.</param>
    /// <param name="scheduledAt">The time the caller asked to send it at, or <c>null</c> for now.</param>
    /// <param name="cancellationToken">Not used.</param>
    /// <returns>A completed task.</returns>
    public Task SendAsync(ICatCommandMessage message, DateTimeOffset? scheduledAt = null, CancellationToken cancellationToken = default) =>
        Record(message, scheduledAt, asSystem: false);

    /// <inheritdoc />
    Task ICatSystemMessageSender.PublishAsync(ICatEventMessage message, DateTimeOffset? scheduledAt, CancellationToken cancellationToken) =>
        Record(message, scheduledAt, asSystem: true);

    /// <inheritdoc />
    Task ICatSystemMessageSender.SendAsync(ICatCommandMessage message, DateTimeOffset? scheduledAt, CancellationToken cancellationToken) =>
        Record(message, scheduledAt, asSystem: true);

    private Task Record(ICatMessage message, DateTimeOffset? scheduledAt, bool asSystem)
    {
        CatMessageChecks.Check(message);
        Sent.Add(new SentMessage(message, scheduledAt, asSystem));
        return Task.CompletedTask;
    }
}

/// <summary>
/// One message that the <see cref="FakeMessageSender"/> got.
/// </summary>
public sealed class SentMessage
{
    /// <summary>
    /// Creates a record of one message.
    /// </summary>
    /// <param name="message">The event or command message.</param>
    /// <param name="scheduledAt">The time the caller asked to send it at, or <c>null</c> for now.</param>
    /// <param name="asSystem">Whether it came in through <see cref="ICatSystemMessageSender"/>.</param>
    public SentMessage(ICatMessage message, DateTimeOffset? scheduledAt, bool asSystem = false)
    {
        Message = message;
        ScheduledAt = scheduledAt;
        AsSystem = asSystem;
    }

    /// <summary>
    /// Whether the message came in through <see cref="ICatSystemMessageSender"/>, so it would carry the token of the system.
    /// False for <see cref="ICatMessageSender"/>.
    /// </summary>
    public bool AsSystem { get; }

    /// <summary>
    /// The event or command message.
    /// </summary>
    public ICatMessage Message { get; }

    /// <summary>
    /// The time the caller asked to send it at, or <c>null</c> for now.
    /// </summary>
    public DateTimeOffset? ScheduledAt { get; }
}

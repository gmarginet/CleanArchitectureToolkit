using System;
using System.Reflection;
using Cat.Messaging.Abstractions;

namespace Cat.Messaging;

/// <summary>
/// The checks that a message passes before the sender accepts it, so a mistake fails in the code that sends it and not later at the bus.
/// The senders of the module call it, and so does the fake sender of <c>Cat.UnitTesting.Messaging</c>,
/// so a unit test fails for the same reasons as production.
/// </summary>
public static class CatMessageChecks
{
    /// <summary>
    /// Checks a message. Whether it needs a session comes from <see cref="CatMessageAttribute.RequiresSession"/> of its type.
    /// </summary>
    /// <param name="message">The message to check.</param>
    /// <exception cref="ArgumentNullException">The message is null.</exception>
    /// <exception cref="ArgumentException">The message is a value type, is both an event and a command message or neither,
    /// has an empty <see cref="ICatMessage.MessageId"/>, or needs a session and has no <see cref="ICatSessionMessage.SessionId"/>.</exception>
    public static void Check(ICatMessage message)
    {
        if (message is null)
        {
            throw new ArgumentNullException(nameof(message));
        }

        var requiresSession = message.GetType().GetCustomAttribute<CatMessageAttribute>(inherit: false)?.RequiresSession ?? false;
        Check(message, requiresSession);
    }

    /// <summary>
    /// Checks a message, when the caller already knows whether its queue needs sessions, such as from an <see cref="ICatMessageNameResolver"/>.
    /// </summary>
    /// <param name="message">The message to check.</param>
    /// <param name="requiresSession">Whether the queue of the message needs sessions.</param>
    /// <exception cref="ArgumentNullException">The message is null.</exception>
    /// <exception cref="ArgumentException">The message is a value type, is both an event and a command message or neither,
    /// has an empty <see cref="ICatMessage.MessageId"/>, or needs a session and has no <see cref="ICatSessionMessage.SessionId"/>.</exception>
    public static void Check(ICatMessage message, bool requiresSession)
    {
        if (message is null)
        {
            throw new ArgumentNullException(nameof(message));
        }

        var messageType = message.GetType();

        if (messageType.IsValueType)
        {
            throw new ArgumentException(
                $"The message {messageType.FullName} is a value type. A message is a class, records included.", nameof(message));
        }

        // The topology and the receiver refuse such a type, so the sender does too, before a message goes to a topic and a queue with one name.
        if (message is ICatEventMessage == message is ICatCommandMessage)
        {
            throw new ArgumentException(
                $"The message {messageType.FullName} must be an event or a command message, not both and not neither.", nameof(message));
        }

        // The bus drops a message with a message ID it has seen, so every message with an empty ID after the first one would get lost.
        if (message.MessageId == Guid.Empty)
        {
            throw new ArgumentException(
                $"The message {messageType.FullName} has an empty MessageId. The bus would drop it as a duplicate.", nameof(message));
        }

        if (requiresSession && string.IsNullOrEmpty((message as ICatSessionMessage)?.SessionId))
        {
            throw new ArgumentException(
                $"The message {messageType.FullName} needs a session, so it needs a SessionId. " +
                "Implement ICatSessionMessage and set SessionId.", nameof(message));
        }
    }
}

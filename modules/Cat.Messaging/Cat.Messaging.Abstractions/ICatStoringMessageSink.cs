namespace Cat.Messaging.Abstractions;

/// <summary>
/// Marks an <see cref="ICatOutgoingMessageSink"/> that stores the message until the next <c>SaveChanges</c> of the service, such as the one of the outbox.
/// A module that saves data and sends a message in one go reads it, such as <c>Cat.Sagas</c>, and hands the message over before it saves.
/// </summary>
public interface ICatStoringMessageSink : ICatOutgoingMessageSink
{
}

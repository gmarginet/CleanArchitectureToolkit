using System;

namespace Cat.Messaging.Abstractions;

/// <summary>
/// Overrides the conventions of a message type.
/// Without it the queue, topic and subject use the full name of the message type, with its namespace, and sessions are off.
/// A message type is a class, records included.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, Inherited = false)]
public sealed class CatMessageAttribute : Attribute
{
    /// <summary>
    /// The name of the queue or topic, and the subject of the message. When it is null the full name of the type is used.
    /// Set it to keep the name when the type is renamed or moved to another namespace, or for a generic type.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Whether the queue needs sessions. Only a command message uses it, because it goes to a queue.
    /// The message must implement <see cref="ICatSessionMessage"/> too.
    /// </summary>
    public bool RequiresSession { get; set; }
}

using System;
using System.Reflection;
using Cat.Messaging.Abstractions;

namespace Cat.Messaging;

/// <summary>
/// Default <see cref="ICatMessageNameResolver"/>.
/// The full name of the type, with its namespace, is the name on the bus, unless <see cref="CatMessageAttribute"/> says otherwise.
/// So two services that both declare <c>StatusChanged</c> get two queues or topics.
/// </summary>
internal sealed class CatMessageNameResolver : ICatMessageNameResolver
{
    /// <summary>
    /// The longest name that Azure Service Bus accepts for a queue or a topic.
    /// </summary>
    internal const int MaxNameLength = 260;

    /// <inheritdoc />
    public string GetName(Type messageType)
    {
        if (messageType is null)
        {
            throw new ArgumentNullException(nameof(messageType));
        }

        var name = messageType.GetCustomAttribute<CatMessageAttribute>(inherit: false)?.Name;
        if (!string.IsNullOrWhiteSpace(name))
        {
            return name!;
        }

        if (messageType.IsGenericType)
        {
            throw new ArgumentException(
                $"The message type {messageType} is generic, so it has no name on the bus by convention. Set one with [CatMessage(Name = \"...\")].",
                nameof(messageType));
        }

        // A nested type has a + in its full name. A period keeps the name readable and valid on the bus.
        var fullName = (messageType.FullName ?? messageType.Name).Replace('+', '.');
        if (fullName.Length > MaxNameLength)
        {
            throw new ArgumentException(
                $"The name {fullName} of the message type has {fullName.Length} characters. A queue or topic takes at most {MaxNameLength}. " +
                "Set a shorter one with [CatMessage(Name = \"...\")].",
                nameof(messageType));
        }

        return fullName;
    }

    /// <inheritdoc />
    public bool RequiresSession(Type messageType)
    {
        return messageType.GetCustomAttribute<CatMessageAttribute>(inherit: false)?.RequiresSession ?? false;
    }

    /// <inheritdoc />
    public CatMessageKind GetKind(Type messageType)
    {
        var isEvent = typeof(ICatEventMessage).IsAssignableFrom(messageType);
        var isCommand = typeof(ICatCommandMessage).IsAssignableFrom(messageType);

        if (isEvent == isCommand)
        {
            throw new ArgumentException(
                $"{messageType.Name} must be an event or a command message, not both and not neither.",
                nameof(messageType));
        }

        return isEvent ? CatMessageKind.Event : CatMessageKind.Command;
    }
}

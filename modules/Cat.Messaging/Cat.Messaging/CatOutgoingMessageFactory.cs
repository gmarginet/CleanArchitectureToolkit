using System;
using System.Globalization;
using Cat.Messaging.Abstractions;

namespace Cat.Messaging;

/// <summary>
/// Builds the <see cref="CatOutgoingMessage"/> of a message, without the token. Every sender uses it, so they all write the same message.
/// </summary>
internal static class CatOutgoingMessageFactory
{
    /// <summary>
    /// Checks the message and builds what goes to the bus: the name, the body, the ids and both cultures of the sender.
    /// </summary>
    /// <param name="message">The message to send.</param>
    /// <param name="kind">Event or command.</param>
    /// <param name="scheduledAt">The moment the bus must deliver the message, or null for now.</param>
    /// <param name="nameResolver">Finds the queue or topic name of the message type.</param>
    /// <param name="serializer">Turns the message into a body.</param>
    /// <returns>The message, ready for a token.</returns>
    /// <exception cref="ArgumentNullException">The message is null.</exception>
    public static CatOutgoingMessage Create(ICatMessage message, CatMessageKind kind, DateTimeOffset? scheduledAt,
        ICatMessageNameResolver nameResolver, ICatMessageSerializer serializer)
    {
        if (message is null)
        {
            throw new ArgumentNullException(nameof(message));
        }

        var messageType = message.GetType();
        CatMessageChecks.Check(message, nameResolver.RequiresSession(messageType));

        var name = nameResolver.GetName(messageType);

        var outgoing = new CatOutgoingMessage
        {
            EntityName = name,
            Kind = kind,
            Subject = name,
            Body = serializer.Serialize(message, messageType),
            ContentType = serializer.ContentType,
            MessageId = message.MessageId,
            CorrelationId = message.CorrelationId,
            SessionId = (message as ICatSessionMessage)?.SessionId,
            ScheduledAt = scheduledAt
        };

        // Both cultures of the sender, with the names of .NET. The invariant culture has an empty name and is not written.
        var culture = CultureInfo.CurrentCulture.Name;
        if (culture.Length > 0)
        {
            outgoing.Properties[CatMessageProperties.Culture] = culture;
        }

        var uiCulture = CultureInfo.CurrentUICulture.Name;
        if (uiCulture.Length > 0)
        {
            outgoing.Properties[CatMessageProperties.UICulture] = uiCulture;
        }

        return outgoing;
    }

    /// <summary>
    /// Puts the token in the <c>Authorization</c> property.
    /// </summary>
    /// <param name="outgoing">The message.</param>
    /// <param name="token">The raw token, without the <c>Bearer</c> prefix.</param>
    public static void SetToken(CatOutgoingMessage outgoing, string token)
    {
        outgoing.Properties[CatMessageProperties.Authorization] = "Bearer " + token;
    }
}

using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Cat.Messaging.Abstractions;

namespace Cat.Messaging;

/// <summary>
/// The shared work of <see cref="ICatMessageSender"/> and <see cref="ICatSystemMessageSender"/>. They differ only in the subject of the token.
/// Builds a <see cref="CatOutgoingMessage"/> from the message and gives it to the <see cref="ICatOutgoingMessageSink"/>.
/// </summary>
internal abstract class CatMessageSenderBase
{
    private readonly ICatMessageNameResolver _nameResolver;
    private readonly ICatMessageSerializer _serializer;
    private readonly ICatOutgoingMessageSink _sink;
    private readonly ICatTokenProvider? _tokenProvider;

    /// <summary>
    /// Creates the sender.
    /// </summary>
    /// <param name="nameResolver">Finds the queue or topic name of the message type.</param>
    /// <param name="serializer">Turns the message into a body.</param>
    /// <param name="sink">Takes the finished message, to send it or to store it in the outbox.</param>
    /// <param name="tokenProvider">Gives the token that travels with the message. Without one, a message carries no token.</param>
    protected CatMessageSenderBase(ICatMessageNameResolver nameResolver, ICatMessageSerializer serializer, ICatOutgoingMessageSink sink,
        ICatTokenProvider? tokenProvider = null)
    {
        _nameResolver = nameResolver;
        _serializer = serializer;
        _sink = sink;
        _tokenProvider = tokenProvider;
    }

    /// <inheritdoc />
    public Task PublishAsync(ICatEventMessage message, DateTimeOffset? scheduledAt = null, CancellationToken cancellationToken = default)
    {
        return AcceptAsync(message, CatMessageKind.Event, scheduledAt, cancellationToken);
    }

    /// <inheritdoc />
    public Task SendAsync(ICatCommandMessage message, DateTimeOffset? scheduledAt = null, CancellationToken cancellationToken = default)
    {
        return AcceptAsync(message, CatMessageKind.Command, scheduledAt, cancellationToken);
    }

    private async Task AcceptAsync(ICatMessage message, CatMessageKind kind, DateTimeOffset? scheduledAt, CancellationToken cancellationToken)
    {
        if (message is null)
        {
            throw new ArgumentNullException(nameof(message));
        }

        var messageType = message.GetType();
        var requiresSession = _nameResolver.RequiresSession(messageType);
        CheckMessage(message, messageType, requiresSession);

        var name = _nameResolver.GetName(messageType);

        var outgoing = new CatOutgoingMessage
        {
            EntityName = name,
            Kind = kind,
            Subject = name,
            Body = _serializer.Serialize(message, messageType),
            ContentType = _serializer.ContentType,
            MessageId = message.MessageId,
            CorrelationId = message.CorrelationId,
            SessionId = (message as ICatSessionMessage)?.SessionId,
            ScheduledAt = scheduledAt
        };

        var culture = CultureInfo.CurrentUICulture.Name;
        if (culture.Length > 0)
        {
            outgoing.Properties[CatMessageProperties.Culture] = culture;
        }

        if (_tokenProvider == null)
        {
            RequireNoTokenProvider();
        }
        else
        {
            var subject = ChooseSubject(scheduledAt);
            var token = await _tokenProvider.GetTokenAsync(subject, cancellationToken).ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(token))
            {
                outgoing.Properties[CatMessageProperties.Authorization] = "Bearer " + token;
            }
            else if (subject == CatTokenSubject.System)
            {
                // Without a token the message would run as the anonymous user, which is not what the system was asked for.
                throw new InvalidOperationException(
                    $"The message {messageType.FullName} needs the token of the system, but ICatTokenProvider gave none for CatTokenSubject.System.");
            }
        }

        await _sink.AcceptAsync(outgoing, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Checks the message before it is accepted, so a mistake fails in the code that sends it and not later at the bus.
    /// </summary>
    private static void CheckMessage(ICatMessage message, Type messageType, bool requiresSession)
    {
        if (messageType.IsValueType)
        {
            throw new ArgumentException(
                $"The message {messageType.FullName} is a value type. A message is a class, records included.", nameof(message));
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
                $"The message {messageType.FullName} goes to a queue with sessions, so it needs a SessionId. " +
                "Implement ICatSessionMessage and set SessionId.", nameof(message));
        }
    }

    /// <summary>
    /// Picks the subject of the token for a message.
    /// </summary>
    protected abstract CatTokenSubject ChooseSubject(DateTimeOffset? scheduledAt);

    /// <summary>
    /// Called when no token provider is registered. The default sends the message without a token.
    /// </summary>
    protected virtual void RequireNoTokenProvider()
    {
    }
}

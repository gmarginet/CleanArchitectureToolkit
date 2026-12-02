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
        CatMessageChecks.Check(message, _nameResolver.RequiresSession(messageType));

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

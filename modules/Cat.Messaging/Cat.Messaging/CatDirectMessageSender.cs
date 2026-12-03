using System;
using System.Threading;
using System.Threading.Tasks;
using Cat.Messaging.Abstractions;

namespace Cat.Messaging;

/// <summary>
/// Default <see cref="ICatDirectMessageSender"/>. Builds the message like the other senders and gives it to the transport, never to the outbox.
/// </summary>
internal sealed class CatDirectMessageSender : ICatDirectMessageSender
{
    private readonly ICatMessageNameResolver _nameResolver;
    private readonly ICatMessageSerializer _serializer;
    private readonly ICatMessageTransport _transport;
    private readonly ICatTokenProvider? _tokenProvider;

    /// <summary>
    /// Creates the sender.
    /// </summary>
    /// <param name="nameResolver">Finds the queue or topic name of the message type.</param>
    /// <param name="serializer">Turns the message into a body.</param>
    /// <param name="transport">Sends the message to the broker.</param>
    /// <param name="tokenProvider">Gives the token, when the caller asks for one.</param>
    public CatDirectMessageSender(ICatMessageNameResolver nameResolver, ICatMessageSerializer serializer, ICatMessageTransport transport,
        ICatTokenProvider? tokenProvider = null)
    {
        _nameResolver = nameResolver;
        _serializer = serializer;
        _transport = transport;
        _tokenProvider = tokenProvider;
    }

    /// <inheritdoc />
    public Task PublishAsync(ICatEventMessage message, CatTokenSubject? tokenSubject = null, CancellationToken cancellationToken = default)
    {
        return SendNowAsync(message, CatMessageKind.Event, tokenSubject, cancellationToken);
    }

    /// <inheritdoc />
    public Task SendAsync(ICatCommandMessage message, CatTokenSubject? tokenSubject = null, CancellationToken cancellationToken = default)
    {
        return SendNowAsync(message, CatMessageKind.Command, tokenSubject, cancellationToken);
    }

    private async Task SendNowAsync(ICatMessage message, CatMessageKind kind, CatTokenSubject? tokenSubject, CancellationToken cancellationToken)
    {
        var outgoing = CatOutgoingMessageFactory.Create(message, kind, null, _nameResolver, _serializer);

        if (tokenSubject.HasValue)
        {
            var token = _tokenProvider == null
                ? null
                : await _tokenProvider.GetTokenAsync(tokenSubject.Value, cancellationToken).ConfigureAwait(false);

            if (!string.IsNullOrWhiteSpace(token))
            {
                CatOutgoingMessageFactory.SetToken(outgoing, token!);
            }
            else if (tokenSubject.Value == CatTokenSubject.System)
            {
                // Without a token the message would run as the anonymous user, which is not what the caller asked for.
                throw new InvalidOperationException(
                    $"The message {message.GetType().FullName} needs the token of the system, but no ICatTokenProvider gave one for CatTokenSubject.System.");
            }
        }

        await _transport.SendAsync(outgoing, cancellationToken).ConfigureAwait(false);
    }
}

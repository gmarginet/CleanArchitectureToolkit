using System;
using System.Threading;
using System.Threading.Tasks;
using Cat.Messaging.Abstractions;
using Cat.Sql.Cdc.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Sql.Cdc.Messaging;

/// <summary>
/// Sends the changes as event messages through <see cref="ICatDirectMessageSender"/>.
/// The message id is always the id of the change, so the bus can drop a repeat.
/// It sends straight to the transport and never through the outbox, also when the outbox is on.
/// The change table and the position of the reader already do the work of an outbox: a failed send is read again with the same message id.
/// It is safe to call for several tables at the same time.
/// </summary>
public class CatMessagingChangeSink : ICatChangeSink
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly CatTokenSubject? _tokenSubject;

    /// <summary>
    /// Creates the sink that sends without a token.
    /// </summary>
    /// <param name="scopeFactory">Gives a scope for every message, because the message sender is scoped.</param>
    public CatMessagingChangeSink(IServiceScopeFactory scopeFactory)
        : this(scopeFactory, new CatSqlCdcMessagingOptions())
    {
    }

    /// <summary>
    /// Creates the sink with its options.
    /// </summary>
    /// <param name="scopeFactory">Gives a scope for every message, because the message sender is scoped.</param>
    /// <param name="options">The options, such as the token of the messages.</param>
    /// <param name="isService">Tells whether an <see cref="ICatTokenProvider"/> is registered. The container gives it.</param>
    /// <exception cref="InvalidOperationException">The options ask for the token of the system, and no <see cref="ICatTokenProvider"/> is registered.</exception>
    public CatMessagingChangeSink(IServiceScopeFactory scopeFactory, CatSqlCdcMessagingOptions options, IServiceProviderIsService? isService = null)
    {
        _scopeFactory = scopeFactory;
        _tokenSubject = options.Token == CatCdcMessageToken.System ? CatTokenSubject.System : null;

        if (_tokenSubject == CatTokenSubject.System && isService != null && !isService.IsService(typeof(ICatTokenProvider)))
        {
            throw new InvalidOperationException(
                "AddCatSqlCdcMessaging sends with the token of the system, but no ICatTokenProvider is registered. Register one, or set Token to None.");
        }
    }

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The message is not an event message, or it has another id than the change and cannot be set.</exception>
    public async Task SendAsync(CatChange change, object message, CancellationToken cancellationToken = default)
    {
        var eventMessage = message switch
        {
            CatChange => Convert(change),
            ICatEventMessage typed => typed,
            _ => throw new InvalidOperationException(
                $"The message type {message.GetType().Name} of table '{change.Table}' must implement ICatEventMessage to be sent through Cat.Messaging.")
        };

        if (eventMessage is CatEventMessage settable)
        {
            settable.MessageId = change.MessageId;
        }
        else if (eventMessage.MessageId != change.MessageId)
        {
            throw new InvalidOperationException(
                $"The message {eventMessage.GetType().Name} of table '{change.Table}' must use the MessageId of the change. Derive from CatEventMessage or copy change.MessageId.");
        }

        using var scope = _scopeFactory.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ICatDirectMessageSender>();
        await sender.PublishAsync(eventMessage, _tokenSubject, cancellationToken).ConfigureAwait(false);
    }

    private static CatCdcChangeMessage Convert(CatChange change)
    {
        return new CatCdcChangeMessage
        {
            Table = change.Table,
            Source = change.Source,
            Operation = change.Operation,
            TransactionId = System.Convert.ToHexString(change.TransactionId),
            TransactionTime = change.TransactionTime,
            Keys = change.Keys,
            Old = change.Old,
            New = change.New,
            OccurredAt = change.TransactionTime
        };
    }
}

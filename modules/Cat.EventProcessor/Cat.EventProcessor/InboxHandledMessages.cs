using System;
using System.Threading;
using System.Threading.Tasks;
using Cat.EventProcessor.Abstractions;
using Cat.Inbox.Abstractions;

namespace Cat.EventProcessor;

/// <summary>
/// <see cref="ICatHandledMessages"/> on top of the <see cref="ICatInboxStore"/> of <c>Cat.Inbox</c>.
/// The receiver uses it when the service registers no <see cref="ICatHandledMessages"/> of its own.
/// The key is the bare id of the message, because the bus sets a unique id per message.
/// </summary>
internal sealed class InboxHandledMessages : ICatHandledMessages
{
    private readonly ICatInboxStore _store;

    public InboxHandledMessages(ICatInboxStore store)
    {
        _store = store;
    }

    /// <inheritdoc />
    public async Task<CatHandledMessageClaim> ClaimAsync(string messageId, string messageType, string holder, CancellationToken cancellationToken = default)
    {
        // No expiry: the bus tells the receiver when to take over, with the delivery count.
        var claim = await _store.ClaimAsync(messageId, messageType, holder, null, cancellationToken).ConfigureAwait(false);
        return claim switch
        {
            CatInboxClaimResult.Claimed => CatHandledMessageClaim.Claimed,
            CatInboxClaimResult.Handled => CatHandledMessageClaim.Handled,
            CatInboxClaimResult.Released => CatHandledMessageClaim.Released,
            CatInboxClaimResult.Held => CatHandledMessageClaim.Held,
            _ => throw new InvalidOperationException($"The inbox store returned an unknown claim result {claim}.")
        };
    }

    /// <inheritdoc />
    public async Task<CatHandledMessageTakeOver> TakeOverAsync(string messageId, string holder, bool redelivery, CancellationToken cancellationToken = default)
    {
        var rule = redelivery ? CatInboxTakeOverRule.Always : CatInboxTakeOverRule.ReleasedOnly;
        var taken = await _store.TakeOverAsync(messageId, holder, null, rule, cancellationToken).ConfigureAwait(false);
        return taken switch
        {
            CatInboxTakeOverResult.Retried => CatHandledMessageTakeOver.Retried,
            CatInboxTakeOverResult.TakenOver => CatHandledMessageTakeOver.TakenOver,
            _ => CatHandledMessageTakeOver.None
        };
    }

    /// <inheritdoc />
    public void MarkHandled(string messageId) => _store.MarkHandled(messageId);

    /// <inheritdoc />
    public Task ReleaseAsync(string messageId, string holder, CancellationToken cancellationToken = default) =>
        _store.ReleaseAsync(messageId, holder, cancellationToken);

    /// <inheritdoc />
    public Task SavePendingAsync(CancellationToken cancellationToken = default) => _store.SavePendingAsync(cancellationToken);
}

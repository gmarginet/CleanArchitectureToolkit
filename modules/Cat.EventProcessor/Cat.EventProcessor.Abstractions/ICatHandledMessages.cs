using System.Threading;
using System.Threading.Tasks;

namespace Cat.EventProcessor.Abstractions;

/// <summary>
/// Remembers the messages that were handled, so the receiver can skip a message that comes again.
/// The receiver asks the container for it when <see cref="CatReceiveOptions.UseInbox"/> is on.
/// You do not need one for the inbox of <c>Cat.Inbox</c>: without a registration, the receiver uses the inbox store of that module,
/// such as the one of <c>AddCatInboxEfCore</c>. Register an implementation of your own to replace it.
/// </summary>
/// <remarks>
/// <para>
/// The receiver claims the message with <see cref="ClaimAsync"/> before the handler, in a save of its own, so a second copy never runs
/// the handler at the same moment. <see cref="MarkHandled"/> changes the claim to handled without a save, so the first save of the work
/// commits the mark with it. The receiver opens <c>CatInboxHandling</c> of <c>Cat.Inbox</c> before the claim, so the store of that module
/// hands the mark to the first save in any scope, such as the one of a command. A handler that saves nothing leaves the mark pending,
/// so the receiver calls <see cref="SavePendingAsync"/> after a success. After a failure the receiver calls <see cref="ReleaseAsync"/>,
/// so the retry runs.
/// </para>
/// <para>
/// A handler saves once, or in one transaction. A handler that saves part of its work and fails afterwards runs that part again on the retry.
/// </para>
/// </remarks>
public interface ICatHandledMessages
{
    /// <summary>
    /// Claims the message before the handler runs, in a save of its own. The claim does not run out by time.
    /// </summary>
    /// <param name="messageId">The id of the message.</param>
    /// <param name="messageType">The name of the message type.</param>
    /// <param name="holder">The token of this delivery. Only the same token can release the claim or mark it as handled.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>Whether this delivery claimed the message, or what it found instead.</returns>
    Task<CatHandledMessageClaim> ClaimAsync(string messageId, string messageType, string holder, CancellationToken cancellationToken = default);

    /// <summary>
    /// Takes over a claim that <see cref="ClaimAsync"/> could not get. A released claim is taken first.
    /// </summary>
    /// <param name="messageId">The id of the message.</param>
    /// <param name="holder">The token of this delivery.</param>
    /// <param name="redelivery">True when the bus delivers the message again, after a crash or a lock that ran out.
    /// Then a claim that another delivery holds is taken too. False takes only a released claim.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>What this delivery took, or <see cref="CatHandledMessageTakeOver.None"/>.</returns>
    Task<CatHandledMessageTakeOver> TakeOverAsync(string messageId, string holder, bool redelivery, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the claim of this scope to handled in the unit of work of the current scope. It does not save.
    /// </summary>
    /// <param name="messageId">The id of the message.</param>
    void MarkHandled(string messageId);

    /// <summary>
    /// Releases the claim after a failed or cancelled handling, so the retry runs. It runs at once.
    /// </summary>
    /// <param name="messageId">The id of the message.</param>
    /// <param name="holder">The token of the claim.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>A task that completes when the claim is released.</returns>
    Task ReleaseAsync(string messageId, string holder, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the mark of <see cref="MarkHandled"/> when no save of the work carried it, such as for a handler that only sends a mail.
    /// The receiver calls it only when the handler returned a success. A mark that is already saved is not saved again,
    /// but other pending changes of the scope, such as an outbox row, are saved.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>A task that completes when the mark is saved.</returns>
    Task SavePendingAsync(CancellationToken cancellationToken = default);
}

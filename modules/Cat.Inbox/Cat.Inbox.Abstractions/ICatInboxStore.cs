using System;
using System.Threading;
using System.Threading.Tasks;

namespace Cat.Inbox.Abstractions;

/// <summary>
/// Remembers which messages or calls the service handled. The receiver of <c>Cat.EventProcessor</c> and the endpoint filter
/// of <c>Cat.Inbox.AspNetCore</c> call it. The store works on the context of the current scope, the same one the handler uses.
/// </summary>
/// <remarks>
/// <para>
/// Before the work, the caller claims the row with <see cref="ClaimAsync"/>, in a save of its own. A second copy of the message
/// then fails on the key, so the work never runs twice at the same moment. <see cref="MarkHandled"/> changes the claimed row to handled
/// without a save. Inside an open <see cref="CatInboxHandling"/>, the first save of the work commits the mark with it, also in a scope of its own.
/// After a failure the caller releases the row with <see cref="ReleaseAsync"/>, so a retry runs.
/// </para>
/// <para>
/// A handler saves once, or in one transaction. A handler that saves part of its work and fails afterwards runs that part again on the retry.
/// </para>
/// </remarks>
public interface ICatInboxStore
{
    /// <summary>
    /// Tells whether the message was handled before. A row that a copy claimed and did not mark as handled yet does not count.
    /// </summary>
    /// <param name="messageId">The ID of the message.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>True when the inbox holds the message as handled.</returns>
    Task<bool> ExistsAsync(string messageId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds the message to the inbox as handled, without a claim. It does not save by itself. The <c>SaveChanges</c> of the handler saves it with the work.
    /// Use it in a handler of your own that checks <see cref="ExistsAsync"/> first. The receiver and the endpoint filter claim instead.
    /// </summary>
    /// <param name="messageId">The ID of the message.</param>
    /// <param name="messageType">The name of the message type.</param>
    void Add(string messageId, string messageType);

    /// <summary>
    /// Claims the message before the work, in a save of its own. The row is marked as running and stays tracked, so
    /// <see cref="MarkHandled"/> can change it afterwards.
    /// </summary>
    /// <remarks>
    /// A failed insert only counts as lost when the row exists afterwards. Otherwise the store throws the error of the database,
    /// so a short database error fails the handling and the handling is retried.
    /// The store throws an <see cref="InvalidOperationException"/> when the context holds other changes that are not saved,
    /// because the save of the claim would write them before the work runs.
    /// </remarks>
    /// <param name="messageId">The ID of the message, at most 128 characters.</param>
    /// <param name="messageType">The name of the message type.</param>
    /// <param name="holder">The token of this copy. Only a copy with the same token can release the claim or mark it as handled.</param>
    /// <param name="claimDuration">How long the claim lasts before another copy may take it over. Null for a claim that never runs out by time,
    /// such as one of the receiver, which the bus tells when to take over.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>Whether this copy claimed the row, or what it found instead.</returns>
    Task<CatInboxClaimResult> ClaimAsync(string messageId, string messageType, string holder, TimeSpan? claimDuration,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Takes over the claim of a row that <see cref="ClaimAsync"/> could not claim, in one update, so only one copy gets it.
    /// A row that a failed handling released is taken first. The row stays tracked afterwards, as after a claim.
    /// </summary>
    /// <param name="messageId">The ID of the message.</param>
    /// <param name="holder">The token of this copy.</param>
    /// <param name="claimDuration">How long the new claim lasts. Null for a claim that never runs out by time.</param>
    /// <param name="rule">Which claims may be taken over.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>What this copy took, or <see cref="CatInboxTakeOverResult.None"/>.</returns>
    Task<CatInboxTakeOverResult> TakeOverAsync(string messageId, string holder, TimeSpan? claimDuration, CatInboxTakeOverRule rule,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the row that this scope claimed or took over to handled. It does not save. Inside an open <see cref="CatInboxHandling"/>,
    /// a store that supports it hands the mark to the first save of the work, in any scope. Otherwise the next <c>SaveChanges</c> on the context
    /// of this scope commits it. The mark only lands on a row that still carries the token of the claim, so a save after another copy took
    /// the claim over fails.
    /// </summary>
    /// <param name="messageId">The ID of the message.</param>
    void MarkHandled(string messageId);

    /// <summary>
    /// Releases the claim after a failed handling, so a retry can take it over. It runs at once, with its own statement.
    /// A row that the save of the handler already marked as handled goes back to running. Only a row that still carries the given token changes.
    /// </summary>
    /// <param name="messageId">The ID of the message.</param>
    /// <param name="holder">The token of the claim.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>A task that completes when the row is released.</returns>
    Task ReleaseAsync(string messageId, string holder, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves a row of <see cref="Add"/> or a mark of <see cref="MarkHandled"/> that is still not saved, such as after a handler that saves nothing.
    /// A mark that went out with the work is not saved again. The receiver and the endpoint filter call it only after a success.
    /// A store on a unit of work also saves the other changes that are still pending in it, such as an outbox row.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>True when an inbox row was saved, false when none was pending.</returns>
    Task<bool> SavePendingAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the rows that were handled or claimed before the given time, the oldest first, in batches. It runs at once and does not wait for a <c>SaveChanges</c>.
    /// Call it from your own job. Keep a row at least as long as the bus can still deliver the same message again.
    /// </summary>
    /// <param name="handledBefore">The time limit. A row handled before this time is deleted. A time with any offset works, the store turns it into UTC.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of deleted rows.</returns>
    Task<int> DeleteOlderThanAsync(DateTimeOffset handledBefore, CancellationToken cancellationToken = default);
}

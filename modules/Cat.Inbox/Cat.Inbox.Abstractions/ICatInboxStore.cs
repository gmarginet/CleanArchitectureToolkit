using System;
using System.Threading;
using System.Threading.Tasks;

namespace Cat.Inbox.Abstractions;

/// <summary>
/// Remembers which messages or calls the service handled. The receiver of <c>Cat.EventProcessor</c> and the endpoint filter
/// of <c>Cat.Inbox.AspNetCore</c> call it. The store works on the context of the current scope,
/// the same one the handler uses, so the row is saved by the <c>SaveChanges</c> of the handler.
/// </summary>
public interface ICatInboxStore
{
    /// <summary>
    /// Tells whether the message was handled before.
    /// </summary>
    /// <param name="messageId">The ID of the message.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>True when the inbox holds the message.</returns>
    Task<bool> ExistsAsync(string messageId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds the message to the inbox. It does not save by itself. The <c>SaveChanges</c> of the handler saves it with the work.
    /// </summary>
    /// <param name="messageId">The ID of the message.</param>
    /// <param name="messageType">The name of the message type.</param>
    void Add(string messageId, string messageType);

    /// <summary>
    /// Saves a row that <see cref="Add"/> added and that is still not saved, such as after a handler that saves nothing.
    /// A row that the handler saved with its work leaves nothing to do. The receiver of <c>Cat.EventProcessor</c> calls it
    /// only after the handler succeeded. A store on a unit of work also saves the other changes that are still pending in it.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>True when a row was saved, false when nothing was pending.</returns>
    Task<bool> SavePendingAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the rows that were handled before the given time. It runs at once and does not wait for a <c>SaveChanges</c>.
    /// Call it from your own job. Keep a row at least as long as the bus can still deliver the same message again.
    /// </summary>
    /// <param name="handledBefore">The time limit. A row handled before this time is deleted.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of deleted rows.</returns>
    Task<int> DeleteOlderThanAsync(DateTimeOffset handledBefore, CancellationToken cancellationToken = default);
}

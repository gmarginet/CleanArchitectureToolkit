using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cat.Messaging.Abstractions;

namespace Cat.Outbox.Abstractions;

/// <summary>
/// Stores the messages of the outbox. <c>Cat.Outbox.EFCore</c> has the implementation for EF Core.
/// A row is pending, sent or failed. A pending row has no sent time and no failed time.
/// </summary>
public interface ICatOutboxStore
{
    /// <summary>
    /// Adds a message to the outbox. It does not save by itself.
    /// The unit of work that saves the data saves the message too, which is the whole point of the outbox.
    /// </summary>
    /// <param name="message">The message to store.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>A task that completes when the message is added.</returns>
    Task AddAsync(CatOutgoingMessage message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the pending messages that may be sent now, oldest first.
    /// It leaves out a row whose next try is later than <paramref name="now"/>.
    /// It also leaves out a row when an older pending row of the same key failed at least once, so the order of the key is kept.
    /// The key depends on <paramref name="orderScope"/>: the entity and the session, the whole outbox, or no key at all.
    /// A row that cannot be turned into a message comes back with its <see cref="CatOutboxItem.ReadError"/> set, and the store does not throw.
    /// </summary>
    /// <param name="maxCount">The maximum number of messages to get.</param>
    /// <param name="orderScope">Which rows a failing row holds back.</param>
    /// <param name="now">The current time.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The pending messages.</returns>
    Task<IReadOnlyList<CatOutboxItem>> GetPendingAsync(int maxCount, CatOutboxOrderScope orderScope, DateTimeOffset now,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks a message as sent and saves that.
    /// </summary>
    /// <param name="id">The <see cref="CatOutboxItem.Id"/> of the message.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>A task that completes when the change is saved.</returns>
    Task MarkSentAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Records a failed try that is tried again later. It adds one to the attempt count, keeps the error and sets the time of the next try.
    /// It saves at once.
    /// </summary>
    /// <param name="id">The <see cref="CatOutboxItem.Id"/> of the message.</param>
    /// <param name="error">The type and the message of the error. The store cuts it at <see cref="CatOutboxFailedItem.LastErrorMaxLength"/> characters.</param>
    /// <param name="nextAttemptAt">The earliest time of the next try.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>A task that completes when the change is saved.</returns>
    Task RecordFailedAttemptAsync(Guid id, string error, DateTimeOffset nextAttemptAt, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks a message as failed, so the sender stops trying it. It adds one to the attempt count and keeps the error.
    /// The row stops holding back the rows behind it. It saves at once.
    /// </summary>
    /// <param name="id">The <see cref="CatOutboxItem.Id"/> of the message.</param>
    /// <param name="error">The type and the message of the error. The store cuts it at <see cref="CatOutboxFailedItem.LastErrorMaxLength"/> characters.</param>
    /// <param name="failedAt">When the sender gave up.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>A task that completes when the change is saved.</returns>
    Task MarkFailedAsync(Guid id, string error, DateTimeOffset failedAt, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the failed messages, the oldest failure first. Use it for an admin endpoint or a support screen.
    /// Rows with the same failed time come in the order of their ID, so the pages do not overlap.
    /// </summary>
    /// <param name="maxCount">The maximum number of messages to get.</param>
    /// <param name="skip">The number of messages to skip, for the next page.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The failed messages.</returns>
    Task<IReadOnlyList<CatOutboxFailedItem>> GetFailedAsync(int maxCount, int skip = 0, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the pending messages that failed at least once and that the sender still tries, the oldest first.
    /// A blocked key shows up here, also when <c>MaxAttempts</c> is null and the row never fails for good.
    /// Rows with the same stored time come in the order of their ID, so the pages do not overlap.
    /// </summary>
    /// <param name="maxCount">The maximum number of messages to get.</param>
    /// <param name="skip">The number of messages to skip, for the next page.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The messages that still try.</returns>
    Task<IReadOnlyList<CatOutboxRetryingItem>> GetRetryingAsync(int maxCount, int skip = 0, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a failed message again. It clears the failed time, the attempt count and the time of the next try, so the row is pending again.
    /// It runs at once and does not wait for a <c>SaveChanges</c>.
    /// </summary>
    /// <param name="id">The <see cref="CatOutboxFailedItem.Id"/> of the message.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns><c>true</c> when the row was failed and is pending again, <c>false</c> when no failed row has that ID.</returns>
    Task<bool> RetryFailedAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends every failed message again, for example after a long outage of the bus. It works like <see cref="RetryFailedAsync"/> for each row.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of rows that are pending again.</returns>
    Task<int> RetryAllFailedAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the rows that were sent before the given time. A row that is pending or failed is never deleted.
    /// It runs at once and does not wait for a <c>SaveChanges</c>.
    /// Call it from your own job. Keep a sent row for a while, so you can still look up a message that went missing.
    /// </summary>
    /// <param name="sentBefore">The time limit. A row sent before this time is deleted. A time with any offset works, the store turns it into UTC.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of deleted rows.</returns>
    Task<int> DeleteOlderThanAsync(DateTimeOffset sentBefore, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the rows that failed before the given time. Nothing else deletes a failed row.
    /// It runs at once and does not wait for a <c>SaveChanges</c>.
    /// Call it from your own job, after the time you give your support team to look at a failed message.
    /// A failed row holds the body and the properties of the message, so this is also how you stop keeping them.
    /// </summary>
    /// <param name="failedBefore">The time limit. A row that failed before this time is deleted. A time with any offset works, the store turns it into UTC.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of deleted rows.</returns>
    Task<int> DeleteFailedOlderThanAsync(DateTimeOffset failedBefore, CancellationToken cancellationToken = default);

    /// <summary>
    /// Takes or renews the lease of the sender. Only the holder of the lease sends, so in normal work several instances of a service do not send the same row.
    /// A row can still go twice: after a crash between the send and <see cref="MarkSentAsync"/>, or when one send takes longer than the lease
    /// and another instance takes it over. The receiver handles that, such as with an inbox.
    /// The lease is free when nobody holds it or when it ran out.
    /// </summary>
    /// <param name="holder">The name of this sender. It is the same for every call of one sender.</param>
    /// <param name="duration">How long the lease lasts from now.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns><c>true</c> when this sender holds the lease now, <c>false</c> when another sender holds it.</returns>
    Task<bool> TryAcquireLeaseAsync(string holder, TimeSpan duration, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gives the lease back when the sender stops, so another instance can take over at once. It does nothing when another sender holds it.
    /// </summary>
    /// <param name="holder">The name of this sender.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>A task that completes when the lease is free.</returns>
    Task ReleaseLeaseAsync(string holder, CancellationToken cancellationToken = default);
}

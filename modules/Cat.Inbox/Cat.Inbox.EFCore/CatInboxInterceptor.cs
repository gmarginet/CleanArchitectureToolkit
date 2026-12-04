using System.Data.Common;
using System.Runtime.CompilerServices;
using Cat.Inbox.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace Cat.Inbox.EFCore;

/// <summary>
/// Adds the pending mark of the inbox to the first save of the work, in any scope of the handling, so the work and the mark commit together.
/// It also follows the transaction of that save, so a mark inside a transaction only counts as saved after the commit.
/// </summary>
/// <remarks>
/// <para>
/// A context that tracks the inbox row itself, such as the one of the receiver, commits the mark with its own save. Every other context
/// of the type <typeparamref name="TDbContext"/> gets a stub of the row with the token of the claim, so the save fails when another copy took
/// the claim over.
/// </para>
/// <para>
/// No save carries the mark while a <see cref="CatInboxHold"/> or a <c>TransactionScope</c> is open. A save after the mark went out logs a warning,
/// unless it runs inside the transaction that holds the mark.
/// </para>
/// </remarks>
/// <typeparam name="TDbContext">The context type of the inbox store.</typeparam>
internal sealed class CatInboxInterceptor<TDbContext> : ISaveChangesInterceptor, IDbTransactionInterceptor
    where TDbContext : DbContext
{
    private readonly ILogger? _logger;

    // The row of a context that a hold kept back, so the mark doesn't go out with a save inside a workflow.
    private readonly ConditionalWeakTable<DbContext, HeldBackRow> _heldBack = new();

    // The stub that a save carries, so it is detached after that save.
    private readonly ConditionalWeakTable<DbContext, EntityEntry<CatInboxMessage>> _stubs = new();

    public CatInboxInterceptor(ILoggerFactory? loggerFactory = null)
    {
        _logger = loggerFactory?.CreateLogger("Cat.Inbox.EFCore");
    }

    public InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        BeforeSave(eventData.Context);
        return result;
    }

    public ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        BeforeSave(eventData.Context);
        return new ValueTask<InterceptionResult<int>>(result);
    }

    public int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        AfterSave(eventData.Context, succeeded: true);
        return result;
    }

    public ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        AfterSave(eventData.Context, succeeded: true);
        return new ValueTask<int>(result);
    }

    public void SaveChangesFailed(DbContextErrorEventData eventData) => AfterSave(eventData.Context, succeeded: false);

    public Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        AfterSave(eventData.Context, succeeded: false);
        return Task.CompletedTask;
    }

    public void SaveChangesCanceled(DbContextEventData eventData) => AfterSave(eventData.Context, succeeded: false);

    public Task SaveChangesCanceledAsync(DbContextEventData eventData, CancellationToken cancellationToken = default)
    {
        AfterSave(eventData.Context, succeeded: false);
        return Task.CompletedTask;
    }

    public void TransactionCommitted(DbTransaction transaction, TransactionEndEventData eventData) => InboxPendingMark.Current?.Committed(eventData.TransactionId);

    public Task TransactionCommittedAsync(DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        InboxPendingMark.Current?.Committed(eventData.TransactionId);
        return Task.CompletedTask;
    }

    public void TransactionRolledBack(DbTransaction transaction, TransactionEndEventData eventData) => InboxPendingMark.Current?.RolledBack(eventData.TransactionId);

    public Task TransactionRolledBackAsync(DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        InboxPendingMark.Current?.RolledBack(eventData.TransactionId);
        return Task.CompletedTask;
    }

    private void BeforeSave(DbContext? context)
    {
        var mark = InboxPendingMark.Current;
        if (context is not TDbContext || mark == null || mark.ContextType != typeof(TDbContext))
        {
            return;
        }

        // A second interceptor on the same context, when the line of OnConfiguring and AddCatInboxEfCore both add one.
        if (mark.IsCarriedBy(context))
        {
            return;
        }

        var tracked = context.ChangeTracker.Entries<CatInboxMessage>().FirstOrDefault(entry => entry.Entity.MessageId == mark.MessageId);
        var transactionId = context.Database.CurrentTransaction?.TransactionId;

        switch (mark.State)
        {
            case InboxMarkState.Pending:
                StartCarry(context, mark, tracked, transactionId);
                return;
            case InboxMarkState.AwaitingCommit:
            case InboxMarkState.Saved:
                AfterTheMark(context, mark, tracked, transactionId);
                return;
            default:
                return;
        }
    }

    private void StartCarry(DbContext context, InboxPendingMark mark, EntityEntry<CatInboxMessage>? tracked, Guid? transactionId)
    {
        if (CatInboxHold.IsOpen || System.Transactions.Transaction.Current != null)
        {
            HoldBack(context, tracked);
            return;
        }

        if (tracked != null)
        {
            // The context of the receiver or the endpoint commits the mark with its own row. A row that is not a mark, such as the claim, is skipped.
            if (tracked.State == EntityState.Modified && tracked.Entity.ClaimExpiresAt == null)
            {
                mark.TryStartCarry(context, transactionId);
            }

            return;
        }

        if (!mark.TryStartCarry(context, transactionId))
        {
            return;
        }

        // A stub of the row: the token of the claim is the original value, so the update only lands on a row that this copy still holds.
        var stub = new CatInboxMessage
        {
            MessageId = mark.MessageId,
            MessageType = mark.MessageType,
            ClaimedBy = mark.Token,
            ClaimExpiresAt = null,
            HandledAt = DateTimeOffset.UtcNow
        };
        var entry = context.Set<CatInboxMessage>().Attach(stub);
        entry.Property(row => row.ClaimExpiresAt).IsModified = true;
        entry.Property(row => row.HandledAt).IsModified = true;
        _stubs.AddOrUpdate(context, entry);
    }

    private void AfterTheMark(DbContext context, InboxPendingMark mark, EntityEntry<CatInboxMessage>? tracked, Guid? transactionId)
    {
        // The mark is out, so the row of the receiver must not write it a second time.
        if (tracked is { State: EntityState.Modified })
        {
            tracked.State = EntityState.Detached;
        }

        if (CatInboxHold.IsOpen || mark.AwaitsCommitOf(transactionId) || !context.ChangeTracker.HasChanges())
        {
            return;
        }

        _logger?.LogWarning(
            "The handling of {MessageType} {MessageId} saves again after the save that carried the mark of the inbox. A crash between the two saves loses the later work, because a repeat is skipped. Save the work once, or in one transaction.",
            mark.MessageType, mark.MessageId);
    }

    private void HoldBack(DbContext context, EntityEntry<CatInboxMessage>? tracked)
    {
        if (tracked is not { State: EntityState.Modified } || tracked.Entity.ClaimExpiresAt != null)
        {
            return;
        }

        // Unchanged puts the original values back, so the time of the mark is kept to set it again after the save.
        var handledAt = tracked.Entity.HandledAt;
        tracked.State = EntityState.Unchanged;
        _heldBack.AddOrUpdate(context, new HeldBackRow(tracked, handledAt));
    }

    private void AfterSave(DbContext? context, bool succeeded)
    {
        if (context is not TDbContext)
        {
            return;
        }

        RestoreHeldBack(context);

        var mark = InboxPendingMark.Current;
        if (mark == null || !mark.IsCarriedBy(context))
        {
            return;
        }

        if (succeeded)
        {
            mark.CarrySucceeded(context);
        }
        else
        {
            mark.CarryFailed(context);
        }

        // The stub was only for this save. The row of the receiver stays tracked, so the store can see it.
        if (_stubs.TryGetValue(context, out var stub))
        {
            _stubs.Remove(context);
            stub.State = EntityState.Detached;
        }
    }

    private void RestoreHeldBack(DbContext context)
    {
        if (!_heldBack.TryGetValue(context, out var held))
        {
            return;
        }

        _heldBack.Remove(context);
        var entry = held.Entry;
        if (entry.State == EntityState.Unchanged)
        {
            entry.Entity.ClaimExpiresAt = null;
            entry.Entity.HandledAt = held.HandledAt;
            entry.Property(row => row.ClaimExpiresAt).IsModified = true;
            entry.Property(row => row.HandledAt).IsModified = true;
        }
    }

    private sealed record HeldBackRow(EntityEntry<CatInboxMessage> Entry, DateTimeOffset HandledAt);
}

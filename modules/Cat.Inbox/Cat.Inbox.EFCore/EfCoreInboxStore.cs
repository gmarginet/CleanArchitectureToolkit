using Cat.Inbox.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Cat.Inbox.EFCore;

/// <summary>
/// <see cref="ICatInboxStore"/> on a <c>DbContext</c> of the service.
/// </summary>
/// <typeparam name="TDbContext">The context that holds the inbox table, see <see cref="ModelBuilderExtensions.AddCatInbox"/>.</typeparam>
internal sealed class EfCoreInboxStore<TDbContext> : ICatInboxStore
    where TDbContext : DbContext
{
    /// <summary>
    /// The most rows that one statement of the cleanup deletes. It stays far under the 5000 locks where SQL Server locks the whole table.
    /// </summary>
    internal const int DeleteChunkSize = 1000;

    // A time long gone. A released claim gets it, so a retry can take the claim at once and the take over can tell it apart.
    internal static readonly DateTimeOffset ReleasedAt = new(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);

    // The expiry of a claim that never runs out by time, such as one of the receiver. The bus tells the receiver when to take over.
    internal static readonly DateTimeOffset NoExpiry = new(9999, 12, 31, 0, 0, 0, TimeSpan.Zero);

    private readonly TDbContext _dbContext;

    // The mark of the handling that this store claimed for, or null.
    private InboxPendingMark? _mark;

    /// <summary>
    /// Creates the store.
    /// </summary>
    /// <param name="dbContext">The context of the current scope. The handler uses the same one.</param>
    public EfCoreInboxStore(TDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    private DbSet<CatInboxMessage> Messages => _dbContext.Set<CatInboxMessage>();

    /// <inheritdoc />
    public Task<bool> ExistsAsync(string messageId, CancellationToken cancellationToken = default)
    {
        return Messages.AsNoTracking().AnyAsync(row => row.MessageId == messageId && row.ClaimExpiresAt == null, cancellationToken);
    }

    /// <inheritdoc />
    public void Add(string messageId, string messageType)
    {
        Messages.Add(new CatInboxMessage
        {
            MessageId = messageId,
            MessageType = messageType,
            HandledAt = DateTimeOffset.UtcNow
        });
    }

    /// <inheritdoc />
    public async Task<CatInboxClaimResult> ClaimAsync(string messageId, string messageType, string holder, TimeSpan? claimDuration,
        CancellationToken cancellationToken = default)
    {
        ThrowWhenOtherChangesArePending(messageId);

        var now = DateTimeOffset.UtcNow;
        var row = new CatInboxMessage
        {
            MessageId = messageId,
            MessageType = messageType,
            HandledAt = now,
            ClaimedBy = holder,
            ClaimExpiresAt = ExpiryOf(now, claimDuration)
        };

        Messages.Add(row);
        try
        {
            // The row stays tracked after the save, so MarkHandled can change it and the save of the handler commits the mark.
            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return CatInboxClaimResult.Claimed;
        }
        catch (DbUpdateException)
        {
            _dbContext.Entry(row).State = EntityState.Detached;

            // Only a row that exists afterwards means that another copy got there first. Any other error, such as a short
            // database error, fails the handling, so it is retried and never answered as a repeat.
            var existing = await Messages.AsNoTracking()
                .Where(message => message.MessageId == messageId)
                .Select(message => new { message.ClaimExpiresAt })
                .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);
            if (existing == null)
            {
                throw;
            }

            if (existing.ClaimExpiresAt == null)
            {
                return CatInboxClaimResult.Handled;
            }

            return existing.ClaimExpiresAt == ReleasedAt ? CatInboxClaimResult.Released : CatInboxClaimResult.Held;
        }
        catch
        {
            _dbContext.Entry(row).State = EntityState.Detached;
            throw;
        }
    }

    private void ThrowWhenOtherChangesArePending(string messageId)
    {
        var pending = _dbContext.ChangeTracker.Entries()
            .Where(entry => entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(entry => $"{entry.Metadata.DisplayName()} ({entry.State})")
            .Distinct()
            .ToList();
        if (pending.Count == 0)
        {
            return;
        }

        throw new InvalidOperationException(
            $"The inbox cannot claim the message {messageId}, because the context holds changes that are not saved: {string.Join(", ", pending)}. " +
            "The save of the claim would write them before the work runs. Save them first, or put the inbox filter earlier.");
    }

    private static DateTimeOffset ExpiryOf(DateTimeOffset now, TimeSpan? claimDuration) =>
        claimDuration == null ? NoExpiry : now + claimDuration.Value;

    /// <inheritdoc />
    public async Task<CatInboxTakeOverResult> TakeOverAsync(string messageId, string holder, TimeSpan? claimDuration, CatInboxTakeOverRule rule,
        CancellationToken cancellationToken = default)
    {
        DetachTracked(messageId);
        var now = DateTimeOffset.UtcNow;
        var expiry = ExpiryOf(now, claimDuration);

        // One update per kind, so only one copy gets an affected row, and the result tells a retry apart from a take over.
        var retried = await Messages
            .Where(row => row.MessageId == messageId && row.ClaimExpiresAt == ReleasedAt)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(row => row.ClaimedBy, holder)
                .SetProperty(row => row.ClaimExpiresAt, expiry)
                .SetProperty(row => row.HandledAt, now), cancellationToken).ConfigureAwait(false);
        if (retried > 0)
        {
            return await TrackAsync(messageId, holder, CatInboxTakeOverResult.Retried, cancellationToken).ConfigureAwait(false);
        }

        var taken = rule switch
        {
            CatInboxTakeOverRule.ReleasedOrExpired => await TakeOverExpiredAsync(messageId, holder, claimDuration, now, cancellationToken)
                .ConfigureAwait(false),
            CatInboxTakeOverRule.Always => await Messages
                .Where(row => row.MessageId == messageId && row.ClaimExpiresAt != null)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(row => row.ClaimedBy, holder)
                    .SetProperty(row => row.ClaimExpiresAt, expiry)
                    .SetProperty(row => row.HandledAt, now), cancellationToken).ConfigureAwait(false),
            _ => 0
        };

        return taken > 0
            ? await TrackAsync(messageId, holder, CatInboxTakeOverResult.TakenOver, cancellationToken).ConfigureAwait(false)
            : CatInboxTakeOverResult.None;
    }

    private async Task<int> TakeOverExpiredAsync(string messageId, string holder, TimeSpan? claimDuration, DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        // A look with the clock of this instance first, so a claim that clearly still runs costs no compare in the database.
        // SQLite cannot compare a DateTimeOffset, so a test on SQLite still gets a busy claim.
        var expiresAt = await Messages.AsNoTracking()
            .Where(row => row.MessageId == messageId)
            .Select(row => row.ClaimExpiresAt)
            .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        if (expiresAt == null || expiresAt > now)
        {
            return 0;
        }

        // The clock of the database decides, so instances whose clocks drift apart cannot both take the claim.
        var expired = Messages.Where(row => row.MessageId == messageId && row.ClaimExpiresAt != null && row.ClaimExpiresAt < DateTimeOffset.UtcNow);
        if (claimDuration == null)
        {
            return await expired.ExecuteUpdateAsync(setters => setters
                .SetProperty(row => row.ClaimedBy, holder)
                .SetProperty(row => row.ClaimExpiresAt, NoExpiry)
                .SetProperty(row => row.HandledAt, now), cancellationToken).ConfigureAwait(false);
        }

        var seconds = claimDuration.Value.TotalSeconds;
        return await expired.ExecuteUpdateAsync(setters => setters
            .SetProperty(row => row.ClaimedBy, holder)
            .SetProperty(row => row.ClaimExpiresAt, row => (DateTimeOffset?)DateTimeOffset.UtcNow.AddSeconds(seconds))
            .SetProperty(row => row.HandledAt, now), cancellationToken).ConfigureAwait(false);
    }

    private async Task<CatInboxTakeOverResult> TrackAsync(string messageId, string holder, CatInboxTakeOverResult result,
        CancellationToken cancellationToken)
    {
        // Tracked, so MarkHandled can change it. The token of the loaded row is the one the save of the mark checks.
        var row = await Messages.FirstOrDefaultAsync(message => message.MessageId == messageId, cancellationToken).ConfigureAwait(false);
        if (row?.ClaimedBy == holder)
        {
            return result;
        }

        // Another copy took the claim over right after this one.
        if (row != null)
        {
            _dbContext.Entry(row).State = EntityState.Detached;
        }

        return CatInboxTakeOverResult.None;
    }

    /// <inheritdoc />
    public void MarkHandled(string messageId)
    {
        var entry = _dbContext.ChangeTracker.Entries<CatInboxMessage>().FirstOrDefault(tracked => tracked.Entity.MessageId == messageId)
                    ?? throw new InvalidOperationException(
                        $"The inbox holds no claim for the message {messageId} in this scope. Claim it with ClaimAsync or TakeOverAsync first.");

        entry.Entity.ClaimExpiresAt = null;
        entry.Entity.HandledAt = DateTimeOffset.UtcNow;

        // The mark follows the work: the interceptor adds it to the first save of the handling, in any scope.
        var slot = CatInboxHandling.Current;
        if (slot is { Mark: null })
        {
            _mark = new InboxPendingMark(slot, typeof(TDbContext), messageId, entry.Entity.MessageType,
                entry.Property(row => row.ClaimedBy).OriginalValue);
            slot.Mark = _mark;
        }
    }

    /// <inheritdoc />
    public async Task ReleaseAsync(string messageId, string holder, CancellationToken cancellationToken = default)
    {
        // The mark must not reach the database with a later save.
        _mark?.Close();
        DetachTracked(messageId);

        await Messages
            .Where(row => row.MessageId == messageId && row.ClaimedBy == holder)
            .ExecuteUpdateAsync(setters => setters.SetProperty(row => row.ClaimExpiresAt, ReleasedAt), cancellationToken).ConfigureAwait(false);
    }

    private void DetachTracked(string messageId)
    {
        foreach (var entry in _dbContext.ChangeTracker.Entries<CatInboxMessage>().Where(tracked => tracked.Entity.MessageId == messageId).ToList())
        {
            entry.State = EntityState.Detached;
        }
    }

    /// <inheritdoc />
    public async Task<bool> SavePendingAsync(CancellationToken cancellationToken = default)
    {
        // Closed first, so the save below neither carries the mark again nor counts as a second save of the work.
        var mark = _mark;
        if (mark != null)
        {
            if (mark.Close() == InboxMarkState.Saved)
            {
                // The mark went out with the work. Other changes of this context, such as an outbox row of a handler that publishes, still need a save.
                DetachTracked(mark.MessageId);
                if (_dbContext.ChangeTracker.HasChanges())
                {
                    await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                }

                return false;
            }

            // No save kept the mark. A transaction that rolled back can leave the row tracked as saved, or detached, so the mark is set again here.
            PutMarkInTheContext(mark);
            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }

        var pending = _dbContext.ChangeTracker.Entries<CatInboxMessage>()
            .Any(entry => entry.State is EntityState.Added or EntityState.Modified);
        if (!pending)
        {
            return false;
        }

        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    private void PutMarkInTheContext(InboxPendingMark mark)
    {
        var entry = _dbContext.ChangeTracker.Entries<CatInboxMessage>().FirstOrDefault(tracked => tracked.Entity.MessageId == mark.MessageId)
                    ?? Messages.Attach(new CatInboxMessage { MessageId = mark.MessageId, MessageType = mark.MessageType, ClaimedBy = mark.Token });

        // The token of the claim stays the original value, so the save still fails when another copy took the claim over.
        entry.Property(row => row.ClaimedBy).OriginalValue = mark.Token;
        entry.Entity.ClaimExpiresAt = null;
        entry.Entity.HandledAt = DateTimeOffset.UtcNow;
        entry.Property(row => row.ClaimExpiresAt).IsModified = true;
        entry.Property(row => row.HandledAt).IsModified = true;
    }

    /// <inheritdoc />
    public async Task<int> DeleteOlderThanAsync(DateTimeOffset handledBefore, CancellationToken cancellationToken = default)
    {
        // Npgsql only writes a DateTimeOffset with offset 0 to a timestamp with time zone.
        var limit = handledBefore.ToUniversalTime();
        var rows = Messages.Where(row => row.HandledAt < limit).OrderBy(row => row.HandledAt);

        // One DELETE of every old row can run past the command timeout on a big table, and on SQL Server lock the whole table.
        // Small batches each end quickly and commit on their own, so a cleanup that stops halfway keeps its progress.
        var total = 0;
        while (true)
        {
            var deleted = await rows.Take(DeleteChunkSize).ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
            total += deleted;
            if (deleted < DeleteChunkSize)
            {
                return total;
            }
        }
    }
}

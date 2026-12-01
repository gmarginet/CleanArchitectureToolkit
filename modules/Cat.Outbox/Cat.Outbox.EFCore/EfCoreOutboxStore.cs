using Cat.Outbox.Abstractions;
using System.Text.Json;
using Cat.Messaging.Abstractions;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace Cat.Outbox.EFCore;

/// <summary>
/// <see cref="ICatOutboxStore"/> on a <c>DbContext</c> of the service.
/// </summary>
/// <typeparam name="TDbContext">The context that holds the outbox tables, see <see cref="ModelBuilderExtensions.AddCatOutbox"/>.</typeparam>
internal sealed class EfCoreOutboxStore<TDbContext> : ICatOutboxStore
    where TDbContext : DbContext
{
    private const string DiagnosticIdProperty = "Diagnostic-Id";

    // A time long gone. A released lease gets it, so any sender can take the lease at once.
    private static readonly DateTimeOffset ReleasedAt = new(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private readonly TDbContext _dbContext;

    /// <summary>
    /// Creates the store.
    /// </summary>
    /// <param name="dbContext">The context of the current scope. The command handler uses the same one.</param>
    public EfCoreOutboxStore(TDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    private DbSet<CatOutboxMessage> Messages => _dbContext.Set<CatOutboxMessage>();

    /// <inheritdoc />
    public Task AddAsync(CatOutgoingMessage message, CancellationToken cancellationToken = default)
    {
        Messages.Add(new CatOutboxMessage
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTimeOffset.UtcNow,
            EntityName = message.EntityName,
            Kind = message.Kind,
            Body = message.Body,
            ContentType = message.ContentType,
            MessageId = message.MessageId,
            CorrelationId = message.CorrelationId,
            Subject = message.Subject,
            SessionId = message.SessionId,
            ScheduledAt = message.ScheduledAt,
            PropertiesJson = message.Properties.Count == 0 ? null : JsonSerializer.Serialize(message.Properties),
            TraceParent = CurrentTraceParent()
        });

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CatOutboxItem>> GetPendingAsync(int maxCount, CatOutboxOrderScope orderScope, DateTimeOffset now,
        CancellationToken cancellationToken = default)
    {
        var utcNow = now.ToUniversalTime();
        var all = Messages;
        var query = all.AsNoTracking()
            .Where(row => row.SentAt == null && row.FailedAt == null && (row.NextAttemptAt == null || row.NextAttemptAt <= utcNow));

        // A row waits when an older pending row of the same key failed before. Only the first row of a blocked key comes back,
        // so a blocked key takes one place in the batch and the other keys still fill it.
        query = orderScope switch
        {
            CatOutboxOrderScope.Global => query.Where(row => !all.Any(older =>
                older.SentAt == null && older.FailedAt == null && older.AttemptCount > 0 && older.CreatedAt < row.CreatedAt)),
            CatOutboxOrderScope.PerEntitySession => query.Where(row => !all.Any(older =>
                older.SentAt == null && older.FailedAt == null && older.AttemptCount > 0 && older.CreatedAt < row.CreatedAt &&
                older.EntityName == row.EntityName && older.SessionId == row.SessionId)),
            _ => query
        };

        var rows = await query
            .OrderBy(row => row.CreatedAt)
            .Take(maxCount)
            .ToListAsync(cancellationToken);

        return rows.Select(ToItem).ToList();
    }

    private static CatOutboxItem ToItem(CatOutboxMessage row)
    {
        var item = new CatOutboxItem
        {
            Id = row.Id,
            AttemptCount = row.AttemptCount,
            Message = new CatOutgoingMessage
            {
                EntityName = row.EntityName,
                Kind = row.Kind,
                Body = row.Body,
                ContentType = row.ContentType,
                MessageId = row.MessageId,
                CorrelationId = row.CorrelationId,
                Subject = row.Subject,
                SessionId = row.SessionId,
                ScheduledAt = row.ScheduledAt
            }
        };

        try
        {
            item.Message.Properties = ReadProperties(row);
        }
        catch (Exception exception)
        {
            item.ReadError = Cut(exception.GetType().FullName + ": " + exception.Message);
        }

        return item;
    }

    private static Dictionary<string, string> ReadProperties(CatOutboxMessage row)
    {
        var properties = row.PropertiesJson is null
            ? new Dictionary<string, string>()
            : JsonSerializer.Deserialize<Dictionary<string, string>>(row.PropertiesJson)
              ?? new Dictionary<string, string>();

        if (row.TraceParent is not null && !properties.ContainsKey(DiagnosticIdProperty))
        {
            properties[DiagnosticIdProperty] = row.TraceParent;
        }

        return properties;
    }

    private static string? CurrentTraceParent()
    {
        var activity = Activity.Current;
        return activity is { IdFormat: ActivityIdFormat.W3C } ? activity.Id : null;
    }

    private static string Cut(string error) =>
        error.Length <= CatOutboxFailedItem.LastErrorMaxLength ? error : error[..CatOutboxFailedItem.LastErrorMaxLength];

    /// <inheritdoc />
    public async Task MarkSentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await Messages
            .Where(row => row.Id == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(row => row.SentAt, DateTimeOffset.UtcNow), cancellationToken);
    }

    /// <inheritdoc />
    public async Task RecordFailedAttemptAsync(Guid id, string error, DateTimeOffset nextAttemptAt, CancellationToken cancellationToken = default)
    {
        var lastError = Cut(error);
        var next = nextAttemptAt.ToUniversalTime();
        await Messages
            .Where(row => row.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(row => row.AttemptCount, row => row.AttemptCount + 1)
                .SetProperty(row => row.LastError, lastError)
                .SetProperty(row => row.NextAttemptAt, next), cancellationToken);
    }

    /// <inheritdoc />
    public async Task MarkFailedAsync(Guid id, string error, DateTimeOffset failedAt, CancellationToken cancellationToken = default)
    {
        var lastError = Cut(error);
        var failed = failedAt.ToUniversalTime();
        await Messages
            .Where(row => row.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(row => row.AttemptCount, row => row.AttemptCount + 1)
                .SetProperty(row => row.LastError, lastError)
                .SetProperty(row => row.FailedAt, failed)
                .SetProperty(row => row.NextAttemptAt, (DateTimeOffset?)null), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CatOutboxFailedItem>> GetFailedAsync(int maxCount, CancellationToken cancellationToken = default)
    {
        return await Messages.AsNoTracking()
            .Where(row => row.FailedAt != null)
            .OrderBy(row => row.FailedAt)
            .Take(maxCount)
            .Select(row => new CatOutboxFailedItem
            {
                Id = row.Id,
                MessageId = row.MessageId,
                EntityName = row.EntityName,
                Subject = row.Subject,
                SessionId = row.SessionId,
                CreatedAt = row.CreatedAt,
                FailedAt = row.FailedAt!.Value,
                AttemptCount = row.AttemptCount,
                LastError = row.LastError
            })
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> RetryFailedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await RetryAsync(Messages.Where(row => row.Id == id && row.FailedAt != null), cancellationToken) > 0;
    }

    /// <inheritdoc />
    public Task<int> RetryAllFailedAsync(CancellationToken cancellationToken = default)
    {
        return RetryAsync(Messages.Where(row => row.FailedAt != null), cancellationToken);
    }

    private static Task<int> RetryAsync(IQueryable<CatOutboxMessage> rows, CancellationToken cancellationToken)
    {
        return rows.ExecuteUpdateAsync(setters => setters
            .SetProperty(row => row.FailedAt, (DateTimeOffset?)null)
            .SetProperty(row => row.AttemptCount, 0)
            .SetProperty(row => row.NextAttemptAt, (DateTimeOffset?)null), cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> DeleteOlderThanAsync(DateTimeOffset sentBefore, CancellationToken cancellationToken = default)
    {
        var limit = sentBefore.ToUniversalTime();
        return Messages.Where(row => row.SentAt < limit).ExecuteDeleteAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> DeleteFailedOlderThanAsync(DateTimeOffset failedBefore, CancellationToken cancellationToken = default)
    {
        var limit = failedBefore.ToUniversalTime();
        return Messages.Where(row => row.FailedAt < limit).ExecuteDeleteAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> TryAcquireLeaseAsync(string holder, TimeSpan duration, CancellationToken cancellationToken = default)
    {
        var leases = _dbContext.Set<CatOutboxLease>();
        var seconds = duration.TotalSeconds;

        // The clock of the database decides when a lease runs out, so instances whose clocks drift apart cannot both hold it.
        var updated = await leases
            .Where(lease => lease.Name == CatOutboxLease.SenderLeaseName &&
                            (lease.Holder == holder || lease.ExpiresAt < DateTimeOffset.UtcNow))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(lease => lease.Holder, holder)
                .SetProperty(lease => lease.ExpiresAt, lease => DateTimeOffset.UtcNow.AddSeconds(seconds)), cancellationToken);
        if (updated > 0)
        {
            return true;
        }

        if (await leases.AsNoTracking().AnyAsync(lease => lease.Name == CatOutboxLease.SenderLeaseName, cancellationToken))
        {
            return false;
        }

        // The first round ever: the row does not exist yet. The primary key lets only one instance insert it.
        var row = new CatOutboxLease { Name = CatOutboxLease.SenderLeaseName, Holder = holder, ExpiresAt = DateTimeOffset.UtcNow + duration };
        leases.Add(row);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            return false;
        }
        finally
        {
            _dbContext.Entry(row).State = EntityState.Detached;
        }
    }

    /// <inheritdoc />
    public async Task ReleaseLeaseAsync(string holder, CancellationToken cancellationToken = default)
    {
        await _dbContext.Set<CatOutboxLease>()
            .Where(lease => lease.Name == CatOutboxLease.SenderLeaseName && lease.Holder == holder)
            .ExecuteUpdateAsync(setters => setters.SetProperty(lease => lease.ExpiresAt, ReleasedAt), cancellationToken);
    }
}

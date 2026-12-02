using Cat.Sagas.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Cat.Sagas.EFCore;

/// <summary>
/// <see cref="ICatSagaStore"/> on a <c>DbContext</c> of the service. Every call saves at once with <c>SaveChangesAsync</c>,
/// so other pending changes of the context are saved with it. The new wait ids of an instance go into <c>CatSagaWaits</c> in the same save.
/// </summary>
/// <typeparam name="TDbContext">The context that holds the saga tables, see <see cref="ModelBuilderExtensions.AddCatSagas"/>.</typeparam>
internal sealed class EfCoreSagaStore<TDbContext> : ICatSagaStore, ICatSagaMaintenanceStore
    where TDbContext : DbContext
{
    /// <summary>
    /// The most instances that one statement of the cleanup deletes. It stays far under the 5000 locks where SQL Server locks the whole table.
    /// </summary>
    internal const int DeleteChunkSize = 1000;

    private readonly TDbContext _dbContext;

    /// <summary>
    /// Creates the store.
    /// </summary>
    /// <param name="dbContext">The context of the current scope.</param>
    public EfCoreSagaStore(TDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    private DbSet<CatSagaInstance> Instances => _dbContext.Set<CatSagaInstance>();

    private DbSet<CatSagaWaitRow> Waits => _dbContext.Set<CatSagaWaitRow>();

    /// <inheritdoc />
    public Task<CatSagaInstance?> FindAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Instances.AsNoTracking().FirstOrDefaultAsync(row => row.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<CatSagaInstance?> FindByWaitAsync(Guid waitId, CancellationToken cancellationToken = default)
    {
        var waits = Waits;
        return Instances.AsNoTracking()
            .Where(row => waits.Any(wait => wait.WaitId == waitId && wait.InstanceId == row.Id))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task AddAsync(CatSagaInstance instance, CancellationToken cancellationToken = default)
    {
        instance.Version = 1;
        var entry = Instances.Add(instance);
        var waitRows = AddWaitRows(instance);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            entry.State = EntityState.Detached;
            Detach(waitRows);
            instance.Version = 0;

            if (await Instances.AsNoTracking().AnyAsync(row => row.Id == instance.Id, cancellationToken))
            {
                throw new CatSagaConcurrencyException(instance.Id);
            }

            throw;
        }

        entry.State = EntityState.Detached;
        Detach(waitRows);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(CatSagaInstance instance, CancellationToken cancellationToken = default)
    {
        var loadedVersion = instance.Version;
        instance.Version = loadedVersion + 1;

        var entry = Instances.Attach(instance);
        entry.State = EntityState.Modified;
        entry.Property(row => row.Version).OriginalValue = loadedVersion;
        var waitRows = AddWaitRows(instance);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            entry.State = EntityState.Detached;
            Detach(waitRows);
            instance.Version = loadedVersion;
            throw new CatSagaConcurrencyException(instance.Id);
        }

        entry.State = EntityState.Detached;
        Detach(waitRows);
    }

    /// <inheritdoc />
    public async Task<int> DeleteFinishedOlderThanAsync(DateTimeOffset finishedBefore, CancellationToken cancellationToken = default)
    {
        // Npgsql only writes a DateTimeOffset with offset 0 to a timestamp with time zone.
        var limit = finishedBefore.ToUniversalTime();
        var rows = Instances
            .Where(row => (row.Status == CatSagaStatus.Completed || row.Status == CatSagaStatus.Failed) && row.UpdatedAt < limit)
            .OrderBy(row => row.UpdatedAt);

        // One DELETE of every old row can run past the command timeout on a big table, and on SQL Server lock the whole table.
        // Small batches each end quickly and commit on their own, so a cleanup that stops halfway keeps its progress.
        // The foreign key of CatSagaWaits cascades, so the database deletes the wait rows of an instance with it.
        var total = 0;
        while (true)
        {
            var deleted = await rows.Take(DeleteChunkSize).ExecuteDeleteAsync(cancellationToken);
            total += deleted;
            if (deleted < DeleteChunkSize)
            {
                return total;
            }
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CatSagaWaitingItem>> GetWaitingAsync(DateTimeOffset olderThan, int maxCount, int skip = 0,
        CancellationToken cancellationToken = default)
    {
        var limit = olderThan.ToUniversalTime();
        return await Instances.AsNoTracking()
            .Where(row => row.Status == CatSagaStatus.Waiting && row.UpdatedAt < limit)
            .OrderBy(row => row.UpdatedAt)
            .ThenBy(row => row.Id)
            .Skip(skip)
            .Take(maxCount)
            .Select(row => new CatSagaWaitingItem
            {
                Id = row.Id,
                WorkflowType = row.WorkflowType,
                WorkflowVersion = row.WorkflowVersion,
                Waits = row.Waits,
                CreatedAt = row.CreatedAt,
                UpdatedAt = row.UpdatedAt
            })
            .ToListAsync(cancellationToken);
    }

    private List<CatSagaWaitRow> AddWaitRows(CatSagaInstance instance)
    {
        var rows = instance.NewWaitIds.Select(waitId => new CatSagaWaitRow { WaitId = waitId, InstanceId = instance.Id }).ToList();
        Waits.AddRange(rows);
        return rows;
    }

    private void Detach(List<CatSagaWaitRow> rows)
    {
        foreach (var row in rows)
        {
            _dbContext.Entry(row).State = EntityState.Detached;
        }
    }
}

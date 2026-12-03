using Cat.Scheduling.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Scheduling.EFCore;

/// <summary>
/// <see cref="ICatJobClaimStore"/> and <see cref="ICatJobRunStore"/> on a <c>DbContext</c> of the service.
/// The unique key on the job name and the due time decides which instance gets the claim:
/// the instance whose insert succeeds runs the job. Every run holds a lease in <see cref="CatJobRun.LeaseUntil"/>,
/// which the running instance renews, so a run whose instance died frees the job once its lease runs out.
/// </summary>
/// <typeparam name="TDbContext">The context that holds the job run table, see <see cref="ModelBuilderExtensions.AddCatScheduling"/>.</typeparam>
internal sealed class EfCoreJobClaimStore<TDbContext> : ICatJobClaimStore, ICatJobRunStore
    where TDbContext : DbContext
{
    /// <summary>
    /// The number of rows one delete of the cleanup removes at most.
    /// </summary>
    internal const int DeleteChunkSize = 1000;

    /// <summary>
    /// The longest error code. The column <c>ErrorCode</c> holds 200 characters, so a longer code is cut.
    /// </summary>
    internal const int MaxErrorCodeLength = 200;

    private readonly IServiceScopeFactory _scopeFactory;

    /// <summary>
    /// Creates the store.
    /// </summary>
    /// <param name="scopeFactory">Opens a scope for every call. The scheduler is a singleton and the context is scoped.</param>
    public EfCoreJobClaimStore(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    /// <inheritdoc />
    public async Task<CatJobClaimResult> TryClaimAsync(string jobName, DateTimeOffset dueTime, DateTimeOffset now, bool allowOverlap,
        TimeSpan deadAfter, CancellationToken cancellationToken = default)
    {
        var due = dueTime.UtcDateTime;
        var started = now.UtcDateTime;

        using (var scope = _scopeFactory.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<TDbContext>();
            var runs = context.Set<CatJobRun>();

            // A run whose lease ran out without a renewal is dead. Mark it, so the history does not show it as busy.
            // It runs in every claim, also when the job allows overlap, because then the claim skips the busy check.
            await runs
                .Where(row => row.JobName == jobName && row.Status == CatJobRunStatus.Running && (row.LeaseUntil == null || row.LeaseUntil < started))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(row => row.Status, CatJobRunStatus.Failed)
                    .SetProperty(row => row.ErrorCode, CatJobRunResult.AbandonedErrorCode), cancellationToken)
                .ConfigureAwait(false);

            if (await runs.AsNoTracking().AnyAsync(row => row.JobName == jobName && row.DueTime == due, cancellationToken).ConfigureAwait(false))
            {
                return CatJobClaimResult.TakenByOther();
            }

            if (!allowOverlap)
            {
                var busy = await runs.AsNoTracking()
                    .AnyAsync(row => row.JobName == jobName && row.Status == CatJobRunStatus.Running && row.LeaseUntil >= started, cancellationToken)
                    .ConfigureAwait(false);
                if (busy)
                {
                    return CatJobClaimResult.Busy();
                }
            }

            runs.Add(new CatJobRun
            {
                JobName = jobName,
                DueTime = due,
                Status = CatJobRunStatus.Running,
                StartedAt = started,
                LeaseUntil = (now + deadAfter).UtcDateTime
            });
            try
            {
                await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (DbUpdateException)
            {
                // Another instance inserted the row between the check and the insert. The unique key stopped this one.
                // The code asks the database again, so it does not depend on one database provider for the error number.
                if (await ExistsAsync(jobName, due, cancellationToken).ConfigureAwait(false))
                {
                    return CatJobClaimResult.TakenByOther();
                }

                throw;
            }
        }

        return CatJobClaimResult.Claimed(new CatJobClaim(jobName, dueTime, now));
    }

    /// <inheritdoc />
    public async Task CompleteAsync(CatJobClaim claim, CatJobRunResult result, DateTimeOffset finishedAt, CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TDbContext>();

        var due = claim.DueTime.UtcDateTime;
        var row = await context.Set<CatJobRun>().FirstOrDefaultAsync(candidate => candidate.JobName == claim.JobName && candidate.DueTime == due, cancellationToken)
            .ConfigureAwait(false);
        if (row == null)
        {
            return;
        }

        // A longer code would make every save fail and leave the row running.
        var errorCode = result.ErrorCode;
        if (errorCode != null && errorCode.Length > MaxErrorCodeLength)
        {
            errorCode = errorCode.Substring(0, MaxErrorCodeLength);
        }

        row.Status = result.Status;
        row.ErrorCode = errorCode;
        row.Attempts = result.Attempts;
        row.FinishedAt = finishedAt.UtcDateTime;
        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<DateTimeOffset?> GetLastDueTimeAsync(string jobName, CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TDbContext>();

        var last = await context.Set<CatJobRun>().AsNoTracking()
            .Where(row => row.JobName == jobName)
            .OrderByDescending(row => row.DueTime)
            .Select(row => (DateTime?)row.DueTime)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        return last.HasValue ? new DateTimeOffset(DateTime.SpecifyKind(last.Value, DateTimeKind.Utc)) : null;
    }

    /// <inheritdoc />
    public async Task<bool> RenewLeaseAsync(CatJobClaim claim, DateTimeOffset leaseUntil, CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TDbContext>();

        var due = claim.DueTime.UtcDateTime;
        var until = leaseUntil.UtcDateTime;
        var updated = await context.Set<CatJobRun>()
            .Where(row => row.JobName == claim.JobName && row.DueTime == due && row.Status == CatJobRunStatus.Running)
            .ExecuteUpdateAsync(setters => setters.SetProperty(row => row.LeaseUntil, until), cancellationToken)
            .ConfigureAwait(false);
        return updated > 0;
    }

    /// <inheritdoc />
    public async Task<int> DeleteOlderThanAsync(DateTimeOffset dueBefore, CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TDbContext>();

        var limit = dueBefore.UtcDateTime;
        var runs = context.Set<CatJobRun>();

        // The last row of a job stays, because the scheduler reads its due time to find a missed run.
        var old = runs
            .Where(row => row.DueTime < limit && runs.Any(later => later.JobName == row.JobName && later.DueTime > row.DueTime))
            .OrderBy(row => row.DueTime);

        // One DELETE of every old row can run past the command timeout on a big table and roll back, every run again.
        // Small chunks each end quickly, and they block the claims of the scheduler only for a moment.
        var total = 0;
        while (true)
        {
            var deleted = await old.Take(DeleteChunkSize).ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
            total += deleted;
            if (deleted < DeleteChunkSize)
            {
                return total;
            }
        }
    }

    private async Task<bool> ExistsAsync(string jobName, DateTime due, CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TDbContext>();
        return await context.Set<CatJobRun>().AsNoTracking()
            .AnyAsync(row => row.JobName == jobName && row.DueTime == due, cancellationToken)
            .ConfigureAwait(false);
    }
}

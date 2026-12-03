using System;
using System.Threading;
using System.Threading.Tasks;

namespace Cat.Scheduling.Abstractions;

/// <summary>
/// The calls of a claim store that keeps a lease on every run and a history of the runs: the renewal of the lease and the cleanup.
/// It sits next to <see cref="ICatJobClaimStore"/>, so a store of your own keeps working without it.
/// The EF Core store of <c>Cat.Scheduling.EFCore</c> implements it. The store in memory does not need it, because a run
/// and that store always stop together.
/// A store that implements it also changes what <see cref="ICatJobClaimStore.TryClaimAsync"/> does:
/// <list type="bullet">
/// <item><description>A new run gets a lease until the time of the claim plus <c>deadAfter</c>.</description></item>
/// <item><description>A run is busy while it is running and its lease has not run out, whatever its start.</description></item>
/// <item><description>Every claim of a job first marks the running runs of that job whose lease ran out as failed, with the error code
/// <see cref="CatJobRunResult.AbandonedErrorCode"/>. It does so also when the job allows overlap.</description></item>
/// </list>
/// </summary>
public interface ICatJobRunStore
{
    /// <summary>
    /// Moves the lease of a running run forward. The scheduler calls it every half of <see cref="CatJobOptions.DeadAfter"/>
    /// while the job works, so a long job does not count as dead.
    /// </summary>
    /// <param name="claim">The claim of the run.</param>
    /// <param name="leaseUntil">The new end of the lease.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns><c>true</c> when the run was still running and got the new lease, <c>false</c> when it no longer runs in the store,
    /// for example because another instance marked it as abandoned.</returns>
    Task<bool> RenewLeaseAsync(CatJobClaim claim, DateTimeOffset leaseUntil, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the runs with a due time before the given time, whatever their status, the oldest first, in batches.
    /// The last run of every job stays, because the scheduler reads it to find a missed run.
    /// It runs at once. Call it from a job of your own, so the table does not grow forever.
    /// </summary>
    /// <param name="dueBefore">The time limit. A run whose due time is before it is deleted. A time with any offset works.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of deleted runs.</returns>
    Task<int> DeleteOlderThanAsync(DateTimeOffset dueBefore, CancellationToken cancellationToken = default);
}

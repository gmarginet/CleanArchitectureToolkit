using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cat.Scheduling.Abstractions;

namespace Cat.Scheduling;

/// <summary>
/// <see cref="ICatJobClaimStore"/> in memory, for a service with one instance. It keeps per job only what the scheduler reads:
/// the last claimed due time and the runs that are still busy. A run is dropped when it ends, so the store does not grow.
/// The claims are gone after a restart, so a missed run cannot be found at startup.
/// A run and this store always stop together, so a run is busy until it ends and needs no lease.
/// </summary>
internal sealed class InMemoryJobClaimStore : ICatJobClaimStore
{
    private readonly object _lock = new object();
    private readonly Dictionary<string, JobState> _jobs = new Dictionary<string, JobState>(StringComparer.Ordinal);

    /// <inheritdoc />
    public Task<CatJobClaimResult> TryClaimAsync(string jobName, DateTimeOffset dueTime, DateTimeOffset now, bool allowOverlap,
        TimeSpan deadAfter, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            if (!_jobs.TryGetValue(jobName, out var job))
            {
                job = new JobState();
                _jobs[jobName] = job;
            }

            // The due times of one job only go forward, so a due time at or before the last one was claimed before.
            if (job.LastDueTime != null && dueTime <= job.LastDueTime)
            {
                return Task.FromResult(CatJobClaimResult.TakenByOther());
            }

            if (!allowOverlap && job.Busy.Count > 0)
            {
                return Task.FromResult(CatJobClaimResult.Busy());
            }

            job.LastDueTime = dueTime;
            job.Busy.Add(dueTime.UtcTicks);
            return Task.FromResult(CatJobClaimResult.Claimed(new CatJobClaim(jobName, dueTime, now)));
        }
    }

    /// <inheritdoc />
    public Task CompleteAsync(CatJobClaim claim, CatJobRunResult result, DateTimeOffset finishedAt, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            if (_jobs.TryGetValue(claim.JobName, out var job))
            {
                job.Busy.Remove(claim.DueTime.UtcTicks);
            }
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<DateTimeOffset?> GetLastDueTimeAsync(string jobName, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_jobs.TryGetValue(jobName, out var job) ? job.LastDueTime : null);
        }
    }

    /// <summary>
    /// The number of runs of a job that are still busy. For the tests.
    /// </summary>
    internal int BusyCount(string jobName)
    {
        lock (_lock)
        {
            return _jobs.TryGetValue(jobName, out var job) ? job.Busy.Count : 0;
        }
    }

    private sealed class JobState
    {
        public DateTimeOffset? LastDueTime { get; set; }

        // The due times, in ticks, of the runs that have not ended. More than one only when the job allows overlap.
        public HashSet<long> Busy { get; } = new HashSet<long>();
    }
}

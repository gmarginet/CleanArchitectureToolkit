using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cat.Scheduling.Abstractions;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Cat.Scheduling;

/// <summary>
/// Reports a job whose last claimed due time is more than two due times behind its schedule. A late job gives the failure status
/// of the registration, <c>Degraded</c> by default. A store that cannot be read is always <c>Degraded</c>,
/// see <c>AddCatSchedulingHealthCheck</c>.
/// </summary>
internal sealed class CatSchedulingHealthCheck : IHealthCheck
{
    // A job is late when more than this number of due times passed since its last claimed due time.
    internal const int AllowedMissedDueTimes = 2;

    private readonly ICatJobRegistry _registry;
    private readonly ICatJobClaimStore _store;
    private readonly TimeProvider _timeProvider;

    /// <summary>
    /// Creates the check.
    /// </summary>
    /// <param name="registry">Holds the declared jobs.</param>
    /// <param name="store">Gives the last claimed due time of a job.</param>
    /// <param name="timeProvider">The clock.</param>
    public CatSchedulingHealthCheck(ICatJobRegistry registry, ICatJobClaimStore store, TimeProvider timeProvider)
    {
        _registry = registry;
        _store = store;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var now = _timeProvider.GetUtcNow();
        var late = new List<string>();

        try
        {
            foreach (var job in _registry.Jobs.Where(candidate => candidate.Options.Enabled))
            {
                var last = await _store.GetLastDueTimeAsync(job.Name, cancellationToken).ConfigureAwait(false);
                if (last == null)
                {
                    // The job never ran, or the store in memory forgot it at a restart. Nothing to judge.
                    continue;
                }

                if (CountDueTimes(CronSchedule.Create(job.Name, job.Options), last.Value, now) > AllowedMissedDueTimes)
                {
                    late.Add($"{job.Name} (last due time {last.Value:u})");
                }
            }
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            // A store that cannot answer must not take the instance out of a gateway either.
            return HealthCheckResult.Degraded("The scheduler could not read the last due times of its jobs.", exception);
        }

        return late.Count == 0
            ? HealthCheckResult.Healthy("Every job ran at its recent due times.")
            : new HealthCheckResult(context.Registration.FailureStatus,
                "These jobs are more than two due times behind their schedule: " + string.Join(", ", late) + ".");
    }

    // Counts the due times after the last claimed one, up to now. It stops counting once the job is late.
    private static int CountDueTimes(CronSchedule schedule, DateTimeOffset last, DateTimeOffset now)
    {
        var count = 0;
        var cursor = last;
        while (count <= AllowedMissedDueTimes)
        {
            var next = schedule.GetNext(cursor);
            if (next == null || next > now)
            {
                break;
            }

            count++;
            cursor = next.Value;
        }

        return count;
    }
}

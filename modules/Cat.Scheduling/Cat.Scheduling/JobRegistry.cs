using System;
using System.Collections.Generic;
using Cat.Scheduling.Abstractions;

namespace Cat.Scheduling;

/// <summary>
/// Default <see cref="ICatJobRegistry"/>. Every call of <c>AddCatScheduling</c> adds its jobs to the same registry.
/// </summary>
internal sealed class JobRegistry : ICatJobRegistry
{
    private readonly List<CatJobRegistration> _jobs = new List<CatJobRegistration>();

    /// <inheritdoc />
    public IReadOnlyList<CatJobRegistration> Jobs => _jobs;

    /// <summary>
    /// Adds the jobs of one call of <c>AddCatScheduling</c>.
    /// </summary>
    /// <param name="jobs">The declared jobs.</param>
    /// <exception cref="InvalidOperationException">A job name is already declared by another call.</exception>
    public void Add(IEnumerable<CatJobRegistration> jobs)
    {
        foreach (var job in jobs)
        {
            if (_jobs.Exists(existing => string.Equals(existing.Name, job.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    $"A job named {job.Name} is declared by two calls of AddCatScheduling. A job name must be unique in the service.");
            }

            _jobs.Add(job);
        }
    }
}

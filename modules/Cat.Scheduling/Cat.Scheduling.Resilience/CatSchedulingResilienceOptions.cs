using System;
using System.Collections.Generic;
using Cat.Resilience.Abstractions;

namespace Cat.Scheduling.Resilience;

/// <summary>
/// Says which resilience profile runs the tries of a job.
/// </summary>
public sealed class CatSchedulingResilienceOptions
{
    /// <summary>
    /// The name of the resilience profile for jobs. <c>AddCatSchedulingResilience</c> adds it, unless your code defined a profile
    /// with this name before. A job is not a call to another service, so it gets long timeouts and a circuit breaker of its own:
    /// <list type="bullet">
    /// <item><description>2 retries, with an exponential delay that starts at 2 seconds.</description></item>
    /// <item><description>A timeout of 25 minutes per try and a total timeout of 50 minutes.</description></item>
    /// <item><description>The circuit breaker and the rate limiter with the defaults of <see cref="CatResilienceProfileOptions"/>,
    /// in a pipeline of its own, so failing calls on another profile never block a job.</description></item>
    /// </list>
    /// Configuration under <c>Cat:Resilience:Profiles:Job</c> changes it.
    /// </summary>
    public const string JobProfile = "Job";

    /// <summary>
    /// Gets or sets the profile for every job that has no profile of its own.
    /// The default is <see cref="JobProfile"/>.
    /// </summary>
    public string DefaultProfile { get; set; } = JobProfile;

    /// <summary>
    /// Gets the profile of a job by job name. The job name is not case sensitive.
    /// </summary>
    public IDictionary<string, string> JobProfiles { get; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Creates the settings of the <see cref="JobProfile"/> profile.
    /// </summary>
    /// <returns>The settings.</returns>
    internal static CatResilienceProfileOptions CreateJobProfile() => new CatResilienceProfileOptions
    {
        TotalTimeout = new CatTimeoutOptions { Timeout = TimeSpan.FromMinutes(50) },
        AttemptTimeout = new CatTimeoutOptions { Timeout = TimeSpan.FromMinutes(25) },
        Retry = new CatRetryOptions
        {
            MaxRetryAttempts = 2,
            BackoffType = CatBackoffType.Exponential
        }
    };
}

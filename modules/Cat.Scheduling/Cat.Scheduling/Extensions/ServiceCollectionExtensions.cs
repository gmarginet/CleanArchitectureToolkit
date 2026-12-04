using System;
using System.Collections.Generic;
using Cat.Scheduling.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Cat.Scheduling.Extensions;

/// <summary>
/// Registration helpers for the scheduler.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// The configuration section that holds the settings per job, in the form
    /// <c>CatScheduling:Jobs:clean-up-order-counters:Cron</c>.
    /// </summary>
    public const string ConfigurationSectionName = "CatScheduling:Jobs";

    /// <summary>
    /// Registers the scheduler, the jobs the service declares and the runner. The scheduler starts with the host.
    /// The settings per job come from the code. The configuration wins, so whoever runs the service can change a cron expression
    /// or switch a job off without a build. A cron expression or a time zone that is not valid throws here, so the service fails at startup,
    /// and so does a <see cref="CatJobOptions.DeadAfter"/> of zero or less.
    /// A second call adds its jobs to the first, so a feature can declare its own job. A job name that two calls declare throws,
    /// and so do two calls that set a different system user with <see cref="CatSchedulerBuilder.RunAs"/>, because that is one setting
    /// for the service. A call without <see cref="CatSchedulerBuilder.RunAs"/> takes the name of the other call.
    /// Register the service request module too. The claim store is in memory unless you register another one, such as
    /// the EF Core store of <c>Cat.Scheduling.EFCore</c>.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="configuration">The configuration of the service.</param>
    /// <param name="declare">Declares the jobs.</param>
    /// <returns>The same service collection, so calls can be chained.</returns>
    /// <exception cref="ArgumentException">A cron expression, a time zone or a <see cref="CatJobOptions.DeadAfter"/> is not valid.</exception>
    /// <exception cref="InvalidOperationException">Two calls declare the same job name, or set a different system user.</exception>
    public static IServiceCollection AddCatScheduling(this IServiceCollection services,
        IConfiguration configuration,
        Action<CatSchedulerBuilder> declare)
    {
        var builder = new CatSchedulerBuilder();
        declare(builder);

        foreach (var registration in builder.Registrations)
        {
            configuration.GetSection(ConfigurationSectionName).GetSection(registration.Name).Bind(registration.Options);
            CronSchedule.Create(registration.Name, registration.Options);
            if (registration.Options.DeadAfter <= TimeSpan.Zero)
            {
                throw new ArgumentException(
                    $"The DeadAfter of job {registration.Name} is {registration.Options.DeadAfter}. It must be more than zero.");
            }
        }

        var registry = FindInstance<JobRegistry>(services);
        var settings = FindInstance<CatSchedulerSettings>(services);
        if (registry == null)
        {
            registry = new JobRegistry();
            services.AddSingleton<ICatJobRegistry>(registry);
        }

        if (settings == null)
        {
            settings = new CatSchedulerSettings(builder.SystemUserName) { SystemUserNameSet = builder.SystemUserNameSet };
            services.AddSingleton(settings);
        }
        else if (builder.SystemUserNameSet)
        {
            if (settings.SystemUserNameSet && !string.Equals(settings.SystemUserName, builder.SystemUserName, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    $"Two calls of AddCatScheduling set a different system user, {settings.SystemUserName} and {builder.SystemUserName}. " +
                    "It is one setting for the service, so set the same name or set it in one call only.");
            }

            settings.SystemUserName = builder.SystemUserName;
            settings.SystemUserNameSet = true;
        }

        registry.Add(builder.Registrations);

        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<ICatJobClaimStore, InMemoryJobClaimStore>();
        services.TryAddSingleton<CatJobRunner>();
        services.TryAddSingleton<ICatJobRunner>(provider => provider.GetRequiredService<CatJobRunner>());
        services.AddHostedService<CatSchedulerService>();

        return services;
    }

    /// <summary>
    /// Adds a health check that reports a job that stopped running. A job whose last claimed due time is more than two due times
    /// behind its schedule gives <paramref name="failureStatus"/>. A store that cannot be read is always <c>Degraded</c>.
    /// It sees a job that stopped, not a job that fails: the error log and the counter
    /// <c>cat.scheduling.runs</c> show a failure. With the store in memory it knows nothing after a restart, until a job runs.
    /// </summary>
    /// <remarks>
    /// Be careful with <c>Unhealthy</c>. The last due time comes from a store that every instance shares, so every instance
    /// reports a late job at once, and a gateway that leaves out an unhealthy instance takes the whole service out.
    /// A restart may not fix a late job. Use <c>Unhealthy</c> for an alert or a host that only runs workers, and not for liveness.
    /// </remarks>
    /// <param name="builder">The health checks builder.</param>
    /// <param name="name">The name of the check. The default is <c>cat-scheduling</c>.</param>
    /// <param name="failureStatus">The status of a late job. The default is <c>Degraded</c>.</param>
    /// <param name="tags">The tags of the check, to filter it on an endpoint.</param>
    /// <returns>The health checks builder.</returns>
    public static IHealthChecksBuilder AddCatSchedulingHealthCheck(this IHealthChecksBuilder builder,
        string name = "cat-scheduling",
        HealthStatus failureStatus = HealthStatus.Degraded,
        IEnumerable<string>? tags = null)
    {
        return builder.AddCheck<CatSchedulingHealthCheck>(name, failureStatus, tags ?? Array.Empty<string>());
    }

    private static T? FindInstance<T>(IServiceCollection services) where T : class
    {
        foreach (var descriptor in services)
        {
            if (!descriptor.IsKeyedService && descriptor.ImplementationInstance is T instance)
            {
                return instance;
            }
        }

        return null;
    }
}

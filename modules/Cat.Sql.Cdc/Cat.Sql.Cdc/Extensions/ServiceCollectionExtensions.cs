using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Cat.Sql.Cdc.Extensions;

/// <summary>
/// Registration helpers for the SQL Server change data capture module.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the reader as a hosted service. It reads the tables you add and hands every change to the registered
    /// <see cref="Abstractions.ICatChangeSink"/>. Register a sink too, such as the one of <c>Cat.Sql.Cdc.Messaging</c>.
    /// The module never enables change data capture. Do that yourself with <c>sys.sp_cdc_enable_table</c>.
    /// </summary>
    /// <remarks>
    /// Call it as often as you like, such as once per feature. Every call adds its tables to the same reader.
    /// The settings are read and checked on the first call. A capture instance that two calls add throws.
    /// </remarks>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="configuration">Gives the settings from the section <c>CatSqlCdc</c>, see <see cref="CatCdcSettings"/>.</param>
    /// <param name="declare">Adds the tables to capture.</param>
    /// <returns>The service collection.</returns>
    /// <exception cref="InvalidOperationException">A setting has a value the reader cannot work with, or a table is added twice.</exception>
    public static IServiceCollection AddCatSqlCdc(this IServiceCollection services, IConfiguration configuration, Action<CatCdcBuilder> declare)
    {
        var tables = services
            .Where(descriptor => descriptor.ServiceType == typeof(CatCdcTableList))
            .Select(descriptor => descriptor.ImplementationInstance)
            .OfType<CatCdcTableList>()
            .FirstOrDefault();

        if (tables == null)
        {
            var settings = new CatCdcSettings();
            configuration.GetSection(CatCdcSettings.ConfigurationSectionName).Bind(settings);
            if (string.IsNullOrWhiteSpace(settings.ConnectionString) && !string.IsNullOrWhiteSpace(settings.ConnectionStringName))
            {
                settings.ConnectionString = configuration.GetConnectionString(settings.ConnectionStringName) ?? string.Empty;
            }

            settings.Validate();

            tables = new CatCdcTableList();
            services.AddSingleton(tables);
            services.AddSingleton<IReadOnlyList<CatCdcTable>>(tables);
            services.AddSingleton(settings);
            services.AddSingleton<CatCdcStatus>();
            services.TryAddSingleton<ICatCdcDatabase, SqlServerCdcDatabase>();
            services.AddHostedService<CatCdcService>();
        }

        declare(new CatCdcBuilder(tables));

        return services;
    }

    /// <summary>
    /// Adds a health check that fails when a table stopped reading or waits on a change that keeps failing.
    /// A failure gives <paramref name="failureStatus"/>. The check is always <c>Degraded</c> when the last poll of a table failed.
    /// Ask for <c>Unhealthy</c> when a failure should take the instance out, such as on a host that only runs workers.
    /// </summary>
    /// <param name="builder">The health checks builder.</param>
    /// <param name="name">The name of the check. The default is <c>cat-sql-cdc</c>.</param>
    /// <param name="failureStatus">The status of a failure. The default is <c>Degraded</c>, so the API keeps its traffic.</param>
    /// <param name="tags">The tags of the check, to filter it on an endpoint.</param>
    /// <returns>The health checks builder.</returns>
    public static IHealthChecksBuilder AddCatSqlCdcHealthCheck(this IHealthChecksBuilder builder,
        string name = "cat-sql-cdc",
        HealthStatus failureStatus = HealthStatus.Degraded,
        IEnumerable<string>? tags = null)
    {
        return builder.AddCheck<CatCdcHealthCheck>(name, failureStatus, tags ?? Array.Empty<string>());
    }
}

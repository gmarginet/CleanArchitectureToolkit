using Cat.Demo.InventoryService.Contracts.ServiceRequests;
using Cat.Demo.InventoryService.CoreService;
using Cat.Demo.InventoryService.Infrastructure.DataAccess;
using Cat.Scheduling.EFCore.Extensions;
using Cat.Scheduling.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Demo.InventoryService.Api.Extensions;

public static class SchedulerExtensions
{
    /// <summary>
    /// The name of the job that publishes the low stock report. It is the key in the configuration, so
    /// <c>CatScheduling:Jobs:low-stock-report:Cron</c> changes the time, and <c>Enabled</c> switches the job off.
    /// </summary>
    public const string LowStockReportJob = "low-stock-report";

    /// <summary>
    /// The name of the job that deletes the old runs of the scheduler. It runs every night at 02:20 UTC.
    /// </summary>
    public const string CleanUpJobRunsJob = "clean-up-job-runs";

    /// <summary>
    /// Switches the scheduler on. Every night at 02:00 UTC it sends <see cref="LowStockReportRequest"/>, and at 02:20 UTC
    /// <see cref="CleanUpJobRunsRequest"/>, as the system user <c>inventory</c>.
    /// The runs are claimed in the inventory database, table <c>CatJobRun</c> of the SQL project, so two instances of Inventory never run the job twice.
    /// The limit comes from <c>Inventory:LowStockLimit</c>, with <see cref="LowStockSettings.DefaultLimit"/> as the default.
    /// The development endpoints under <c>/development/scheduler</c> still trigger the requests without the scheduler.
    /// </summary>
    public static IServiceCollection AddCatDemoInventoryScheduler(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(new LowStockSettings(configuration.GetValue(LowStockSettings.ConfigurationKey, LowStockSettings.DefaultLimit)));

        services.AddCatSchedulingEFCore<InventoryDbContext>();
        services.AddCatScheduling(configuration, scheduler => scheduler
            .RunAs("inventory")
            .Job<LowStockReportRequest>(LowStockReportJob, "0 2 * * *")
            .Job<CleanUpJobRunsRequest>(CleanUpJobRunsJob, "20 2 * * *"));

        return services;
    }
}

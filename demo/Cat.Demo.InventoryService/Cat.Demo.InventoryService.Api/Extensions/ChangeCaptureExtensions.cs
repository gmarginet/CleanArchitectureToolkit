using Cat.Demo.InventoryService.Contracts.Messages;
using Cat.Demo.InventoryService.CoreService;
using Cat.Sql.Cdc.Extensions;
using Cat.Sql.Cdc.Messaging.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Demo.InventoryService.Api.Extensions;

public static class ChangeCaptureExtensions
{
    /// <summary>The configuration key that switches the change capture on. It is off when the key is missing.</summary>
    public const string ConfigurationKey = "Inventory:ChangeCapture";

    /// <summary>
    /// Sends every change of the stock table as a <c>StockChanged</c> message, without any Inventory code publishing it.
    /// <c>Cat.Sql.Cdc</c> reads the change table of SQL Server. Change data capture must be on for the table, see <c>ChangeCapture.sql</c>,
    /// so the AppHost deploys the SQL project and sets <see cref="ConfigurationKey"/> to <c>true</c>.
    /// </summary>
    /// <remarks>
    /// The reader uses the inventory connection string, named by <c>CatSqlCdc:ConnectionStringName</c> in the settings.
    /// The messages go through <c>ICatDirectMessageSender</c>, straight to the bus.
    /// </remarks>
    /// <returns><c>true</c> when the reader is registered.</returns>
    public static bool AddCatDemoInventoryChangeCapture(this IServiceCollection services, IConfiguration configuration)
    {
        if (!configuration.GetValue(ConfigurationKey, false))
        {
            return false;
        }

        var limit = configuration.GetValue(LowStockSettings.ConfigurationKey, LowStockSettings.DefaultLimit);

        services.AddCatSqlCdc(configuration, cdc => cdc
            .AddTable<StockChanged>(StockChangeMapper.CaptureInstance, table => table.Map(change => StockChangeMapper.Map(change, limit))));
        services.AddCatSqlCdcMessaging();
        services.AddHealthChecks().AddCatSqlCdcHealthCheck();

        return true;
    }
}

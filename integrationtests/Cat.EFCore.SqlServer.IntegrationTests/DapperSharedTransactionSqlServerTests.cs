using Cat.Dapper.SqlServer.Extensions;
using Cat.IntegrationTesting.SqlServer.NUnit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.EFCore.IntegrationTests;

/// <summary>
/// The SQL Server part of the shared transaction tests. The tests are in the shared file.
/// </summary>
public partial class DapperSharedTransactionIntegrationTests : SqlServerDatabaseTests
{
    private static void UseDatabase(DbContextOptionsBuilder options, string connectionString, bool retries) =>
        options.UseSqlServer(connectionString, sql =>
        {
            if (retries) sql.ExecutionStrategy(dependencies => new PassingErrorStrategy(dependencies));
        });

    private static void AddDapper(IServiceCollection services, string connectionString) => services.AddCatDapperSqlServer(connectionString);
}

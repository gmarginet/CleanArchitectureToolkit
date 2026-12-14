using Cat.Dapper.PostgreSQL.Extensions;
using Cat.IntegrationTesting.PostgreSQL.NUnit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.EFCore.IntegrationTests;

/// <summary>
/// The PostgreSQL part of the shared transaction tests. The tests are in the shared file.
/// </summary>
public partial class DapperSharedTransactionIntegrationTests : PostgreSQLDatabaseTests
{
    private static void UseDatabase(DbContextOptionsBuilder options, string connectionString, bool retries) =>
        options.UseNpgsql(connectionString, npgsql =>
        {
            if (retries) npgsql.ExecutionStrategy(dependencies => new PassingErrorStrategy(dependencies));
        });

    private static void AddDapper(IServiceCollection services, string connectionString) => services.AddCatDapperPostgreSQL(connectionString);
}

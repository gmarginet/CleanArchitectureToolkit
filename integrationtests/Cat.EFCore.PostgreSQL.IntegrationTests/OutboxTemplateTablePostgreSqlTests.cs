using Cat.IntegrationTesting.PostgreSQL.NUnit;
using Microsoft.EntityFrameworkCore;

namespace Cat.EFCore.IntegrationTests;

/// <summary>
/// The PostgreSQL part of the template table tests. The files are the plain scripts of a database first service, run as a whole.
/// </summary>
public partial class OutboxTemplateTableIntegrationTests : PostgreSQLDatabaseTests
{
    private static readonly string[] ScriptFiles = ["CatOutbox.sql", "CatOutboxLease.sql"];

    private static void UseDatabase(DbContextOptionsBuilder options, string connectionString) => options.UseNpgsql(connectionString);

    // The indexes of the table, without the primary key, which the model does not list as an index.
    private static FormattableString IndexNamesQuery(string table) =>
        $"SELECT indexname AS \"Value\" FROM pg_indexes WHERE tablename = {table} AND indexname <> {"PK_" + table}";

    private static IEnumerable<string> Batches(string script) => [script];
}

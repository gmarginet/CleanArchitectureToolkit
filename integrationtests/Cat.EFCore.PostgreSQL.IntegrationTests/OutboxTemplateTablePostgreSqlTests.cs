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

    private static IEnumerable<string> Batches(string script) => [script];
}

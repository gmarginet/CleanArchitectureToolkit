using System.Text.RegularExpressions;
using Cat.IntegrationTesting.SqlServer.NUnit;
using Microsoft.EntityFrameworkCore;

namespace Cat.EFCore.IntegrationTests;

/// <summary>
/// The SQL Server part of the template table tests. The files are the ones in the SQL project of a database first service.
/// The SQL project runs a file in batches split on GO, so this test does the same.
/// </summary>
public partial class OutboxTemplateTableIntegrationTests : SqlServerDatabaseTests
{
    private static readonly string[] ScriptFiles = ["CatOutbox.sql", "CatOutboxLease.sql"];

    private static void UseDatabase(DbContextOptionsBuilder options, string connectionString) => options.UseSqlServer(connectionString);

    private static IEnumerable<string> Batches(string script) =>
        Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
            .Where(batch => !string.IsNullOrWhiteSpace(batch));
}

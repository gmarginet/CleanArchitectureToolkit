using System.Text.RegularExpressions;
using Cat.EFCore.Entities.SqlServer;
using Cat.EFCore.Extensions.SqlServer;
using Cat.IntegrationTesting.SqlServer.NUnit;
using Microsoft.EntityFrameworkCore;

namespace Cat.EFCore.IntegrationTests;

public class ItemName : CatSqlServerEntityBase;

public class ExampleItem : CatSqlServerEntityBase
{
    public required string Name { get; set; }
}

/// <summary>The mapping that the template cat-entity writes, without properties of its own.</summary>
public class TemplateItemDbContext(DbContextOptions<TemplateItemDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.ConfigureCatEntity<ItemName>("ItemName");
}

/// <summary>The mapping of the example entity of the template cat-service.</summary>
public class TemplateExampleItemDbContext(DbContextOptions<TemplateExampleItemDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ConfigureCatEntity<ExampleItem>("ExampleItem", e => e.Property(x => x.Name).HasMaxLength(100));
}

/// <summary>The SqlServer part of the table template tests.</summary>
public partial class CatTableTemplateIntegrationTests : SqlServerDatabaseTests
{
    private static DbContext NewItemContext(string connectionString) =>
        new TemplateItemDbContext(new DbContextOptionsBuilder<TemplateItemDbContext>().UseSqlServer(connectionString).Options);

    private static DbContext NewExampleItemContext(string connectionString) =>
        new TemplateExampleItemDbContext(new DbContextOptionsBuilder<TemplateExampleItemDbContext>().UseSqlServer(connectionString).Options);

    private static IEnumerable<string> Batches(string script) =>
        Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
            .Where(batch => !string.IsNullOrWhiteSpace(batch));

    private static string DropTable(string table) => $"DROP TABLE dbo.{table}";

    private static FormattableString DescriptionQuery(string table) =>
        $"""
        SELECT CONCAT('column ', c.name, ' ', t.name, ' ', c.max_length, ' nullable ', c.is_nullable, ' identity ', c.is_identity) COLLATE DATABASE_DEFAULT AS Value
        FROM sys.columns c JOIN sys.types t ON t.user_type_id = c.user_type_id
        WHERE c.object_id = OBJECT_ID({table})
        UNION ALL
        SELECT CONCAT('index ', i.name, ' ', i.type_desc, ' unique ', i.is_unique, ' key ', i.is_primary_key, ' on ', col.name) COLLATE DATABASE_DEFAULT
        FROM sys.indexes i
        JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
        JOIN sys.columns col ON col.object_id = ic.object_id AND col.column_id = ic.column_id
        WHERE i.object_id = OBJECT_ID({table})
        """;
}

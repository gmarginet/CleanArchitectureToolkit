using Cat.EFCore.Entities.PostgreSQL;
using Cat.EFCore.Extensions.PostgreSQL;
using Cat.IntegrationTesting.PostgreSQL.NUnit;
using Microsoft.EntityFrameworkCore;

namespace Cat.EFCore.IntegrationTests;

public class ItemName : CatPostgreSqlEntityBase;

public class ExampleItem : CatPostgreSqlEntityBase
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

/// <summary>The PostgreSQL part of the table template tests.</summary>
public partial class CatTableTemplateIntegrationTests : PostgreSQLDatabaseTests
{
    private static DbContext NewItemContext(string connectionString) =>
        new TemplateItemDbContext(new DbContextOptionsBuilder<TemplateItemDbContext>().UseNpgsql(connectionString).Options);

    private static DbContext NewExampleItemContext(string connectionString) =>
        new TemplateExampleItemDbContext(new DbContextOptionsBuilder<TemplateExampleItemDbContext>().UseNpgsql(connectionString).Options);

    private static IEnumerable<string> Batches(string script) =>
        [script];

    private static string DropTable(string table) => $"DROP TABLE \"{table}\"";

    private static FormattableString DescriptionQuery(string table) =>
        $"""
        SELECT concat('column ', column_name, ' ', data_type, ' ', character_maximum_length, ' nullable ', is_nullable, ' identity ', identity_generation) AS "Value"
        FROM information_schema.columns WHERE table_schema = 'public' AND table_name = {table}
        UNION ALL
        SELECT concat('index ', indexdef) FROM pg_indexes WHERE schemaname = 'public' AND tablename = {table}
        """;
}

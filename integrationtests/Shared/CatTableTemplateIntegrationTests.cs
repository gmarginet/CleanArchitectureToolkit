using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace Cat.EFCore.IntegrationTests;

/// <summary>
/// Compares the tables of the templates cat-table and cat-service with the tables that EF Core creates from the Cat model.
/// Nothing else compares them, so this test fails when the two drift apart.
/// Both database projects compile this file. A project adds the database, the contexts and the queries on the catalog.
/// </summary>
[TestFixture]
public partial class CatTableTemplateIntegrationTests
{
    [Test]
    public Task TheTableOfTheItemTemplate_MatchesTheModel() =>
        AssertTheTemplateMatchesAsync("ItemName", "ItemName.sql", NewItemContext);

    [Test]
    public Task TheTableOfTheServiceTemplate_MatchesTheModel() =>
        AssertTheTemplateMatchesAsync("ExampleItem", "ExampleItem.sql", NewExampleItemContext);

    private async Task AssertTheTemplateMatchesAsync(string table, string file, Func<string, DbContext> newContext)
    {
        await using var context = newContext(ConnectionString);
        var script = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "CatTableTemplate", file));

        foreach (var batch in Batches(script))
        {
            await context.Database.ExecuteSqlRawAsync(batch);
        }

        var fromTemplate = await context.Database.SqlQuery<string>(DescriptionQuery(table)).ToListAsync();
        await context.Database.ExecuteSqlRawAsync(DropTable(table));
        await context.GetService<IRelationalDatabaseCreator>().CreateTablesAsync();
        var fromModel = await context.Database.SqlQuery<string>(DescriptionQuery(table)).ToListAsync();

        Assert.That(fromTemplate, Is.EquivalentTo(fromModel));
    }
}

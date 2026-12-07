using Cat.EFCore.Entities.SqlServer;
using Cat.EFCore.Extensions;
using Cat.EFCore.Extensions.SqlServer;
using Cat.IntegrationTesting.SqlServer.NUnit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;

namespace Cat.EFCore.IntegrationTests;

public class Ledger : CatTemporalEntityBase
{
    public string Name { get; set; } = "";
}

/// <summary>The model of an earlier version, with the history table in the schema History.</summary>
public class OldLedgerDbContext(DbContextOptions<OldLedgerDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ConfigureCatTemporalEntity<Ledger>("Ledger", e =>
        {
            e.Property(x => x.Name).HasMaxLength(100);
            e.ToTable(t => t.IsTemporal(tt => tt.UseHistoryTable("Ledger", "History")));
        });
}

public class LedgerDbContext(DbContextOptions<LedgerDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ConfigureCatTemporalEntity<Ledger>("Ledger", e => e.Property(x => x.Name).HasMaxLength(100));
}

/// <summary>
/// Moves the history table of an existing temporal table to its new schema, with the SQL that a migration runs.
/// </summary>
[TestFixture]
public class TemporalHistoryMoveIntegrationTests : SqlServerDatabaseTests
{
    private OldLedgerDbContext NewOldContext() =>
        new(new DbContextOptionsBuilder<OldLedgerDbContext>().UseSqlServer(ConnectionString).Options);

    private LedgerDbContext NewContext() =>
        new(new DbContextOptionsBuilder<LedgerDbContext>().UseSqlServer(ConnectionString).Options);

    [Test]
    public async Task TheMigrationToTheNewHistorySchema_KeepsTheHistory()
    {
        Guid id;
        await using (var context = NewOldContext())
        {
            await context.GetService<IRelationalDatabaseCreator>().CreateTablesAsync();
            var ledger = new Ledger { Name = "v1" };
            context.Add(ledger);
            await context.SaveChangesAsync();
            id = ledger.Id;

            // SQL Server leaves out a version whose period has no length.
            await Task.Delay(200);
            ledger.Name = "v2";
            await context.SaveChangesAsync();
        }

        await MigrateAsync();

        await using (var context = NewContext())
        {
            await Task.Delay(200);
            var ledger = (await context.Set<Ledger>().FindByIdAsync(id))!;
            ledger.Name = "v3";
            await context.SaveChangesAsync();
        }

        await using var readContext = NewContext();
        var versions = await readContext.Set<Ledger>().TemporalAll().Where(x => x.Id == id).Select(x => x.Name).ToListAsync();
        var tables = await readContext.Database
            .SqlQueryRaw<string>("SELECT TABLE_SCHEMA + '.' + TABLE_NAME AS Value FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Ledger' ORDER BY 1")
            .ToListAsync();

        Assert.That(versions, Is.EquivalentTo(new[] { "v1", "v2", "v3" }));
        Assert.That(tables, Is.EqualTo(new[] { "dbo.Ledger", "dbo_history.Ledger" }));
    }

    private async Task MigrateAsync()
    {
        await using var before = NewOldContext();
        await using var after = NewContext();
        IModel target = after.GetService<IDesignTimeModel>().Model;
        var operations = after.GetService<IMigrationsModelDiffer>().GetDifferences(
            before.GetService<IDesignTimeModel>().Model.GetRelationalModel(),
            target.GetRelationalModel());

        foreach (var command in after.GetService<IMigrationsSqlGenerator>().Generate(operations, target))
        {
            TestContext.Progress.WriteLine(command.CommandText);
            await after.Database.ExecuteSqlRawAsync(command.CommandText);
        }
    }
}

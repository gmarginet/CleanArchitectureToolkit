using System.Data;
using Cat.Dapper;
using Cat.Dapper.PostgreSQL;
using Cat.IntegrationTesting.PostgreSQL.NUnit;
using Dapper;
using Npgsql;

namespace Cat.Dapper.PostgreSQL.IntegrationTests;

/// <summary>
/// The rules of the table that a bulk operation follows: constraints, triggers, columns that the database fills, column names and types.
/// </summary>
[TestFixture]
public class PostgreSQLBulkRulesIntegrationTests : PostgreSQLDatabaseTests
{
    private sealed class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public int Stock { get; set; }

        public int Number { get; set; }

        public string? Label { get; set; }
    }

    private sealed class Event
    {
        public int Id { get; set; }

        public string Body { get; set; } = "";
    }

    private CatDbSession _session = null!;

    [SetUp]
    public async Task SetUp()
    {
        _session = new CatDbSession(new PostgreSQLConnectionFactory(ConnectionString));
        await ExecuteAsync(
            "DROP TABLE IF EXISTS \"Products\"; DROP TABLE IF EXISTS \"Audit\"; DROP TABLE IF EXISTS \"Events\"; " +
            "CREATE TABLE \"Products\" (\"Id\" integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY, \"Name\" varchar(50) NOT NULL, " +
            "\"Stock\" integer NOT NULL CHECK (\"Stock\" >= 0), \"Number\" serial, \"Label\" text GENERATED ALWAYS AS (\"Name\" || '!') STORED); " +
            "CREATE TABLE \"Audit\" (\"Name\" text NOT NULL); " +
            "CREATE OR REPLACE FUNCTION audit() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN INSERT INTO \"Audit\" VALUES (NEW.\"Name\"); RETURN NEW; END $$; " +
            "CREATE TRIGGER products_audit AFTER INSERT ON \"Products\" FOR EACH ROW EXECUTE FUNCTION audit(); " +
            "CREATE TABLE \"Events\" (\"Id\" integer NOT NULL PRIMARY KEY, \"Body\" jsonb NOT NULL) PARTITION BY RANGE (\"Id\"); " +
            "CREATE TABLE \"Events1\" PARTITION OF \"Events\" FOR VALUES FROM (0) TO (1000);");
    }

    [TearDown]
    public void TearDown() => _session.Dispose();

    private async Task ExecuteAsync(string sql) => await _session.ExecuteAsync(sql);

    private async Task<List<Product>> ReadAsync() =>
        (await _session.QueryAsync<Product>("SELECT \"Id\", \"Name\", \"Stock\", \"Number\", \"Label\" FROM \"Products\" ORDER BY \"Id\"")).ToList();

    private async Task<int> CountAsync(string sql) => await _session.ExecuteScalarAsync<int>(sql);

    [Test]
    public async Task Insert_RunsTriggersAndChecks()
    {
        await _session.BulkInsertAsync(new[] { new Product { Name = "a", Stock = 1 } }, "Products");

        Assert.That(await CountAsync("SELECT COUNT(*)::int FROM \"Audit\""), Is.EqualTo(1));
        await Assert.ThrowsAsync<PostgresException>(() => _session.BulkInsertAsync(new[] { new Product { Name = "b", Stock = -1 } }, "Products"));
    }

    [Test]
    public async Task Insert_TheDatabaseFillsTheIdentityTheSerialAndTheGeneratedColumn()
    {
        var rows = new[] { new Product { Id = 99, Name = "a", Stock = 1, Number = 99, Label = "no" } };

        await _session.BulkInsertAsync(rows, "Products");

        var saved = (await ReadAsync()).Single();
        Assert.That((saved.Id, saved.Number, saved.Label), Is.EqualTo((1, 1, "a!")));
    }

    [Test]
    public async Task Insert_FromAReader_LeavesOutTheColumnsThatTheDatabaseFills()
    {
        var table = new DataTable();
        table.Columns.Add("id", typeof(int));
        table.Columns.Add("name", typeof(string));
        table.Columns.Add("stock", typeof(int));
        table.Rows.Add(50, "a", 1);

        using var reader = table.CreateDataReader();
        var copied = await _session.BulkInsertAsync(reader, "Products");

        Assert.That(copied, Is.EqualTo(1));
        Assert.That((await ReadAsync()).Select(p => (p.Id, p.Name)), Is.EqualTo(new[] { (1, "a") }));
    }

    [Test]
    public async Task Update_NeverWritesAColumnThatTheDatabaseFills()
    {
        await _session.BulkInsertAsync(new[] { new Product { Name = "a", Stock = 1 } }, "Products");

        var updated = await _session.BulkUpdateAsync(
            new[] { new Product { Id = 1, Name = "b", Stock = 2, Number = 99, Label = "no" } }, "Products", new[] { "Id" });

        Assert.That(updated, Is.EqualTo(1));
        var saved = (await ReadAsync()).Single();
        Assert.That((saved.Number, saved.Label), Is.EqualTo((1, "b!")));
    }

    [TestCase("Id")]
    [TestCase("Number")]
    public async Task Merge_OnAKeyThatTheDatabaseFills_UpdatesTheMatchingRowsAndInsertsTheOthers(string key)
    {
        await _session.BulkInsertAsync(new[] { new Product { Name = "a", Stock = 1 } }, "Products");

        var result = await _session.BulkMergeAsync(
            new[]
            {
                new Product { Id = 1, Number = 1, Name = "changed", Stock = 2 },
                new Product { Name = "new1", Stock = 3 },
                new Product { Name = "new2", Stock = 4 },
            },
            "Products",
            new[] { key });

        Assert.That((result.Inserted, result.Updated), Is.EqualTo((2, 1)));
        Assert.That((await ReadAsync()).Select(p => p.Name), Is.EquivalentTo(new[] { "changed", "new1", "new2" }));
    }

    [Test]
    public async Task Merge_OnAKeyThatTheDatabaseFills_RefusesTheSameRowTwiceAndWritesNothing()
    {
        await _session.BulkInsertAsync(new[] { new Product { Name = "a", Stock = 1 } }, "Products");
        var rows = new[] { new Product { Id = 1, Name = "x", Stock = 1 }, new Product { Id = 1, Name = "y", Stock = 1 } };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _session.BulkMergeAsync(rows, "Products", new[] { "Id" }));

        Assert.That((await ReadAsync()).Select(p => p.Name), Is.EqualTo(new[] { "a" }));
    }

    [Test]
    public async Task APartitionedTableWithJsonb_TakesInsertUpdateAndMerge()
    {
        await _session.BulkInsertAsync(new[] { new Event { Id = 1, Body = "{\"a\":1}" } }, "Events");
        await _session.BulkUpdateAsync(new[] { new Event { Id = 1, Body = "{\"a\":2}" } }, "Events", new[] { "Id" });

        var result = await _session.BulkMergeAsync(
            new[] { new Event { Id = 1, Body = "{\"a\":3}" }, new Event { Id = 2, Body = "{\"a\":4}" } }, "Events", new[] { "Id" });
        var again = await _session.BulkMergeAsync(
            new[] { new Event { Id = 2, Body = "{\"a\":9}" }, new Event { Id = 3, Body = "{\"a\":5}" } }, "Events", new[] { "Id" });

        Assert.That((result.Inserted, result.Updated), Is.EqualTo((1, 1)));
        Assert.That((again.Inserted, again.Updated), Is.EqualTo((1, 1)));
        Assert.That(await CountAsync("SELECT SUM((\"Body\" ->> 'a')::int)::int FROM \"Events\""), Is.EqualTo(17));
    }

    [Test]
    public async Task Merge_OnAPartitionedTableWithOnlyKeys_CountsTheInsertedRows()
    {
        await ExecuteAsync(
            "DROP TABLE IF EXISTS \"Links\"; CREATE TABLE \"Links\" (\"Id\" integer NOT NULL PRIMARY KEY) PARTITION BY RANGE (\"Id\"); " +
            "CREATE TABLE \"Links1\" PARTITION OF \"Links\" FOR VALUES FROM (0) TO (1000); INSERT INTO \"Links\" VALUES (1);");

        var result = await _session.BulkMergeAsync(new[] { new { Id = 1 }, new { Id = 2 } }, "Links", new[] { "Id" });

        Assert.That((result.Inserted, result.Updated), Is.EqualTo((1, 0)));
    }

    [Test]
    public async Task Merge_WithoutAValueForTheIdentityKey_InsertsTheRows()
    {
        var rows = new[] { new { Id = (int?)null, Name = "a", Stock = 1 }, new { Id = (int?)null, Name = "b", Stock = 1 } };

        var result = await _session.BulkMergeAsync(rows, "Products", new[] { "Id" });

        Assert.That((result.Inserted, result.Updated), Is.EqualTo((2, 0)));
    }

    [Test]
    public async Task Insert_FromAReader_WritesJsonb()
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Body", typeof(string));
        table.Rows.Add(1, "{\"a\":1}");

        using var reader = table.CreateDataReader();
        await _session.BulkInsertAsync(reader, "Events");

        Assert.That(await CountAsync("SELECT (\"Body\" ->> 'a')::int FROM \"Events\""), Is.EqualTo(1));
    }

    [Test]
    public async Task Columns_MatchWithoutCaseAndWithUnderscores()
    {
        await ExecuteAsync("DROP TABLE IF EXISTS snake; CREATE TABLE snake (id integer PRIMARY KEY, customer_name text NOT NULL);");
        var before = DefaultTypeMap.MatchNamesWithUnderscores;
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        try
        {
            await _session.BulkInsertAsync(new[] { new { Id = 1, CustomerName = "a" } }, "snake");
            await _session.BulkUpdateAsync(new[] { new { Id = 1, CustomerName = "b" } }, "snake", new[] { "Id" });

            Assert.That(await _session.ExecuteScalarAsync<string>("SELECT customer_name FROM snake"), Is.EqualTo("b"));
        }
        finally
        {
            DefaultTypeMap.MatchNamesWithUnderscores = before;
        }
    }

    [Test]
    public void APropertyWithoutAColumn_Throws()
    {
        Assert.That(async () => await _session.BulkInsertAsync(new[] { new { Name = "a", Nmae = "typo" } }, "Products"),
            Throws.ArgumentException.With.Message.Contains("Nmae"));
    }

    [Test]
    public async Task QueryPaged_TakesASemicolonAndCommentsAtTheEnd()
    {
        var page = await _session.QueryPagedAsync<int>(
            "SELECT 1 AS \"Id\" WHERE $$;--$$ <> E'a\\'b'; /* a /* nested */ one */ -- end", "\"Id\"", 1, 10);

        Assert.That(page.TotalItemCount, Is.EqualTo(1));
    }
}

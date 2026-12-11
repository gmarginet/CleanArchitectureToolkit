using System.Data;
using Cat.Dapper;
using Cat.Dapper.SqlServer;
using Cat.IntegrationTesting.SqlServer.NUnit;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Cat.Dapper.SqlServer.IntegrationTests;

/// <summary>
/// The rules of the table that a bulk operation follows: constraints, triggers, columns that the database fills and column names.
/// </summary>
[TestFixture]
public class SqlServerBulkRulesIntegrationTests : SqlServerDatabaseTests
{
    private sealed class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public int? Stock { get; set; }

        public string? Label { get; set; }

        public byte[]? Version { get; set; }
    }

    private sealed class SnakeRow
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = "";
    }

    private sealed class History
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public DateTime ValidFrom { get; set; }
    }

    private CatDbSession _session = null!;

    [SetUp]
    public async Task SetUp()
    {
        _session = new CatDbSession(new SqlServerConnectionFactory(ConnectionString));
        await ExecuteAsync("DROP TABLE IF EXISTS dbo.Products; DROP TABLE IF EXISTS dbo.Audit; DROP TABLE IF EXISTS dbo.Snake;");
        await ExecuteAsync(
            "CREATE TABLE dbo.Products (Id int IDENTITY PRIMARY KEY, Name nvarchar(50) NOT NULL, " +
            "Stock int NOT NULL CONSTRAINT DF_Stock DEFAULT 7 CONSTRAINT CK_Stock CHECK (Stock >= 0), Label AS Name + N'!', Version rowversion); " +
            "CREATE TABLE dbo.Audit (Name nvarchar(50) NOT NULL); " +
            "CREATE TABLE dbo.Snake (ID int NOT NULL PRIMARY KEY, customer_name nvarchar(50) NOT NULL);");
        await ExecuteAsync("CREATE TRIGGER dbo.ProductsAudit ON dbo.Products AFTER INSERT AS INSERT INTO dbo.Audit (Name) SELECT Name FROM inserted;");
    }

    [TearDown]
    public void TearDown() => _session.Dispose();

    private async Task ExecuteAsync(string sql) => await _session.ExecuteAsync(sql);

    private async Task<List<Product>> ReadAsync() =>
        (await _session.QueryAsync<Product>("SELECT Id, Name, Stock, Label, Version FROM dbo.Products ORDER BY Id")).ToList();

    private async Task<int> CountAsync(string sql) => await _session.ExecuteScalarAsync<int>(sql);

    [Test]
    public async Task Insert_RunsTriggersAndChecks_AndTheConstraintsStayTrusted()
    {
        await _session.BulkInsertAsync(new[] { new Product { Name = "a", Stock = 1 } }, "dbo.Products");

        Assert.That(await CountAsync("SELECT COUNT(*) FROM dbo.Audit"), Is.EqualTo(1));
        Assert.That(await CountAsync("SELECT COUNT(*) FROM sys.check_constraints WHERE is_not_trusted = 1"), Is.Zero);
        await Assert.ThrowsAsync<SqlException>(() => _session.BulkInsertAsync(new[] { new Product { Name = "b", Stock = -1 } }, "dbo.Products"));
    }

    [Test]
    public async Task Insert_ANullForAColumnWithADefault_Throws_AndAColumnListWithoutItGivesTheDefault()
    {
        var rows = new[] { new Product { Name = "a", Stock = null } };

        await Assert.CatchAsync(() => _session.BulkInsertAsync(rows, "dbo.Products"));
        await _session.BulkInsertAsync(rows, "dbo.Products", new[] { "Name" });

        Assert.That((await ReadAsync()).Single().Stock, Is.EqualTo(7));
    }

    [Test]
    public async Task Insert_TheDatabaseFillsTheIdentityTheComputedAndTheRowVersionColumn()
    {
        var rows = new[] { new Product { Id = 99, Name = "a", Stock = 1, Label = "no", Version = new byte[8] } };

        await _session.BulkInsertAsync(rows, "dbo.Products");

        var saved = (await ReadAsync()).Single();
        Assert.That((saved.Id, saved.Label), Is.EqualTo((1, "a!")));
        Assert.That(saved.Version, Is.Not.EqualTo(new byte[8]));
    }

    [Test]
    public async Task Insert_WithOnlySelectAndInsertRights_Works()
    {
        var login = "catbulk_" + Guid.NewGuid().ToString("N");
        var password = "Aa1!" + Guid.NewGuid().ToString("N");
        await ExecuteAsync($"CREATE LOGIN {login} WITH PASSWORD = '{password}'; CREATE USER {login} FOR LOGIN {login}; GRANT SELECT, INSERT ON dbo.Products TO {login};");
        var builder = new SqlConnectionStringBuilder(ConnectionString) { UserID = login, Password = password, IntegratedSecurity = false, Pooling = false };
        try
        {
            using var session = new CatDbSession(new SqlServerConnectionFactory(builder.ConnectionString));

            await session.BulkInsertAsync(new[] { new Product { Name = "a", Stock = 1 } }, "dbo.Products");

            Assert.That(await CountAsync("SELECT COUNT(*) FROM dbo.Audit"), Is.EqualTo(1));
        }
        finally
        {
            await ExecuteAsync($"DROP USER {login}; DROP LOGIN {login};");
        }
    }

    [Test]
    public async Task Insert_FromAReader_LeavesOutTheColumnsThatTheDatabaseFills()
    {
        var table = new DataTable();
        table.Columns.Add("id", typeof(int));
        table.Columns.Add("NAME", typeof(string));
        table.Columns.Add("Stock", typeof(int));
        table.Rows.Add(50, "a", 1);

        using var reader = table.CreateDataReader();
        var copied = await _session.BulkInsertAsync(reader, "dbo.Products");

        Assert.That(copied, Is.EqualTo(1));
        Assert.That((await ReadAsync()).Select(p => (p.Id, p.Name)), Is.EqualTo(new[] { (1, "a") }));
    }

    [Test]
    public async Task Update_NeverWritesAColumnThatTheDatabaseFills()
    {
        await _session.BulkInsertAsync(new[] { new Product { Name = "a", Stock = 1 } }, "dbo.Products");
        var id = (await ReadAsync()).Single().Id;

        var updated = await _session.BulkUpdateAsync(
            new[] { new Product { Id = id, Name = "b", Stock = 2, Label = "no", Version = new byte[8] } }, "dbo.Products", new[] { "Id" });

        Assert.That(updated, Is.EqualTo(1));
        Assert.That((await ReadAsync()).Single().Label, Is.EqualTo("b!"));
    }

    [Test]
    public async Task Merge_OnAnIdentityKey_UpdatesTheMatchingRowsAndInsertsTheOthers()
    {
        await _session.BulkInsertAsync(new[] { new Product { Name = "a", Stock = 1 } }, "dbo.Products");
        var id = (await ReadAsync()).Single().Id;

        var result = await _session.BulkMergeAsync(
            new[] { new Product { Id = id, Name = "changed", Stock = 2 }, new Product { Name = "new1", Stock = 3 }, new Product { Name = "new2", Stock = 4 } },
            "dbo.Products",
            new[] { "Id" });

        Assert.That((result.Inserted, result.Updated), Is.EqualTo((2, 1)));
        var saved = await ReadAsync();
        Assert.That(saved.Select(p => p.Name), Is.EquivalentTo(new[] { "changed", "new1", "new2" }));
        Assert.That(saved.Select(p => p.Id), Is.Unique);
    }

    [Test]
    public async Task UpdateAndDelete_OnARowVersionKey_OnlyHitARowThatDidNotChange()
    {
        await _session.BulkInsertAsync(new[] { new Product { Name = "a", Stock = 1 } }, "dbo.Products");
        var read = (await ReadAsync()).Single();
        var keys = new[] { "Id", "Version" };

        read.Name = "b";
        Assert.That(await _session.BulkUpdateAsync(new[] { read }, "dbo.Products", keys), Is.EqualTo(1));

        // The row has a new version now, so the old one matches nothing.
        Assert.That(await _session.BulkDeleteAsync(new[] { read }, "dbo.Products", keys), Is.Zero);
        Assert.That(await _session.BulkDeleteAsync(await ReadAsync(), "dbo.Products", keys), Is.EqualTo(1));
    }

    [Test]
    public async Task Merge_WithoutAValueForTheIdentityKey_InsertsTheRows()
    {
        var rows = new[] { new { Id = (int?)null, Name = "a" }, new { Id = (int?)null, Name = "b" } };

        var result = await _session.BulkMergeAsync(rows, "dbo.Products", new[] { "Id" });

        Assert.That((result.Inserted, result.Updated), Is.EqualTo((2, 0)));
    }

    [Test]
    public async Task EveryOperation_MatchesAColumnThatDiffersInCaseOrHasUnderscores()
    {
        var before = DefaultTypeMap.MatchNamesWithUnderscores;
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        try
        {
            var row = new SnakeRow { Id = 1, CustomerName = "a" };
            await _session.BulkInsertAsync(new[] { row }, "dbo.Snake");
            row.CustomerName = "b";
            await _session.BulkUpdateAsync(new[] { row }, "dbo.Snake", new[] { "id" }, new[] { "CustomerName" });
            var merge = await _session.BulkMergeAsync(new[] { row, new SnakeRow { Id = 2, CustomerName = "c" } }, "dbo.Snake", new[] { "Id" });
            await _session.BulkDeleteAsync(new[] { 2 }, "dbo.Snake", "id");

            Assert.That((merge.Inserted, merge.Updated), Is.EqualTo((1, 1)));
            Assert.That(await _session.ExecuteScalarAsync<string>("SELECT STRING_AGG(customer_name, ',') FROM dbo.Snake"), Is.EqualTo("b"));
        }
        finally
        {
            DefaultTypeMap.MatchNamesWithUnderscores = before;
        }
    }

    [Test]
    public async Task APropertyOrColumnThatDoesNotExist_Throws()
    {
        var rows = new[] { new Product { Name = "a", Stock = 1 } };

        Assert.Multiple(() =>
        {
            Assert.That(async () => await _session.BulkInsertAsync(new[] { new { Name = "a", Nmae = "typo" } }, "dbo.Products"),
                Throws.ArgumentException.With.Message.Contains("Nmae"));
            Assert.That(async () => await _session.BulkInsertAsync(rows, "dbo.Products", new[] { "Nope" }), Throws.ArgumentException);
            Assert.That(async () => await _session.BulkDeleteAsync(rows, "dbo.Products", new[] { "Nope" }), Throws.ArgumentException);
            Assert.That(async () => await _session.BulkMergeAsync(rows, "dbo.Products", new[] { "Id" }, new[] { "Nope" }), Throws.ArgumentException);
        });
    }

    [Test]
    public async Task HiddenPeriodColumns_AreLeftToTheDatabase()
    {
        await ExecuteAsync(
            "CREATE TABLE dbo.Temporal (Id int NOT NULL PRIMARY KEY, Name nvarchar(50) NOT NULL, " +
            "ValidFrom datetime2 GENERATED ALWAYS AS ROW START HIDDEN, ValidTo datetime2 GENERATED ALWAYS AS ROW END HIDDEN, " +
            "PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)) WITH (SYSTEM_VERSIONING = ON);");
        var rows = new[] { new History { Id = 1, Name = "a" } };

        await _session.BulkInsertAsync(rows, "dbo.Temporal");
        rows[0].Name = "b";
        var merge = await _session.BulkMergeAsync(rows, "dbo.Temporal", new[] { "Id" });

        Assert.That(merge.Updated, Is.EqualTo(1));
    }

    [Test]
    public async Task AJsonText_GoesIntoATextColumn()
    {
        await ExecuteAsync("CREATE TABLE dbo.Documents (Id int NOT NULL PRIMARY KEY, Body nvarchar(max) NOT NULL CHECK (ISJSON(Body) = 1));");
        var row = new { Id = 1, Body = "{\"a\":1}" };

        await _session.BulkInsertAsync(new[] { row }, "dbo.Documents");
        await _session.BulkUpdateAsync(new[] { new { Id = 1, Body = "{\"a\":2}" } }, "dbo.Documents", new[] { "Id" });
        await _session.BulkMergeAsync(new[] { new { Id = 2, Body = "{\"a\":3}" } }, "dbo.Documents", new[] { "Id" });

        Assert.That(await CountAsync("SELECT SUM(CAST(JSON_VALUE(Body, '$.a') AS int)) FROM dbo.Documents"), Is.EqualTo(5));
    }
}

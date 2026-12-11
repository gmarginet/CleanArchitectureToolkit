using System.Diagnostics;
using Cat.Dapper;
using Cat.Dapper.SqlServer;
using Cat.IntegrationTesting.SqlServer.NUnit;

namespace Cat.Dapper.SqlServer.IntegrationTests;

/// <summary>
/// Runs the paging helper against a real SQL Server. The unit tests only check the SQL text.
/// </summary>
[TestFixture]
public class SqlServerPagingIntegrationTests : SqlServerDatabaseTests
{
    private sealed class Item
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";
    }

    private CatDbSession _session = null!;

    [SetUp]
    public async Task SetUp()
    {
        _session = new CatDbSession(new SqlServerConnectionFactory(ConnectionString));
        var connection = await _session.GetConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText =
            "DROP TABLE IF EXISTS dbo.Items; CREATE TABLE dbo.Items (Id int NOT NULL PRIMARY KEY, Name nvarchar(50) NOT NULL); " +
            "INSERT INTO dbo.Items (Id, Name) SELECT TOP 25 ROW_NUMBER() OVER (ORDER BY (SELECT 1)), 'n' FROM sys.all_objects;";
        await command.ExecuteNonQueryAsync();
    }

    [TearDown]
    public void TearDown() => _session.Dispose();

    [Test]
    public async Task QueryPaged_ReadsOnePageAndTheTotal()
    {
        var page = await _session.QueryPagedAsync<Item>("SELECT Id, Name FROM dbo.Items", "Id", 2, 10);

        Assert.That(page.TotalItemCount, Is.EqualTo(25));
        Assert.That(page.TotalPages, Is.EqualTo(3));
        Assert.That(page.PageNumber, Is.EqualTo(2));
        Assert.That(page.List.Select(i => i.Id), Is.EqualTo(Enumerable.Range(11, 10)));
    }

    [Test]
    public async Task QueryPaged_LastPageHoldsTheRest_AndAFilterChangesTheTotal()
    {
        var last = await _session.QueryPagedAsync<Item>("SELECT Id, Name FROM dbo.Items", "Id", 3, 10);
        var filtered = await _session.QueryPagedAsync<Item>("SELECT Id, Name FROM dbo.Items WHERE Id > @Min", "Id DESC", 1, 10, new { Min = 20 });

        Assert.That(last.List, Has.Count.EqualTo(5));
        Assert.That(filtered.TotalItemCount, Is.EqualTo(5));
        Assert.That(filtered.List.Select(i => i.Id), Is.EqualTo(new[] { 25, 24, 23, 22, 21 }));
    }

    [Test]
    public async Task QueryPaged_TakesASemicolonAndCommentsAtTheEnd()
    {
        var page = await _session.QueryPagedAsync<Item>(
            "SELECT Id, [Name] FROM dbo.Items WHERE Name <> N';--'; /* a /* nested */ one */ -- end\r\n", "Id", 1, 10);

        Assert.That(page.TotalItemCount, Is.EqualTo(25));
    }

    [Test]
    public async Task QueryPaged_TakesNamedQueries()
    {
        var page = await _session.QueryPagedAsync<Item>(
            ";WITH high (Id, Name) AS (SELECT Id, Name FROM dbo.Items WHERE Id > @Min), again AS (SELECT * FROM high) SELECT Id, Name FROM again; -- done",
            "Id", 2, 2, new { Min = 20 });

        Assert.That(page.TotalItemCount, Is.EqualTo(5));
        Assert.That(page.List.Select(i => i.Id), Is.EqualTo(new[] { 23, 24 }));
    }

    [Test]
    public async Task QueryPaged_TakesARecursiveQuery()
    {
        var page = await _session.QueryPagedAsync<Item>(
            "WITH numbers (Id) AS (SELECT 1 UNION ALL SELECT Id + 1 FROM numbers WHERE Id < 5) SELECT Id, N'n' AS Name FROM numbers",
            "Id", 1, 3);

        Assert.That(page.TotalItemCount, Is.EqualTo(5));
        Assert.That(page.List.Select(i => i.Id), Is.EqualTo(new[] { 1, 2, 3 }));
    }

    [Test]
    public async Task QueryPaged_StatementThatTheSplitGetsWrong_IsRefusedByTheDatabase()
    {
        await Assert.ThatAsync(
            async () => await _session.QueryPagedAsync<Item>(
                "WITH a AS (SELECT 1 AS Id) b AS (SELECT 2 AS Id) SELECT Id FROM b", "Id", 1, 10),
            Throws.InstanceOf<Microsoft.Data.SqlClient.SqlException>());
    }

    [Test]
    public async Task Execute_SlowerThanTheTimeout_Throws()
    {
        var watch = Stopwatch.StartNew();

        await Assert.ThatAsync(
            async () => await _session.ExecuteAsync("WAITFOR DELAY '00:00:30'", timeoutSeconds: 1),
            Throws.InstanceOf<Microsoft.Data.SqlClient.SqlException>());

        Assert.That(watch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(20)));
    }

    [Test]
    public async Task QueryPaged_SlowerThanTheTimeout_Throws()
    {
        // A SELECT cannot sleep on SQL Server, so the page waits for a lock of another connection.
        using var other = new CatDbSession(new SqlServerConnectionFactory(ConnectionString));
        var transaction = await other.BeginTransactionAsync();
        await other.ExecuteAsync("UPDATE dbo.Items WITH (TABLOCKX) SET Name = N'x'");
        var watch = Stopwatch.StartNew();

        await Assert.ThatAsync(
            async () => await _session.QueryPagedAsync<Item>(
                "SELECT Id, Name FROM dbo.Items WITH (READCOMMITTEDLOCK)", "Id", 1, 10, timeoutSeconds: 1),
            Throws.InstanceOf<Microsoft.Data.SqlClient.SqlException>());

        Assert.That(watch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(20)));
        transaction.Rollback();
    }
}

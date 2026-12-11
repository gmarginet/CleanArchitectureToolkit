using System.Diagnostics;
using Cat.Dapper;
using Cat.Dapper.PostgreSQL;
using Cat.IntegrationTesting.PostgreSQL.NUnit;

namespace Cat.Dapper.PostgreSQL.IntegrationTests;

/// <summary>
/// Runs the paging helper and the timeout against a real PostgreSQL. The unit tests only check the SQL text.
/// </summary>
[TestFixture]
public class PostgreSQLPagingIntegrationTests : PostgreSQLDatabaseTests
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
        _session = new CatDbSession(new PostgreSQLConnectionFactory(ConnectionString));
        var connection = await _session.GetConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText =
            "DROP TABLE IF EXISTS items; CREATE TABLE items (id int PRIMARY KEY, name text NOT NULL); " +
            "INSERT INTO items (id, name) SELECT n, 'n' FROM generate_series(1, 25) AS n;";
        await command.ExecuteNonQueryAsync();
    }

    [TearDown]
    public void TearDown() => _session.Dispose();

    [Test]
    public async Task QueryPaged_ReadsOnePageAndTheTotal()
    {
        var page = await _session.QueryPagedAsync<Item>("SELECT id, name FROM items", "id", 2, 10);

        Assert.That(page.TotalItemCount, Is.EqualTo(25));
        Assert.That(page.List.Select(i => i.Id), Is.EqualTo(Enumerable.Range(11, 10)));
    }

    [Test]
    public async Task QueryPaged_TakesNamedQueries()
    {
        var page = await _session.QueryPagedAsync<Item>(
            ";WITH high AS (SELECT id, name FROM items WHERE id > @Min), top AS MATERIALIZED (SELECT * FROM high) SELECT id, name FROM top; -- done",
            "id", 2, 2, new { Min = 20 });

        Assert.That(page.TotalItemCount, Is.EqualTo(5));
        Assert.That(page.List.Select(i => i.Id), Is.EqualTo(new[] { 23, 24 }));
    }

    [Test]
    public async Task QueryPaged_TakesARecursiveQueryWithSearchAndCycle()
    {
        var page = await _session.QueryPagedAsync<Item>(
            """
            WITH RECURSIVE numbers (id) AS (
                SELECT 1 UNION ALL SELECT id + 1 FROM numbers WHERE id < 5
            ) SEARCH DEPTH FIRST BY id SET "order col" CYCLE id SET is_cycle TO 'Y' DEFAULT 'N' USING path,
            names AS (SELECT id, 'n' AS name FROM numbers)
            SELECT id, name FROM names
            """,
            "id", 1, 3);

        Assert.That(page.TotalItemCount, Is.EqualTo(5));
        Assert.That(page.List.Select(i => i.Id), Is.EqualTo(new[] { 1, 2, 3 }));
    }

    [Test]
    public async Task QueryPaged_StatementThatTheSplitGetsWrong_IsRefusedByTheDatabase()
    {
        await Assert.ThatAsync(
            async () => await _session.QueryPagedAsync<Item>(
                "WITH a AS (SELECT 1 AS id) b AS (SELECT 2 AS id) SELECT id FROM b", "id", 1, 10),
            Throws.InstanceOf<Npgsql.PostgresException>());
    }

    [Test]
    public async Task QueryPaged_NamedQueryThatWrites_IsRefusedAndNothingIsDeleted()
    {
        await Assert.ThatAsync(
            async () => await _session.QueryPagedAsync<Item>(
                "WITH gone AS (DELETE FROM items RETURNING id, name) SELECT id, name FROM gone", "id", 1, 10),
            Throws.ArgumentException);

        Assert.That(await _session.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM items"), Is.EqualTo(25));
    }

    [Test]
    public async Task Execute_SlowerThanTheTimeout_Throws()
    {
        var watch = Stopwatch.StartNew();

        await Assert.ThatAsync(
            async () => await _session.ExecuteAsync("SELECT pg_sleep(30)", timeoutSeconds: 1),
            Throws.InstanceOf<Npgsql.NpgsqlException>());

        Assert.That(watch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(20)));
    }

    [Test]
    public async Task QueryPaged_SlowerThanTheTimeout_Throws()
    {
        var watch = Stopwatch.StartNew();

        await Assert.ThatAsync(
            async () => await _session.QueryPagedAsync<Item>(
                "SELECT 1 AS id, pg_sleep(30)::text AS name", "id", 1, 10, timeoutSeconds: 1),
            Throws.InstanceOf<Npgsql.NpgsqlException>());

        Assert.That(watch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(20)));
    }
}

namespace Cat.Dapper.Tests;

[TestFixture]
public class SqlTextSplitWithTests
{
    private static void AssertSplit(string with, string body, SqlDialect dialect)
    {
        var parts = SqlText.SplitWith(with + body, dialect);

        Assert.Multiple(() =>
        {
            Assert.That(parts.With, Is.EqualTo(with));
            Assert.That(parts.Body, Is.EqualTo(body));
        });
    }

    [TestCase("WITH a AS (SELECT 1 AS Id)", " SELECT Id FROM a")]
    [TestCase("with a as(select 1 as Id)", "select Id from a")]
    [TestCase("-- the open orders\r\n/* header */ WITH a AS (SELECT 1 AS Id)", "\r\nSELECT Id FROM a")]
    [TestCase("WITH a AS (SELECT 1 AS Id), b AS (SELECT Id FROM a)", " SELECT Id FROM b")]
    [TestCase("WITH a AS (SELECT 1 AS Id) /* x */ , /* y */ b AS (SELECT 2 AS Id)", " SELECT Id FROM b")]
    [TestCase("WITH a (Id, Name) AS (SELECT 1, 'x')", " SELECT Id FROM a")]
    [TestCase("WITH a (Id) /* x */ AS (SELECT 1)", " SELECT Id FROM a")]
    [TestCase("WITH a AS (SELECT ')' AS x, [b)] FROM t -- )\r\n)", " SELECT x FROM a")]
    [TestCase("WITH a AS (SELECT N'it''s)' AS x /* ) /* ) */ */)", " SELECT x FROM a")]
    [TestCase("WITH XMLNAMESPACES ('urn:x' AS ns), a AS (SELECT 1 AS Id)", " SELECT Id FROM a")]
    [TestCase("WITH XMLNAMESPACES ('urn:x' AS ns)", " SELECT 1 AS Id")]
    [TestCase("WITH a AS (SELECT 1 AS Id)", " (SELECT Id FROM a) UNION (SELECT 2)")]
    public void SplitWith_SqlServer(string with, string body) => AssertSplit(with, body, SqlDialect.SqlServer);

    [TestCase("WITH RECURSIVE a (n) AS (SELECT 1 UNION ALL SELECT n + 1 FROM a WHERE n < 3)", " SELECT n FROM a")]
    [TestCase("WITH a AS (SELECT $$)$$ AS x, $q$ ) $q$ AS y, E'it\\')' AS z)", " SELECT x FROM a")]
    [TestCase("WITH a AS (SELECT id FROM t WHERE id = $1 AND x$ = $2)", " SELECT id FROM a")]
    [TestCase("WITH a AS NOT MATERIALIZED (SELECT 1 AS id)", " SELECT id FROM a")]
    [TestCase("WITH RECURSIVE a AS (SELECT 1 AS id) SEARCH DEPTH FIRST BY id, name SET ordercol", " SELECT id FROM a")]
    [TestCase("WITH RECURSIVE a AS (SELECT 1 AS id) CYCLE id SET is_cycle TO 'Y' DEFAULT 'N' USING path", " SELECT id FROM a")]
    [TestCase("WITH RECURSIVE a AS (SELECT 1 AS id) SEARCH BREADTH FIRST BY id SET \"order col\" CYCLE id SET c USING \"the path\", b AS (SELECT 2 AS id)", " SELECT id FROM b")]
    [TestCase("WITH a AS (SELECT t.update, max(x) update, \"delete\" FROM t FOR UPDATE)", " SELECT 1 AS id FROM a")]
    [TestCase("WITH a (update, merge) AS (SELECT 1, 2)", " SELECT 1 AS id FROM a")]
    public void SplitWith_PostgreSQL(string with, string body) => AssertSplit(with, body, SqlDialect.PostgreSQL);

    [TestCase("WITH a AS (SELECT 'it\\')' AS x, `b)` FROM t # )\n)", " SELECT x FROM a")]
    [TestCase("WITH RECURSIVE a (n) AS (SELECT 1 UNION ALL SELECT n + 1 FROM a WHERE n < 3)", " SELECT n FROM a")]
    public void SplitWith_MySql(string with, string body) => AssertSplit(with, body, SqlDialect.MySql);

    [TestCase("SqlServer")]
    [TestCase("PostgreSQL")]
    [TestCase("MySql")]
    public void SplitWith_SemicolonInFront_LeavesItOut(string dialect)
    {
        var parts = SqlText.SplitWith(";WITH a AS (SELECT 1 AS Id) SELECT Id FROM a", Enum.Parse<SqlDialect>(dialect));

        Assert.That(parts.With, Is.EqualTo("WITH a AS (SELECT 1 AS Id)"));
    }

    [TestCase("SELECT Id FROM a")]
    [TestCase("SELECT Id FROM a WITH (NOLOCK)")]
    [TestCase("WITHDRAWN")]
    [TestCase("-- WITH a AS (SELECT 1)\r\nSELECT 1")]
    [TestCase("WITH a AS (SELECT 1)")]
    [TestCase("WITH a AS (SELECT 1 SELECT 1")]
    [TestCase("WITH a AS (SELECT 'open) SELECT 1")]
    [TestCase("")]
    public void SplitWith_NothingToSplit_KeepsTheStatementAsTheBody(string statement)
    {
        var parts = SqlText.SplitWith(statement, SqlDialect.SqlServer);

        Assert.Multiple(() =>
        {
            Assert.That(parts.With, Is.Empty);
            Assert.That(parts.Body, Is.EqualTo(statement));
        });
    }

    [TestCase("WITH a AS (DELETE FROM t RETURNING *) SELECT * FROM a")]
    [TestCase("WITH a AS (SELECT 1), b AS (insert INTO t VALUES (1) RETURNING *) SELECT * FROM b")]
    [TestCase("WITH a AS MATERIALIZED (/* x */ UPDATE t SET x = 1 RETURNING *) SELECT * FROM a")]
    [TestCase("WITH a AS (MERGE INTO t USING s ON t.id = s.id WHEN MATCHED THEN DELETE RETURNING *) SELECT * FROM a")]
    [TestCase("WITH a AS (WITH b AS (SELECT 1) DELETE FROM t RETURNING *) SELECT * FROM a")]
    public void SplitWith_PostgreSQLNamedQueryThatWrites_Throws(string statement)
    {
        Assert.That(() => SqlText.SplitWith(statement, SqlDialect.PostgreSQL), Throws.ArgumentException);
    }
}

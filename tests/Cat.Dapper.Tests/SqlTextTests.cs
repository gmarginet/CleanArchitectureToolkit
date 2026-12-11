namespace Cat.Dapper.Tests;

[TestFixture]
public class SqlTextTests
{
    private static string Trim(string sql, SqlDialect dialect) => SqlText.TrimStatementEnd(sql, dialect);

    [TestCase("SELECT 1;", "SELECT 1")]
    [TestCase("SELECT 1 ; ;\r\n", "SELECT 1")]
    [TestCase("SELECT 1 -- all of it", "SELECT 1")]
    [TestCase("SELECT 1; -- done\r\n-- really done\r\n", "SELECT 1")]
    [TestCase("SELECT 1 /* end */ ;", "SELECT 1")]
    [TestCase("SELECT 1 /* a /* nested */ comment; */", "SELECT 1")]
    [TestCase("/*+ hint */ SELECT /* keep */ 1; SELECT 2", "/*+ hint */ SELECT /* keep */ 1; SELECT 2")]
    [TestCase("SELECT '--;' AS [a;--]]b], \"c--\" FROM t;", "SELECT '--;' AS [a;--]]b], \"c--\" FROM t")]
    [TestCase("SELECT N'it''s; -- here'", "SELECT N'it''s; -- here'")]
    public void TrimStatementEnd_SqlServer(string sql, string expected)
    {
        Assert.That(Trim(sql, SqlDialect.SqlServer), Is.EqualTo(expected));
    }

    [TestCase("SELECT $$a;--$$;", "SELECT $$a;--$$")]
    [TestCase("SELECT $tag$ $$ ; -- $tag$ -- end", "SELECT $tag$ $$ ; -- $tag$")]
    [TestCase("SELECT a$b$ FROM t; -- $b$", "SELECT a$b$ FROM t")]
    [TestCase("SELECT $1; -- x", "SELECT $1")]
    [TestCase("SELECT E'it\\'s; --' ;", "SELECT E'it\\'s; --'")]
    [TestCase("SELECT 'C:\\' ;", "SELECT 'C:\\'")]
    [TestCase("SELECT 1 /* a /* b */ c */", "SELECT 1")]
    [TestCase("SELECT \"a--;\" FROM t # 1;", "SELECT \"a--;\" FROM t # 1")]
    public void TrimStatementEnd_PostgreSQL(string sql, string expected)
    {
        Assert.That(Trim(sql, SqlDialect.PostgreSQL), Is.EqualTo(expected));
    }

    [TestCase("SELECT `a;--#` FROM t;", "SELECT `a;--#` FROM t")]
    [TestCase("SELECT 'it\\'s; #' ; # end", "SELECT 'it\\'s; #'")]
    [TestCase("SELECT \"say \\\"hi\\\" --\" ;", "SELECT \"say \\\"hi\\\" --\"")]
    [TestCase("SELECT 1--1", "SELECT 1--1")]
    [TestCase("SELECT 1 -- 1", "SELECT 1")]
    [TestCase("SELECT 1 /* a /* b */;", "SELECT 1")]
    [TestCase("SELECT 1 /*! FOR UPDATE */;", "SELECT 1 /*! FOR UPDATE */")]
    public void TrimStatementEnd_MySql(string sql, string expected)
    {
        Assert.That(Trim(sql, SqlDialect.MySql), Is.EqualTo(expected));
    }

    [TestCase("SELECT 'open ;")]
    [TestCase("SELECT 1 /* open ;")]
    public void TrimStatementEnd_QuoteOrCommentThatNeverCloses_LeavesTheTextAlone(string sql)
    {
        Assert.That(Trim(sql, SqlDialect.SqlServer), Is.EqualTo(sql));
    }
}

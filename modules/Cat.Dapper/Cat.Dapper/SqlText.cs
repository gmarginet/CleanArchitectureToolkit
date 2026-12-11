using System;

namespace Cat.Dapper;

/// <summary>
/// The database that a SQL text is written for. It decides how quotes and comments are read.
/// </summary>
internal enum SqlDialect
{
    SqlServer,
    PostgreSQL,
    MySql,
}

/// <summary>
/// Reads SQL text far enough to tell code apart from quotes and comments.
/// </summary>
internal static class SqlText
{
    /// <summary>
    /// Removes the semicolons, comments and white space at the end of a statement, so it can be wrapped or extended.
    /// Everything before the last piece of code stays as it is. A text with a quote or a block comment that never
    /// closes comes back unchanged, so the database reports the mistake.
    /// </summary>
    internal static string TrimStatementEnd(string sql, SqlDialect dialect)
    {
        var end = 0;
        var i = 0;
        while (i < sql.Length)
        {
            var c = sql[i];

            if (char.IsWhiteSpace(c) || c == ';')
            {
                i++;
                continue;
            }

            if (StartsLineComment(sql, i, dialect))
            {
                i = EndOfLine(sql, i, dialect);
                continue;
            }

            var isCode = true;
            int next;
            if (c == '/' && At(sql, i + 1) == '*')
            {
                // MySQL runs the text of a comment that starts with /*!, so that one is code.
                isCode = dialect == SqlDialect.MySql && At(sql, i + 2) == '!';
                next = EndOfBlockComment(sql, i, dialect);
            }
            else if (c == '\'' || c == '"')
            {
                next = EndOfQuote(sql, i, c, UsesBackslash(sql, i, dialect));
            }
            else if (c == '`' && dialect == SqlDialect.MySql)
            {
                next = EndOfQuote(sql, i, '`', false);
            }
            else if (c == '[' && dialect == SqlDialect.SqlServer)
            {
                next = EndOfQuote(sql, i, ']', false);
            }
            else if (c == '$' && dialect == SqlDialect.PostgreSQL && !IsWordCharacter(At(sql, i - 1)))
            {
                next = EndOfDollarQuote(sql, i);
            }
            else
            {
                next = i + 1;
            }

            if (next < 0) return sql;
            i = next;
            if (isCode) end = i;
        }

        return sql.Substring(0, end);
    }

    private static char At(string sql, int index) => index >= 0 && index < sql.Length ? sql[index] : '\0';

    private static bool IsWordCharacter(char c) => char.IsLetterOrDigit(c) || c == '_' || c == '$';

    private static bool StartsLineComment(string sql, int i, SqlDialect dialect)
    {
        if (dialect == SqlDialect.MySql)
        {
            if (sql[i] == '#') return true;

            // MySQL needs a space or a control character after the two dashes, so 1--1 stays a calculation.
            var after = At(sql, i + 2);
            return sql[i] == '-' && At(sql, i + 1) == '-' && (after == '\0' || char.IsWhiteSpace(after) || char.IsControl(after));
        }

        return sql[i] == '-' && At(sql, i + 1) == '-';
    }

    private static int EndOfLine(string sql, int i, SqlDialect dialect)
    {
        while (i < sql.Length && sql[i] != '\n' && !(sql[i] == '\r' && dialect != SqlDialect.MySql)) i++;
        return i;
    }

    // SQL Server and PostgreSQL nest block comments, MySQL does not.
    private static int EndOfBlockComment(string sql, int i, SqlDialect dialect)
    {
        var depth = 1;
        i += 2;
        while (i < sql.Length)
        {
            if (sql[i] == '*' && At(sql, i + 1) == '/')
            {
                i += 2;
                if (--depth == 0) return i;
            }
            else if (sql[i] == '/' && At(sql, i + 1) == '*' && dialect != SqlDialect.MySql)
            {
                i += 2;
                depth++;
            }
            else
            {
                i++;
            }
        }

        return -1;
    }

    // MySQL escapes with a backslash in every string. PostgreSQL only does so in a string such as E'it\'s'.
    private static bool UsesBackslash(string sql, int i, SqlDialect dialect)
    {
        if (dialect == SqlDialect.MySql) return true;
        if (dialect != SqlDialect.PostgreSQL || sql[i] != '\'') return false;

        var prefix = At(sql, i - 1);
        return (prefix == 'e' || prefix == 'E') && !IsWordCharacter(At(sql, i - 2));
    }

    // A closing character that is doubled stands for itself.
    private static int EndOfQuote(string sql, int i, char closing, bool backslash)
    {
        i++;
        while (i < sql.Length)
        {
            if (backslash && sql[i] == '\\')
            {
                i += 2;
            }
            else if (sql[i] != closing)
            {
                i++;
            }
            else if (At(sql, i + 1) == closing)
            {
                i += 2;
            }
            else
            {
                return i + 1;
            }
        }

        return -1;
    }

    // $$ text $$ or $tag$ text $tag$. A $ that is not followed by a tag and a second $ is plain code, such as $1.
    private static int EndOfDollarQuote(string sql, int i)
    {
        var j = i + 1;
        while (j < sql.Length && (char.IsLetter(sql[j]) || sql[j] == '_' || (j > i + 1 && char.IsDigit(sql[j])))) j++;
        if (At(sql, j) != '$') return i + 1;

        var tag = sql.Substring(i, j - i + 1);
        var close = sql.IndexOf(tag, j + 1, StringComparison.Ordinal);
        return close < 0 ? -1 : close + tag.Length;
    }
}

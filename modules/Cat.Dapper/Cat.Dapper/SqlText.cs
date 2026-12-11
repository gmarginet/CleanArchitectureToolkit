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

            var next = EndOfPiece(sql, i, dialect, out var isCode);
            if (next < 0) return sql;
            i = next;
            if (isCode) end = i;
        }

        return sql.Substring(0, end);
    }

    /// <summary>
    /// Splits a statement that starts with <c>WITH</c> into the named queries and the query behind them, so a helper can
    /// put the named queries in front of a query of its own. The statement must be trimmed with
    /// <see cref="TrimStatementEnd"/> first. A statement that does not start with <c>WITH</c>, or that has no query behind
    /// the named queries, comes back with an empty first part, so the database reports the mistake.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown on PostgreSQL when a named query writes to the database.</exception>
    internal static (string With, string Body) SplitWith(string statement, SqlDialect dialect)
    {
        var none = (string.Empty, statement);

        var piece = NextCode(statement, 0, dialect);
        var semicolonInFront = false;
        while (piece.Is(statement, ";"))
        {
            semicolonInFront = true;
            piece = NextCode(statement, piece.End, dialect);
        }

        if (!piece.Is(statement, "WITH")) return none;

        // An empty statement is an error on MySQL, so the semicolon of ;WITH does not go along.
        var start = semicolonInFront ? piece.Start : 0;

        var depth = 0;
        var inNamedQuery = false;
        var hasOwnWith = false;
        var previous = piece;
        for (piece = NextCode(statement, piece.End, dialect); piece.Start >= 0; piece = NextCode(statement, piece.End, dialect))
        {
            if (piece.Is(statement, "("))
            {
                // Only the bracket behind AS holds a named query. The other one is a list of column names.
                if (depth == 0)
                {
                    inNamedQuery = previous.Is(statement, "AS") || previous.Is(statement, "MATERIALIZED");
                    hasOwnWith = NextCode(statement, piece.End, dialect).Is(statement, "WITH");
                }

                depth++;
            }
            else if (piece.Is(statement, ")"))
            {
                depth--;
                if (depth == 0)
                {
                    var last = piece;
                    var next = SkipSearchAndCycle(statement, ref last, dialect);
                    if (next.Start < 0) return none;

                    if (!next.Is(statement, ",") && !next.Is(statement, "AS"))
                    {
                        return (statement.Substring(start, last.End - start), statement.Substring(last.End));
                    }

                    piece = last;
                }
            }

            if (dialect == SqlDialect.PostgreSQL && depth == 1 && inNamedQuery && Writes(statement, previous, piece, hasOwnWith))
            {
                throw new ArgumentException(
                    "A named query behind WITH may only read. A paged query runs the WITH part twice, so it would write twice.",
                    "sql");
            }

            previous = piece;
        }

        return none;
    }

    // The first word of a named query, or the first word behind its own WITH part. A name such as update
    // is allowed elsewhere in a query.
    private static bool Writes(string sql, Piece previous, Piece piece, bool hasOwnWith) =>
        (previous.Is(sql, "(") || (hasOwnWith && previous.Is(sql, ")"))) &&
        (piece.Is(sql, "INSERT") || piece.Is(sql, "UPDATE") || piece.Is(sql, "DELETE") || piece.Is(sql, "MERGE"));

    // PostgreSQL allows SEARCH ... SET name and CYCLE ... USING name behind a named query.
    private static Piece SkipSearchAndCycle(string sql, ref Piece last, SqlDialect dialect)
    {
        var next = NextCode(sql, last.End, dialect);
        while (dialect == SqlDialect.PostgreSQL && (next.Is(sql, "SEARCH") || next.Is(sql, "CYCLE")))
        {
            var marker = next.Is(sql, "SEARCH") ? "SET" : "USING";
            while (next.Start >= 0 && !next.Is(sql, marker)) next = NextCode(sql, next.End, dialect);
            if (next.Start < 0) return next;

            last = NextCode(sql, next.End, dialect);
            if (last.Start < 0) return last;

            next = NextCode(sql, last.End, dialect);
        }

        return next;
    }

    // The next word, quoted text or character of code. White space and comments are skipped.
    private static Piece NextCode(string sql, int i, SqlDialect dialect)
    {
        while (i < sql.Length)
        {
            if (char.IsWhiteSpace(sql[i]))
            {
                i++;
                continue;
            }

            // A word never starts with $, because on PostgreSQL that can be the start of a dollar quote.
            if (sql[i] != '$' && IsWordCharacter(sql[i]))
            {
                var end = i + 1;
                while (end < sql.Length && IsWordCharacter(sql[end])) end++;
                return new Piece(i, end);
            }

            var next = EndOfPiece(sql, i, dialect, out var isCode);
            if (next < 0) break;
            if (isCode) return new Piece(i, next);
            i = next;
        }

        return new Piece(-1, -1);
    }

    // The end of the comment, quote or single character that starts at i, or -1 for one that never closes.
    private static int EndOfPiece(string sql, int i, SqlDialect dialect, out bool isCode)
    {
        var c = sql[i];
        isCode = true;

        if (StartsLineComment(sql, i, dialect))
        {
            isCode = false;
            return EndOfLine(sql, i, dialect);
        }

        if (c == '/' && At(sql, i + 1) == '*')
        {
            // MySQL runs the text of a comment that starts with /*!, so that one is code.
            isCode = dialect == SqlDialect.MySql && At(sql, i + 2) == '!';
            return EndOfBlockComment(sql, i, dialect);
        }

        if (c == '\'' || c == '"') return EndOfQuote(sql, i, c, UsesBackslash(sql, i, dialect));
        if (c == '`' && dialect == SqlDialect.MySql) return EndOfQuote(sql, i, '`', false);
        if (c == '[' && dialect == SqlDialect.SqlServer) return EndOfQuote(sql, i, ']', false);
        if (c == '$' && dialect == SqlDialect.PostgreSQL && !IsWordCharacter(At(sql, i - 1))) return EndOfDollarQuote(sql, i);

        return i + 1;
    }

    private readonly struct Piece
    {
        internal Piece(int start, int end)
        {
            Start = start;
            End = end;
        }

        /// <summary>The position of the piece, or -1 when the text has no more code.</summary>
        internal int Start { get; }

        internal int End { get; }

        internal bool Is(string sql, string text) =>
            Start >= 0 && End - Start == text.Length && string.Compare(sql, Start, text, 0, text.Length, StringComparison.OrdinalIgnoreCase) == 0;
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

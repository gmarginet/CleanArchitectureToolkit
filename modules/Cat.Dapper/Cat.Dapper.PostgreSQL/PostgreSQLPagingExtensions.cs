using System;
using System.Threading;
using System.Threading.Tasks;
using Cat.Dapper.Abstractions;
using Cat.Responses;
using Cat.Responses.Abstractions;
using Dapper;

namespace Cat.Dapper.PostgreSQL;

/// <summary>
/// Paging with plain SQL on PostgreSQL, with the same result as the paging of <c>Cat.EFCore.Queries</c>.
/// </summary>
public static class PostgreSQLPagingExtensions
{
    /// <summary>
    /// Counts all rows, then reads one page of them, in one round trip to the database.
    /// </summary>
    /// <remarks>
    /// Give the statement without an <c>ORDER BY</c>, because the helper wraps it to count the rows and adds the order itself.
    /// Every column needs a name of its own, and the statement may start with <c>WITH</c>.
    /// The helper puts that part in front of the count query and of the page query, so the database runs it twice.
    /// A named query there may only read.
    /// A semicolon or a comment at the end is removed from the copy of the statement that runs.
    /// Pass values through <paramref name="param"/>. The <paramref name="sql"/> and <paramref name="orderBy"/> are added to the SQL text as they are,
    /// so they must be constants of the handler and never come from user input.
    /// </remarks>
    /// <typeparam name="T">The result class. Dapper maps the columns to its properties by name.</typeparam>
    /// <param name="session">The session to run the SQL on.</param>
    /// <param name="sql">A <c>SELECT</c> statement without an <c>ORDER BY</c>, with or without <c>WITH</c> in front of it.</param>
    /// <param name="orderBy">The columns to sort on, such as <c>CreatedAt DESC, Id</c>. Make the order unique, otherwise the pages have no stable order.</param>
    /// <param name="pageNumber">The number of the page to read. The first page is 1.</param>
    /// <param name="pageSize">The maximum number of rows on a page. The method only refuses a size below 1. Set the largest size in the validator of the request, such as <c>InclusiveBetween(1, 100)</c> of Cat.Validators, or a caller can read the whole table.</param>
    /// <param name="param">An object whose properties are the parameters of the SQL, or <c>null</c>.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <param name="timeoutSeconds">The timeout in seconds, or <c>null</c> for the default of Dapper and the driver. 0 means no timeout. Pass it by name.</param>
    /// <returns>The page, with the total row count of the whole statement.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="session"/>, <paramref name="sql"/> or <paramref name="orderBy"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="pageNumber"/> or <paramref name="pageSize"/> is less than 1.</exception>
    /// <exception cref="ArgumentException">Thrown when a named query behind <c>WITH</c> inserts, updates, deletes or merges.</exception>
    public static async Task<ICatPagedList<T>> QueryPagedAsync<T>(
        this ICatDbSession session,
        string sql,
        string orderBy,
        int pageNumber,
        int pageSize,
        object? param = null,
        CancellationToken cancellationToken = default,
        int? timeoutSeconds = null)
    {
        if (session is null) throw new ArgumentNullException(nameof(session));
        if (sql is null) throw new ArgumentNullException(nameof(sql));
        if (orderBy is null) throw new ArgumentNullException(nameof(orderBy));
        if (pageNumber < 1) throw new ArgumentOutOfRangeException(nameof(pageNumber));
        if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize));

        var parameters = new DynamicParameters(param);
        parameters.Add(SkipParameter, CalculateSkip(pageNumber, pageSize));
        parameters.Add(TakeParameter, pageSize);

        var (connection, command) = await session
            .PrepareAsync(BuildSql(sql, orderBy), parameters, cancellationToken, timeoutSeconds)
            .ConfigureAwait(false);

        using var reader = await connection.QueryMultipleAsync(command).ConfigureAwait(false);
        var total = await reader.ReadSingleAsync<int>().ConfigureAwait(false);
        var items = (await reader.ReadAsync<T>().ConfigureAwait(false)).AsList();

        return new CatPagedList<T>(items, pageNumber, pageSize, total);
    }

    internal const string SkipParameter = "CatSkip";

    internal const string TakeParameter = "CatTake";

    // A page far past the end gives an empty page. The long keeps a huge page number from overflowing.
    internal static int CalculateSkip(int pageNumber, int pageSize) =>
        (int)Math.Min((long)(pageNumber - 1) * pageSize, int.MaxValue);

    internal static string BuildSql(string sql, string orderBy)
    {
        // A semicolon or a line comment at the end would break the count query and the ORDER BY.
        var statement = SqlText.TrimStatementEnd(sql, SqlDialect.PostgreSQL);
        var (with, body) = SqlText.SplitWith(statement, SqlDialect.PostgreSQL);
        var count = with.Length == 0 ? string.Empty : with + "\n";
        return $"{count}SELECT COUNT(*) FROM ({body}) AS CatCount;\n" +
            $"{with}{body}\nORDER BY {orderBy}\nLIMIT @{TakeParameter} OFFSET @{SkipParameter};";
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cat.Dapper.Abstractions;
using Microsoft.Data.SqlClient;

namespace Cat.Dapper.SqlServer;

/// <summary>
/// Bulk insert, update, delete and merge on SQL Server, on the connection and the transaction of the session.
/// </summary>
/// <remarks>
/// Rows are objects of the same classes you already use with Dapper. A property belongs to the column that Dapper would read into it,
/// so <c>MatchNamesWithUnderscores</c> and a custom type map count. A column list takes column names or property names and narrows the columns.
/// Each call reads the columns of the target table first. A column that the database fills, such as an identity, a <c>rowversion</c> or a computed
/// or generated column, is never written, and a property that matches no column throws.
/// Table and column names go into the SQL text, so the helpers wrap every name in brackets and refuse a name that holds a bracket.
/// Even so, give them constants of your handler and never user input.
/// The helpers use the transaction of the session when one is running, and none otherwise.
/// A failure without a transaction leaves the batches that were already written.
/// Update, delete and merge fill a temporary table on the connection with <c>SqlBulkCopy</c>, run one statement that joins it to the target, and drop it.
/// </remarks>
public static class SqlServerBulkExtensions
{
    /// <summary>
    /// Copies the rows into the table with <c>SqlBulkCopy</c>. Generated values, such as an identity, are not returned.
    /// </summary>
    /// <remarks>
    /// The copy checks constraints, runs triggers and keeps a given null, as a normal insert does. The database numbers an identity column.
    /// </remarks>
    /// <typeparam name="T">The row class. Its properties belong to the columns as in a query of Dapper.</typeparam>
    /// <param name="session">The session to run on.</param>
    /// <param name="rows">The rows to insert. They are streamed, never copied into a table in memory.</param>
    /// <param name="table">The target table, such as <c>dbo.Orders</c>.</param>
    /// <param name="columns">The columns to copy, or <c>null</c> for every public property.</param>
    /// <param name="batchSize">The number of rows in a batch. 0 sends them all in one batch.</param>
    /// <param name="timeoutSeconds">The timeout of the copy in seconds, or <c>null</c> for the default of 30 seconds. 0 means no timeout.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of copied rows.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="session"/>, <paramref name="rows"/> or <paramref name="table"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when a name is not valid, or a property or a name matches no column.</exception>
    public static async Task<int> BulkInsertAsync<T>(
        this ICatDbSession session,
        IEnumerable<T> rows,
        string table,
        IEnumerable<string>? columns = null,
        int batchSize = 0,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        BulkPlan.Require(session, rows, table);
        var names = BulkPlan.Names(columns, nameof(columns), ValidateColumn);
        SqlServerBulkSql.QuoteName(table);
        if (BulkPlan.IsEmpty(rows)) return 0;

        var (connection, transaction) = await GetSqlAsync(session, cancellationToken).ConfigureAwait(false);
        var target = await ReadTargetAsync(connection, transaction, table, timeoutSeconds, cancellationToken).ConfigureAwait(false);
        var selected = BulkPlan.Insert(typeof(T), names, target, ValidateColumn);
        var mappings = selected.Select((c, i) => new KeyValuePair<int, string>(i, c.Name));
        using var reader = new BulkDataReader<T>(rows, selected);
        await CopyAsync(connection, transaction, reader, table, mappings, TargetOptions, batchSize, timeoutSeconds, cancellationToken)
            .ConfigureAwait(false);
        return reader.RowCount;
    }

    /// <summary>
    /// Copies the rows of a reader into the table with <c>SqlBulkCopy</c>. The column names of the reader are the column names of the table.
    /// A column that the database fills is not copied.
    /// </summary>
    /// <param name="session">The session to run on.</param>
    /// <param name="rows">The reader to copy from. The method does not close it.</param>
    /// <param name="table">The target table, such as <c>dbo.Orders</c>.</param>
    /// <param name="batchSize">The number of rows in a batch. 0 sends them all in one batch.</param>
    /// <param name="timeoutSeconds">The timeout of the copy in seconds, or <c>null</c> for the default of 30 seconds. 0 means no timeout.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of copied rows.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="session"/>, <paramref name="rows"/> or <paramref name="table"/> is <c>null</c>.</exception>
    public static async Task<int> BulkInsertAsync(
        this ICatDbSession session,
        IDataReader rows,
        string table,
        int batchSize = 0,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        if (session is null) throw new ArgumentNullException(nameof(session));
        if (rows is null) throw new ArgumentNullException(nameof(rows));
        if (table is null) throw new ArgumentNullException(nameof(table));
        SqlServerBulkSql.QuoteName(table);

        for (var i = 0; i < rows.FieldCount; i++) ValidateColumn(rows.GetName(i));

        var (connection, transaction) = await GetSqlAsync(session, cancellationToken).ConfigureAwait(false);
        var target = await ReadTargetAsync(connection, transaction, table, timeoutSeconds, cancellationToken).ConfigureAwait(false);
        var mappings = BulkPlan.Reader(rows, target, ValidateColumn).Select(c => new KeyValuePair<int, string>(c.Key, c.Value.Name));
        var copied = 0;
        await CopyAsync(connection, transaction, rows, table, mappings, TargetOptions, batchSize, timeoutSeconds, cancellationToken, c => copied = c)
            .ConfigureAwait(false);
        return copied;
    }

    /// <summary>
    /// Updates the rows of the table that match the given rows on the key columns.
    /// </summary>
    /// <typeparam name="T">The row class. Its properties belong to the columns as in a query of Dapper.</typeparam>
    /// <param name="session">The session to run on.</param>
    /// <param name="rows">The rows with the new values.</param>
    /// <param name="table">The target table, such as <c>dbo.Orders</c>.</param>
    /// <param name="keyColumns">The columns that identify a row.</param>
    /// <param name="updateColumns">The columns to change, or <c>null</c> for every property that is not a key column.</param>
    /// <param name="batchSize">The number of rows in a batch of the copy to the temporary table. 0 sends them all in one batch.</param>
    /// <param name="timeoutSeconds">The timeout in seconds, or <c>null</c> for the default. 0 means no timeout.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of updated rows.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="session"/>, <paramref name="rows"/>, <paramref name="table"/> or <paramref name="keyColumns"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when a name is not valid, a property or a name matches no column, or there is nothing to update.</exception>
    public static async Task<int> BulkUpdateAsync<T>(
        this ICatDbSession session,
        IEnumerable<T> rows,
        string table,
        IEnumerable<string> keyColumns,
        IEnumerable<string>? updateColumns = null,
        int batchSize = 0,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        BulkPlan.Require(session, rows, table);
        if (keyColumns is null) throw new ArgumentNullException(nameof(keyColumns));
        var keyList = BulkPlan.Names(keyColumns, nameof(keyColumns), ValidateColumn)!;
        var updateList = BulkPlan.Names(updateColumns, nameof(updateColumns), ValidateColumn);
        SqlServerBulkSql.QuoteName(table);
        if (BulkPlan.IsEmpty(rows)) return 0;

        var (connection, transaction) = await GetSqlAsync(session, cancellationToken).ConfigureAwait(false);
        var target = await ReadTargetAsync(connection, transaction, table, timeoutSeconds, cancellationToken).ConfigureAwait(false);
        var plan = BulkPlan.Plan(typeof(T), keyList, updateList, false, target, ValidateColumn);
        var staged = plan.Keys.Concat(plan.Update).ToList();
        return await RunStagedAsync(session, rows, staged, table, batchSize, timeoutSeconds, cancellationToken,
            (staging) => SqlServerBulkSql.BuildUpdate(staging, table, plan.KeyNames, plan.UpdateNames),
            async command => await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false)).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the rows of the table that match the given rows on the key columns. It covers a composite key.
    /// </summary>
    /// <typeparam name="T">The row class. Its properties belong to the columns as in a query of Dapper.</typeparam>
    /// <param name="session">The session to run on.</param>
    /// <param name="rows">The rows to delete. Only the key columns are read.</param>
    /// <param name="table">The target table, such as <c>dbo.Orders</c>.</param>
    /// <param name="keyColumns">The columns that identify a row.</param>
    /// <param name="batchSize">The number of rows in a batch of the copy to the temporary table. 0 sends them all in one batch.</param>
    /// <param name="timeoutSeconds">The timeout in seconds, or <c>null</c> for the default. 0 means no timeout.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of deleted rows.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="session"/>, <paramref name="rows"/>, <paramref name="table"/> or <paramref name="keyColumns"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when a name is not valid, or a property or a name matches no column.</exception>
    public static async Task<int> BulkDeleteAsync<T>(
        this ICatDbSession session,
        IEnumerable<T> rows,
        string table,
        IEnumerable<string> keyColumns,
        int batchSize = 0,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        BulkPlan.Require(session, rows, table);
        if (keyColumns is null) throw new ArgumentNullException(nameof(keyColumns));
        var keyList = BulkPlan.Names(keyColumns, nameof(keyColumns), ValidateColumn)!;
        SqlServerBulkSql.QuoteName(table);
        if (BulkPlan.IsEmpty(rows)) return 0;

        var (connection, transaction) = await GetSqlAsync(session, cancellationToken).ConfigureAwait(false);
        var target = await ReadTargetAsync(connection, transaction, table, timeoutSeconds, cancellationToken).ConfigureAwait(false);
        var keys = BulkPlan.Keys(typeof(T), keyList, target, ValidateColumn);
        var keyNames = keys.Select(k => k.Name).ToList();
        return await RunStagedAsync(session, rows, keys, table, batchSize, timeoutSeconds, cancellationToken,
            staging => SqlServerBulkSql.BuildDelete(staging, table, keyNames),
            async command => await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false)).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the rows of the table whose key column holds one of the given values.
    /// </summary>
    /// <typeparam name="TKey">The type of the key values, such as <c>Guid</c> or <c>int</c>.</typeparam>
    /// <param name="session">The session to run on.</param>
    /// <param name="keys">The key values of the rows to delete.</param>
    /// <param name="table">The target table, such as <c>dbo.Orders</c>.</param>
    /// <param name="keyColumn">The name of the key column.</param>
    /// <param name="batchSize">The number of rows in a batch of the copy to the temporary table. 0 sends them all in one batch.</param>
    /// <param name="timeoutSeconds">The timeout in seconds, or <c>null</c> for the default. 0 means no timeout.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of deleted rows.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="session"/>, <paramref name="keys"/>, <paramref name="table"/> or <paramref name="keyColumn"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when a name is not valid.</exception>
    public static async Task<int> BulkDeleteAsync<TKey>(
        this ICatDbSession session,
        IEnumerable<TKey> keys,
        string table,
        string keyColumn,
        int batchSize = 0,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        BulkPlan.Require(session, keys, table);
        if (keyColumn is null) throw new ArgumentNullException(nameof(keyColumn));
        SqlServerBulkSql.QuoteColumn(keyColumn);
        SqlServerBulkSql.QuoteName(table);
        if (BulkPlan.IsEmpty(keys)) return 0;

        var (connection, transaction) = await GetSqlAsync(session, cancellationToken).ConfigureAwait(false);
        var target = await ReadTargetAsync(connection, transaction, table, timeoutSeconds, cancellationToken).ConfigureAwait(false);
        var column = BulkPlan.ValueColumn<TKey>(keyColumn, target);
        return await RunStagedAsync(session, keys, new[] { column }, table, batchSize, timeoutSeconds, cancellationToken,
            staging => SqlServerBulkSql.BuildDelete(staging, table, new[] { column.Name }),
            async command => await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false)).ConfigureAwait(false);
    }

    /// <summary>
    /// Updates the rows that exist and inserts the rows that do not, with one <c>MERGE</c> statement that holds <c>HOLDLOCK</c>.
    /// Rows that are missing from the given set are left alone.
    /// </summary>
    /// <remarks>
    /// Every public property of the row class is a column that is inserted, except a column that the database fills.
    /// With an identity key, the rows that match are updated and the others are inserted, and the database numbers them.
    /// </remarks>
    /// <typeparam name="T">The row class. Its properties belong to the columns as in a query of Dapper.</typeparam>
    /// <param name="session">The session to run on.</param>
    /// <param name="rows">The rows to merge.</param>
    /// <param name="table">The target table, such as <c>dbo.Orders</c>.</param>
    /// <param name="keyColumns">The columns that identify a row.</param>
    /// <param name="updateColumns">The columns to change on a match, or <c>null</c> for every property that is not a key column.</param>
    /// <param name="batchSize">The number of rows in a batch of the copy to the temporary table. 0 sends them all in one batch.</param>
    /// <param name="timeoutSeconds">The timeout in seconds, or <c>null</c> for the default. 0 means no timeout.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of inserted and the number of updated rows.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="session"/>, <paramref name="rows"/>, <paramref name="table"/> or <paramref name="keyColumns"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when a name is not valid, or a property or a name matches no column.</exception>
    public static async Task<CatBulkMergeResult> BulkMergeAsync<T>(
        this ICatDbSession session,
        IEnumerable<T> rows,
        string table,
        IEnumerable<string> keyColumns,
        IEnumerable<string>? updateColumns = null,
        int batchSize = 0,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        BulkPlan.Require(session, rows, table);
        if (keyColumns is null) throw new ArgumentNullException(nameof(keyColumns));
        var keyList = BulkPlan.Names(keyColumns, nameof(keyColumns), ValidateColumn)!;
        var updateList = BulkPlan.Names(updateColumns, nameof(updateColumns), ValidateColumn);
        SqlServerBulkSql.QuoteName(table);
        if (BulkPlan.IsEmpty(rows)) return new CatBulkMergeResult(0, 0);

        var (connection, transaction) = await GetSqlAsync(session, cancellationToken).ConfigureAwait(false);
        var target = await ReadTargetAsync(connection, transaction, table, timeoutSeconds, cancellationToken).ConfigureAwait(false);
        var plan = BulkPlan.Plan(typeof(T), keyList, updateList, true, target, ValidateColumn);
        var insert = BulkPlan.Insert(typeof(T), null, target, ValidateColumn);
        var insertNames = insert.Select(c => c.Name).ToList();
        var staged = insert.Concat(plan.Keys.Where(k => !insertNames.Contains(k.Name))).ToList();
        return await RunStagedAsync(session, rows, staged, table, batchSize, timeoutSeconds, cancellationToken,
            staging => SqlServerBulkSql.BuildMerge(staging, table, plan.KeyNames, insertNames, plan.UpdateNames),
            async command =>
            {
                var inserted = 0;
                var updated = 0;
                using var result = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
                while (await result.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    var action = result.GetString(0);
                    var count = result.GetInt32(1);
                    if (action == "INSERT") inserted = count;
                    else if (action == "UPDATE") updated = count;
                }

                return new CatBulkMergeResult(inserted, updated);
            }).ConfigureAwait(false);
    }

    private static void ValidateColumn(string column) => SqlServerBulkSql.QuoteColumn(column);

    private static async Task<(SqlConnection, SqlTransaction?)> GetSqlAsync(ICatDbSession session, CancellationToken cancellationToken)
    {
        var connection = await session.GetConnectionAsync(cancellationToken).ConfigureAwait(false);
        if (!(connection is SqlConnection sqlConnection))
        {
            throw new InvalidOperationException("The bulk operations need a SqlConnection, and the session gives a " + connection.GetType().Name + ".");
        }

        return (sqlConnection, session.Transaction as SqlTransaction);
    }

    // A normal insert checks constraints, runs triggers and keeps a given null. These options make the copy do the same.
    private const SqlBulkCopyOptions TargetOptions =
        SqlBulkCopyOptions.CheckConstraints | SqlBulkCopyOptions.FireTriggers | SqlBulkCopyOptions.KeepNulls;

    private static async Task<BulkTarget> ReadTargetAsync(
        SqlConnection connection,
        SqlTransaction? transaction,
        string table,
        int? timeoutSeconds,
        CancellationToken cancellationToken)
    {
        using var command = new SqlCommand(SqlServerBulkSql.BuildReadColumns(table), connection, transaction);
        if (timeoutSeconds.HasValue) command.CommandTimeout = timeoutSeconds.Value;
        command.Parameters.AddWithValue("@table", SqlServerBulkSql.QuoteName(table));

        using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        var columns = new List<TableColumn>();
        foreach (DataRow row in reader.GetSchemaTable()!.Rows)
        {
            var filled = row["IsIdentity"] is true || row["IsReadOnly"] is true || row["IsRowVersion"] is true;
            var type = row["IsRowVersion"] is true ? SqlServerBulkSql.RowVersionType
                : row["IsIdentity"] is true ? SqlServerBulkSql.IdentityType
                : null;
            columns.Add(new TableColumn((string)row["ColumnName"], filled, type));
        }

        // SELECT * does not show a hidden column, and the database fills every one of them.
        if (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false))
        {
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                columns.Add(new TableColumn(reader.GetString(0), true));
            }
        }

        return new BulkTarget(table, columns);
    }

    private static async Task CopyAsync(
        SqlConnection connection,
        SqlTransaction? transaction,
        IDataReader reader,
        string table,
        IEnumerable<KeyValuePair<int, string>> mappings,
        SqlBulkCopyOptions options,
        int batchSize,
        int? timeoutSeconds,
        CancellationToken cancellationToken,
        Action<int>? copied = null)
    {
        using var bulkCopy = new SqlBulkCopy(connection, options, transaction)
        {
            DestinationTableName = SqlServerBulkSql.QuoteName(table),
            BatchSize = batchSize,
        };
        if (timeoutSeconds.HasValue) bulkCopy.BulkCopyTimeout = timeoutSeconds.Value;
        foreach (var mapping in mappings) bulkCopy.ColumnMappings.Add(mapping.Key, mapping.Value);

        await bulkCopy.WriteToServerAsync(reader, cancellationToken).ConfigureAwait(false);
        copied?.Invoke((int)Math.Min(bulkCopy.RowsCopied64, int.MaxValue));
    }

    private static async Task<TResult> RunStagedAsync<T, TResult>(
        ICatDbSession session,
        IEnumerable<T> rows,
        IReadOnlyList<BulkColumn> stagedColumns,
        string table,
        int batchSize,
        int? timeoutSeconds,
        CancellationToken cancellationToken,
        Func<string, string> buildStatement,
        Func<SqlCommand, Task<TResult>> execute)
    {
        var (connection, transaction) = await GetSqlAsync(session, cancellationToken).ConfigureAwait(false);
        var staging = SqlServerBulkSql.NewStagingName();
        var names = stagedColumns.Select(c => c.Name).ToList();

        SqlCommand NewCommand(string sql)
        {
            var command = new SqlCommand(sql, connection, transaction);
            if (timeoutSeconds.HasValue) command.CommandTimeout = timeoutSeconds.Value;
            return command;
        }

        var identities = stagedColumns.Where(c => c.DataType == SqlServerBulkSql.IdentityType).Select(c => c.Name).ToList();
        var rowVersions = stagedColumns.Where(c => c.DataType == SqlServerBulkSql.RowVersionType).Select(c => c.Name).ToList();
        using (var create = NewCommand(SqlServerBulkSql.BuildCreateStaging(staging, table, names, identities, rowVersions)))
        {
            await create.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        try
        {
            using (var reader = new BulkDataReader<T>(rows, stagedColumns))
            {
                // KeepIdentity: the key values must arrive as they are.
                var mappings = names.Select((name, i) => new KeyValuePair<int, string>(i, name));
                await CopyAsync(connection, transaction, reader, staging, mappings, SqlBulkCopyOptions.KeepIdentity, batchSize, timeoutSeconds, cancellationToken)
                    .ConfigureAwait(false);
            }

            using var statement = NewCommand(buildStatement(staging));
            return await execute(statement).ConfigureAwait(false);
        }
        finally
        {
            try
            {
                using var drop = NewCommand(SqlServerBulkSql.BuildDropStaging(staging));
                drop.ExecuteNonQuery();
            }
            catch (DbException)
            {
                // The original error is the one that matters. A rolled back transaction has already removed the table.
            }
        }
    }
}

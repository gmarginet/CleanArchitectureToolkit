using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cat.Dapper.Abstractions;
using Npgsql;

namespace Cat.Dapper.PostgreSQL;

/// <summary>
/// Bulk insert, update, delete and merge on PostgreSQL, on the connection and the transaction of the session.
/// </summary>
/// <remarks>
/// Rows are objects of the same classes you already use with Dapper. A property belongs to the column that Dapper would read into it,
/// so <c>MatchNamesWithUnderscores</c> and a custom type map count. A column list takes column names or property names and narrows the columns.
/// Each call reads the columns of the target table first. A column that the database fills, such as an identity, a <c>rowversion</c> or a computed
/// or generated column, is never written, and a property that matches no column throws.
/// Table and column names go into the SQL text, so the helpers wrap every name in double quotes and refuse a name that holds a quote.
/// A quoted table name is case sensitive on PostgreSQL, and the column names come from the table. Even so, give the helpers constants of your handler and never user input.
/// The helpers use the transaction of the session when one is running, and none otherwise.
/// A failure without a transaction leaves the batches that were already written.
/// Insert streams the rows with a binary <c>COPY</c>. The .NET type of a property must match the type of the column, such as <see cref="Guid"/> for <c>uuid</c>,
/// <see cref="int"/> for <c>integer</c> and a <see cref="DateTime"/> of kind Utc for <c>timestamptz</c>. A <c>jsonb</c> column takes a <see cref="string"/> with the JSON. An enum is written as its number.
/// Update, delete and merge fill a temporary table with <c>COPY</c> and run one statement that joins it to the target.
/// </remarks>
public static class PostgreSQLBulkExtensions
{
    /// <summary>
    /// Copies the rows into the table with a binary <c>COPY</c>. Generated values, such as an identity, are not returned.
    /// </summary>
    /// <typeparam name="T">The row class. Its properties belong to the columns as in a query of Dapper.</typeparam>
    /// <param name="session">The session to run on.</param>
    /// <param name="rows">The rows to insert. They are streamed, never copied into a table in memory.</param>
    /// <param name="table">The target table, such as <c>public.Orders</c>.</param>
    /// <param name="columns">The columns to copy, or <c>null</c> for every public property. A column that the database fills is left out.</param>
    /// <param name="batchSize">The number of rows in one <c>COPY</c>. 0 sends them all in one.</param>
    /// <param name="timeoutSeconds">The timeout of the copy in seconds, or <c>null</c> for the default. 0 means no timeout.</param>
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
        PostgreSQLBulkSql.QuoteName(table);
        if (BulkPlan.IsEmpty(rows)) return 0;

        var (connection, transaction) = await GetNpgsqlAsync(session, cancellationToken).ConfigureAwait(false);
        var target = await ReadTargetAsync(connection, transaction, table, timeoutSeconds, cancellationToken).ConfigureAwait(false);
        var selected = BulkPlan.Insert(typeof(T), names, target, ValidateColumn);
        using var source = new EnumerableRowSource<T>(rows, selected);
        return await CopyAsync(connection, source, table, selected.Select(c => c.Name).ToList(), selected.Select(c => c.DataType).ToList(),
                batchSize, timeoutSeconds, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Copies the rows of a reader into the table with a binary <c>COPY</c>. The column names of the reader are the column names of the table.
    /// A column that the database fills is not copied.
    /// </summary>
    /// <param name="session">The session to run on.</param>
    /// <param name="rows">The reader to copy from. The method does not close it.</param>
    /// <param name="table">The target table, such as <c>public.Orders</c>.</param>
    /// <param name="batchSize">The number of rows in one <c>COPY</c>. 0 sends them all in one.</param>
    /// <param name="timeoutSeconds">The timeout of the copy in seconds, or <c>null</c> for the default. 0 means no timeout.</param>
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
        PostgreSQLBulkSql.QuoteName(table);

        for (var i = 0; i < rows.FieldCount; i++) ValidateColumn(rows.GetName(i));

        var (connection, transaction) = await GetNpgsqlAsync(session, cancellationToken).ConfigureAwait(false);
        var target = await ReadTargetAsync(connection, transaction, table, timeoutSeconds, cancellationToken).ConfigureAwait(false);
        var columns = BulkPlan.Reader(rows, target, ValidateColumn);
        using var source = new ReaderRowSource(rows, columns.Select(c => c.Key).ToList());
        return await CopyAsync(connection, source, table, columns.Select(c => c.Value.Name).ToList(), columns.Select(c => c.Value.DataType).ToList(),
                batchSize, timeoutSeconds, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Updates the rows of the table that match the given rows on the key columns.
    /// </summary>
    /// <typeparam name="T">The row class. Its properties belong to the columns as in a query of Dapper.</typeparam>
    /// <param name="session">The session to run on.</param>
    /// <param name="rows">The rows with the new values.</param>
    /// <param name="table">The target table, such as <c>public.Orders</c>.</param>
    /// <param name="keyColumns">The columns that identify a row.</param>
    /// <param name="updateColumns">The columns to change, or <c>null</c> for every property that is not a key column.</param>
    /// <param name="batchSize">The number of rows in one <c>COPY</c> to the temporary table. 0 sends them all in one.</param>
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
        PostgreSQLBulkSql.QuoteName(table);
        if (BulkPlan.IsEmpty(rows)) return 0;

        var (connection, transaction) = await GetNpgsqlAsync(session, cancellationToken).ConfigureAwait(false);
        var target = await ReadTargetAsync(connection, transaction, table, timeoutSeconds, cancellationToken).ConfigureAwait(false);
        var plan = BulkPlan.Plan(typeof(T), keyList, updateList, false, target, ValidateColumn);
        var staged = plan.Keys.Concat(plan.Update).ToList();
        return await RunStagedAsync(session, rows, staged, table, batchSize, timeoutSeconds, cancellationToken,
            staging => PostgreSQLBulkSql.BuildUpdate(staging, table, plan.KeyNames, plan.UpdateNames),
            async command => await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false)).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the rows of the table that match the given rows on the key columns. It covers a composite key.
    /// </summary>
    /// <typeparam name="T">The row class. Its properties belong to the columns as in a query of Dapper.</typeparam>
    /// <param name="session">The session to run on.</param>
    /// <param name="rows">The rows to delete. Only the key columns are read.</param>
    /// <param name="table">The target table, such as <c>public.Orders</c>.</param>
    /// <param name="keyColumns">The columns that identify a row.</param>
    /// <param name="batchSize">The number of rows in one <c>COPY</c> to the temporary table. 0 sends them all in one.</param>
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
        PostgreSQLBulkSql.QuoteName(table);
        if (BulkPlan.IsEmpty(rows)) return 0;

        var (connection, transaction) = await GetNpgsqlAsync(session, cancellationToken).ConfigureAwait(false);
        var target = await ReadTargetAsync(connection, transaction, table, timeoutSeconds, cancellationToken).ConfigureAwait(false);
        var keys = BulkPlan.Keys(typeof(T), keyList, target, ValidateColumn);
        var keyNames = keys.Select(k => k.Name).ToList();
        return await RunStagedAsync(session, rows, keys, table, batchSize, timeoutSeconds, cancellationToken,
            staging => PostgreSQLBulkSql.BuildDelete(staging, table, keyNames),
            async command => await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false)).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the rows of the table whose key column holds one of the given values.
    /// </summary>
    /// <typeparam name="TKey">The type of the key values, such as <c>Guid</c> or <c>int</c>. It must match the type of the column.</typeparam>
    /// <param name="session">The session to run on.</param>
    /// <param name="keys">The key values of the rows to delete.</param>
    /// <param name="table">The target table, such as <c>public.Orders</c>.</param>
    /// <param name="keyColumn">The name of the key column.</param>
    /// <param name="batchSize">The number of rows in one <c>COPY</c> to the temporary table. 0 sends them all in one.</param>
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
        PostgreSQLBulkSql.QuoteColumn(keyColumn);
        PostgreSQLBulkSql.QuoteName(table);
        if (BulkPlan.IsEmpty(keys)) return 0;

        var (connection, transaction) = await GetNpgsqlAsync(session, cancellationToken).ConfigureAwait(false);
        var target = await ReadTargetAsync(connection, transaction, table, timeoutSeconds, cancellationToken).ConfigureAwait(false);
        var column = BulkPlan.ValueColumn<TKey>(keyColumn, target);
        return await RunStagedAsync(session, keys, new[] { column }, table, batchSize, timeoutSeconds, cancellationToken,
            staging => PostgreSQLBulkSql.BuildDelete(staging, table, new[] { column.Name }),
            async command => await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false)).ConfigureAwait(false);
    }

    /// <summary>
    /// Updates the rows that exist and inserts the rows that do not, with one <c>INSERT ... ON CONFLICT DO UPDATE</c> statement.
    /// Rows that are missing from the given set are left alone.
    /// </summary>
    /// <remarks>
    /// The key columns need a unique constraint or a unique index, because <c>ON CONFLICT</c> uses it.
    /// The given rows must not hold the same key twice, because PostgreSQL refuses to change a row twice in one statement.
    /// Every public property of the row class is a column that is inserted, except a column that the database fills.
    /// With a key that the database fills, such as an identity, one statement with <c>UPDATE</c> and <c>INSERT</c> updates the rows that match
    /// and inserts the others, and the database numbers them. On a partitioned table the counts can be off when another transaction writes the same key.
    /// </remarks>
    /// <typeparam name="T">The row class. Its properties belong to the columns as in a query of Dapper.</typeparam>
    /// <param name="session">The session to run on.</param>
    /// <param name="rows">The rows to merge.</param>
    /// <param name="table">The target table, such as <c>public.Orders</c>.</param>
    /// <param name="keyColumns">The columns that identify a row.</param>
    /// <param name="updateColumns">The columns to change on a match, or <c>null</c> for every property that is not a key column.</param>
    /// <param name="batchSize">The number of rows in one <c>COPY</c> to the temporary table. 0 sends them all in one.</param>
    /// <param name="timeoutSeconds">The timeout in seconds, or <c>null</c> for the default. 0 means no timeout.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of inserted and the number of updated rows.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the key is filled by the database and two rows hold the key of the same existing row.</exception>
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
        PostgreSQLBulkSql.QuoteName(table);
        if (BulkPlan.IsEmpty(rows)) return new CatBulkMergeResult(0, 0);

        var (connection, transaction) = await GetNpgsqlAsync(session, cancellationToken).ConfigureAwait(false);
        var target = await ReadTargetAsync(connection, transaction, table, timeoutSeconds, cancellationToken).ConfigureAwait(false);
        var plan = BulkPlan.Plan(typeof(T), keyList, updateList, true, target, ValidateColumn);
        var insert = BulkPlan.Insert(typeof(T), null, target, ValidateColumn);
        var insertNames = insert.Select(c => c.Name).ToList();
        var staged = insert.Concat(plan.Keys.Where(k => !insertNames.Contains(k.Name))).ToList();

        // A key that the database fills is not inserted, so ON CONFLICT would never find a row that matches.
        var filledKey = plan.Keys.Any(k => k.DatabaseFilled);
        // A partitioned table refuses xmax, so the rows that exist are counted instead.
        var countsExisting = filledKey || target.Partitioned;
        var stagingName = string.Empty;

        return await RunStagedAsync(session, rows, staged, table, batchSize, timeoutSeconds, cancellationToken,
            staging =>
            {
                stagingName = staging;
                if (filledKey) return PostgreSQLBulkSql.BuildMergeByKey(staging, table, plan.KeyNames, insertNames, plan.UpdateNames);
                return target.Partitioned
                    ? PostgreSQLBulkSql.BuildMergeCounted(staging, table, plan.KeyNames, insertNames, plan.UpdateNames)
                    : PostgreSQLBulkSql.BuildMerge(staging, table, plan.KeyNames, insertNames, plan.UpdateNames);
            },
            async command =>
            {
                if (filledKey && plan.UpdateNames.Count > 0)
                {
                    // UPDATE ... FROM would take one of the two rows without a word.
                    var sql = PostgreSQLBulkSql.BuildFindDoubleKey(stagingName, table, plan.KeyNames);
                    using var check = new NpgsqlCommand(sql, command.Connection, command.Transaction) { CommandTimeout = command.CommandTimeout };
                    if (await check.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) is true)
                    {
                        throw new InvalidOperationException("The rows hold the same key twice.");
                    }
                }

                using var result = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
                if (countsExisting)
                {
                    await result.ReadAsync(cancellationToken).ConfigureAwait(false);
                    return new CatBulkMergeResult((int)result.GetInt64(0), (int)result.GetInt64(1));
                }

                var inserted = 0;
                var updated = 0;
                while (await result.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    if (result.GetBoolean(0)) inserted++;
                    else updated++;
                }

                return new CatBulkMergeResult(inserted, updated);
            }).ConfigureAwait(false);
    }

    private static void ValidateColumn(string column) => PostgreSQLBulkSql.QuoteColumn(column);

    private static async Task<(NpgsqlConnection, NpgsqlTransaction?)> GetNpgsqlAsync(ICatDbSession session, CancellationToken cancellationToken)
    {
        var connection = await session.GetConnectionAsync(cancellationToken).ConfigureAwait(false);
        if (!(connection is NpgsqlConnection npgsqlConnection))
        {
            throw new InvalidOperationException("The bulk operations need an NpgsqlConnection, and the session gives a " + connection.GetType().Name + ".");
        }

        return (npgsqlConnection, session.Transaction as NpgsqlTransaction);
    }

    private static async Task<BulkTarget> ReadTargetAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction? transaction,
        string table,
        int? timeoutSeconds,
        CancellationToken cancellationToken)
    {
        using var command = new NpgsqlCommand(PostgreSQLBulkSql.ReadColumns, connection, transaction);
        if (timeoutSeconds.HasValue) command.CommandTimeout = timeoutSeconds.Value;
        command.Parameters.AddWithValue("table", PostgreSQLBulkSql.QuoteName(table));

        var columns = new List<TableColumn>();
        var partitioned = false;
        using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            columns.Add(new TableColumn(reader.GetString(0), reader.GetBoolean(1), reader.IsDBNull(2) ? null : reader.GetString(2)));
            partitioned = reader.GetBoolean(3);
        }

        return new BulkTarget(table, columns, partitioned);
    }

    /// <summary>
    /// Writes the rows with one or more binary <c>COPY</c> operations. A new <c>COPY</c> starts after every <paramref name="batchSize"/> rows.
    /// </summary>
    private static async Task<int> CopyAsync(
        NpgsqlConnection connection,
        BulkRowSource source,
        string table,
        IReadOnlyList<string> columns,
        IReadOnlyList<string?> dataTypes,
        int batchSize,
        int? timeoutSeconds,
        CancellationToken cancellationToken)
    {
        var copySql = PostgreSQLBulkSql.BuildCopy(table, columns);
        var total = 0L;
        var more = source.Read();
        while (more)
        {
            using (var importer = await connection.BeginBinaryImportAsync(copySql, cancellationToken).ConfigureAwait(false))
            {
                if (timeoutSeconds.HasValue)
                {
                    importer.Timeout = timeoutSeconds.Value == 0 ? System.Threading.Timeout.InfiniteTimeSpan : TimeSpan.FromSeconds(timeoutSeconds.Value);
                }

                var written = 0;
                while (more && (batchSize <= 0 || written < batchSize))
                {
                    await importer.StartRowAsync(cancellationToken).ConfigureAwait(false);
                    for (var i = 0; i < source.FieldCount; i++)
                    {
                        await ImporterWriter.WriteAsync(importer, source.GetValue(i), dataTypes[i], cancellationToken).ConfigureAwait(false);
                    }

                    written++;
                    more = source.Read();
                }

                total += (long)await importer.CompleteAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        return (int)Math.Min(total, int.MaxValue);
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
        Func<NpgsqlCommand, Task<TResult>> execute)
    {
        var (connection, transaction) = await GetNpgsqlAsync(session, cancellationToken).ConfigureAwait(false);
        var staging = PostgreSQLBulkSql.NewStagingName();
        var names = stagedColumns.Select(c => c.Name).ToList();

        NpgsqlCommand NewCommand(string sql)
        {
            var command = new NpgsqlCommand(sql, connection, transaction);
            if (timeoutSeconds.HasValue) command.CommandTimeout = timeoutSeconds.Value;
            return command;
        }

        // Inside a transaction the temporary table drops on commit. Without one the module drops it itself.
        var inTransaction = transaction != null;
        using (var create = NewCommand(PostgreSQLBulkSql.BuildCreateStaging(staging, table, names, inTransaction)))
        {
            await create.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        try
        {
            using (var source = new EnumerableRowSource<T>(rows, stagedColumns))
            {
                var dataTypes = stagedColumns.Select(c => c.DataType).ToList();
                await CopyAsync(connection, source, staging, names, dataTypes, batchSize, timeoutSeconds, cancellationToken).ConfigureAwait(false);
            }

            using var statement = NewCommand(buildStatement(staging));
            return await execute(statement).ConfigureAwait(false);
        }
        finally
        {
            if (!inTransaction)
            {
                try
                {
                    using var drop = NewCommand(PostgreSQLBulkSql.BuildDropStaging(staging));
                    drop.ExecuteNonQuery();
                }
                catch (DbException)
                {
                    // The original error is the one that matters.
                }
            }
        }
    }
}

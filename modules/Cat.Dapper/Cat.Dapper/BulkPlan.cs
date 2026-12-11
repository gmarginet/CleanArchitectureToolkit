using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Cat.Dapper.Abstractions;

namespace Cat.Dapper;

/// <summary>
/// The columns of an update, a delete or a merge: the key columns and the columns to change.
/// </summary>
internal sealed class ColumnPlan
{
    internal ColumnPlan(IReadOnlyList<BulkColumn> keys, IReadOnlyList<BulkColumn> update)
    {
        Keys = keys;
        Update = update;
        KeyNames = keys.Select(c => c.Name).ToList();
        UpdateNames = update.Select(c => c.Name).ToList();
    }

    internal IReadOnlyList<BulkColumn> Keys { get; }

    internal IReadOnlyList<BulkColumn> Update { get; }

    internal IReadOnlyList<string> KeyNames { get; }

    internal IReadOnlyList<string> UpdateNames { get; }
}

/// <summary>
/// The checks and the column choices that the bulk operations of every database share.
/// </summary>
internal static class BulkPlan
{
    /// <summary>
    /// Checks a list of names before the database is asked about the table. Every name goes through <paramref name="validateColumn"/>,
    /// which is the check of the database for a name that is safe to put in the SQL text.
    /// </summary>
    internal static IReadOnlyList<string>? Names(IEnumerable<string>? names, string parameterName, Action<string> validateColumn)
    {
        if (names is null) return null;

        var list = names.ToList();
        foreach (var name in list)
        {
            if (name is null) throw new ArgumentException("A column name is null.", parameterName);
            validateColumn(name);
        }

        if (list.Count == 0) throw new ArgumentException("The list of columns is empty.", parameterName);
        return list;
    }

    /// <summary>
    /// The columns that an insert writes. Columns that the database fills are left out.
    /// </summary>
    internal static IReadOnlyList<BulkColumn> Insert(Type type, IReadOnlyList<string>? names, BulkTarget target, Action<string> validateColumn)
    {
        var mapping = new BulkMapping(type, target);
        var chosen = names is null
            ? mapping.Properties.Select(mapping.Bind).ToList()
            : mapping.Select(names, "columns");
        return Writable(chosen, target, validateColumn);
    }

    /// <summary>
    /// Chooses the key columns and the columns to change.
    /// </summary>
    internal static ColumnPlan Plan(
        Type type,
        IReadOnlyList<string> keyColumns,
        IReadOnlyList<string>? updateColumns,
        bool allowNoUpdate,
        BulkTarget target,
        Action<string> validateColumn)
    {
        var mapping = new BulkMapping(type, target);
        var keys = mapping.Select(keyColumns, nameof(keyColumns));
        Validate(keys, validateColumn);

        IReadOnlyList<BulkColumn> update;
        if (updateColumns is null)
        {
            var keyProperties = new HashSet<Func<object, object?>>(keys.Select(k => k.Getter));
            update = mapping.Properties.Where(p => !keyProperties.Contains(p.Getter)).Select(mapping.Bind).ToList();
        }
        else
        {
            update = mapping.Select(updateColumns, nameof(updateColumns));
        }

        if (update.Any(u => keys.Any(k => k.Name == u.Name)))
        {
            throw new ArgumentException("A key column cannot be an update column.", nameof(updateColumns));
        }

        update = update.Where(c => !c.DatabaseFilled).ToList();
        Validate(update, validateColumn);
        if (update.Count == 0 && !allowNoUpdate)
        {
            throw new ArgumentException("There is no column to update. Every property is a key column or a column that the database fills.", nameof(updateColumns));
        }

        return new ColumnPlan(keys, update);
    }

    /// <summary>
    /// The key columns of a delete.
    /// </summary>
    internal static IReadOnlyList<BulkColumn> Keys(Type type, IReadOnlyList<string> keyColumns, BulkTarget target, Action<string> validateColumn)
    {
        var keys = new BulkMapping(type, target).Select(keyColumns, nameof(keyColumns));
        Validate(keys, validateColumn);
        return keys;
    }

    /// <summary>
    /// The columns of a reader that an insert copies, with the position of each one in the reader.
    /// </summary>
    internal static IReadOnlyList<KeyValuePair<int, TableColumn>> Reader(IDataReader rows, BulkTarget target, Action<string> validateColumn)
    {
        var list = new List<KeyValuePair<int, TableColumn>>();
        for (var i = 0; i < rows.FieldCount; i++)
        {
            var name = rows.GetName(i);
            var column = target.Find(name)
                ?? throw new ArgumentException($"The table {target.Table} has no column '{name}'.", nameof(rows));
            if (column.DatabaseFilled) continue;

            validateColumn(column.Name);
            list.Add(new KeyValuePair<int, TableColumn>(i, column));
        }

        if (list.Count == 0) throw NothingToWrite(target);
        return list;
    }

    /// <summary>
    /// The column for a list of single values, such as the ids of a bulk delete.
    /// </summary>
    internal static BulkColumn ValueColumn<TKey>(string name, BulkTarget target)
    {
        var column = target.Find(name)
            ?? throw new ArgumentException($"The table {target.Table} has no column '{name}'.", "keyColumn");

        var type = Nullable.GetUnderlyingType(typeof(TKey)) ?? typeof(TKey);
        if (type.IsEnum) type = Enum.GetUnderlyingType(type);
        return new BulkColumn(name, type, value => value).BindTo(column);
    }

    internal static void Require<T>(ICatDbSession session, IEnumerable<T> rows, string table)
    {
        if (session is null) throw new ArgumentNullException(nameof(session));
        if (rows is null) throw new ArgumentNullException(nameof(rows));
        if (table is null) throw new ArgumentNullException(nameof(table));
    }

    /// <summary>
    /// True when the rows are a collection that is known to be empty. An enumerable that cannot tell is never empty here.
    /// </summary>
    internal static bool IsEmpty<T>(IEnumerable<T> rows) =>
        rows is ICollection<T> { Count: 0 } || rows is IReadOnlyCollection<T> { Count: 0 };

    private static IReadOnlyList<BulkColumn> Writable(IEnumerable<BulkColumn> columns, BulkTarget target, Action<string> validateColumn)
    {
        var writable = columns.Where(c => !c.DatabaseFilled).ToList();
        if (writable.Count == 0) throw NothingToWrite(target);

        var twice = writable.GroupBy(c => c.Name).FirstOrDefault(g => g.Count() > 1);
        if (twice != null) throw new ArgumentException($"More than one property matches the column '{twice.Key}' of the table {target.Table}.");

        Validate(writable, validateColumn);
        return writable;
    }

    private static ArgumentException NothingToWrite(BulkTarget target) =>
        new($"There is no column to write. The database fills every given column of the table {target.Table}.");

    private static void Validate(IEnumerable<BulkColumn> columns, Action<string> validateColumn)
    {
        foreach (var column in columns) validateColumn(column.Name);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace Cat.Dapper;

/// <summary>
/// One column of the target table, as the database describes it.
/// </summary>
internal sealed class TableColumn
{
    internal TableColumn(string name, bool databaseFilled = false, string? dataType = null)
    {
        Name = name;
        DatabaseFilled = databaseFilled;
        DataType = dataType;
    }

    internal string Name { get; }

    /// <summary>
    /// True for an identity, a <c>rowversion</c> and a computed or generated column.
    /// </summary>
    internal bool DatabaseFilled { get; }

    /// <summary>
    /// The type name, only for a type that needs its own handling, such as <c>jsonb</c>, <c>rowversion</c> or an identity of SQL Server.
    /// </summary>
    internal string? DataType { get; }
}

/// <summary>
/// The table that a bulk call writes to. Every database reads it in its own way.
/// </summary>
internal sealed class BulkTarget
{
    internal BulkTarget(string table, IReadOnlyList<TableColumn> columns, bool partitioned = false)
    {
        Table = table;
        Columns = columns;
        Partitioned = partitioned;
    }

    internal string Table { get; }

    internal IReadOnlyList<TableColumn> Columns { get; }

    internal bool Partitioned { get; }

    /// <summary>
    /// The column with the given name, or <c>null</c>. An exact match wins, otherwise the case does not matter.
    /// </summary>
    internal TableColumn? Find(string name)
    {
        var exact = Columns.FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.Ordinal));
        if (exact != null) return exact;

        var matches = Columns.Where(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)).ToList();
        if (matches.Count > 1) throw new ArgumentException($"The table {Table} has more than one column '{name}'. Give the name with its exact case.");
        return matches.Count == 0 ? null : matches[0];
    }
}

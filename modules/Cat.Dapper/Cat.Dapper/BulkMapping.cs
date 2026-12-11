using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;

namespace Cat.Dapper;

/// <summary>
/// Says which property of a row class belongs to which column of the target, with the rules that Dapper uses for queries.
/// </summary>
internal sealed class BulkMapping
{
    private const string BackingFieldEnd = ">k__BackingField";

    private readonly Type _type;
    private readonly BulkTarget _target;
    private readonly IReadOnlyList<BulkColumn> _properties;

    // The columns that Dapper would read into each property, by property name.
    private readonly Dictionary<string, List<TableColumn>> _columns = new(StringComparer.Ordinal);

    internal BulkMapping(Type type, BulkTarget target)
    {
        _type = type;
        _target = target;
        _properties = BulkColumns.ForType(type);

        var typeMap = SqlMapper.GetTypeMap(type);
        foreach (var column in target.Columns)
        {
            var member = typeMap.GetMember(column.Name);
            var name = member?.Property?.Name ?? PropertyOfBackingField(member?.Field?.Name);
            if (name != null) Add(name, column);
        }

        // Dapper only maps a property with a setter, so another one matches by name.
        foreach (var property in _properties.Where(p => !p.HasSetter && !_columns.ContainsKey(p.Name)))
        {
            foreach (var column in target.Columns.Where(c => NameMatches(c.Name, property.Name)))
            {
                Add(property.Name, column);
            }
        }
    }

    internal IReadOnlyList<BulkColumn> Properties => _properties;

    /// <summary>
    /// The property bound to its column.
    /// </summary>
    internal BulkColumn Bind(BulkColumn property)
    {
        if (!_columns.TryGetValue(property.Name, out var columns))
        {
            throw new ArgumentException($"The property {property.Name} of {_type.Name} matches no column of the table {_target.Table}.");
        }

        var column = Prefer(columns, property.Name, StringComparison.Ordinal)
            ?? Prefer(columns, property.Name, StringComparison.OrdinalIgnoreCase)
            ?? (columns.Count == 1 ? columns[0] : null);
        if (column is null)
        {
            throw new ArgumentException($"The property {property.Name} of {_type.Name} matches more than one column of the table {_target.Table}.");
        }

        return property.BindTo(column);
    }

    /// <summary>
    /// The columns for a list of names. A name is a column name or a property name.
    /// </summary>
    internal IReadOnlyList<BulkColumn> Select(IReadOnlyList<string> names, string parameterName)
    {
        var list = new List<BulkColumn>();
        foreach (var name in names)
        {
            var column = _target.Find(name);
            var property = column is null ? null : _properties.FirstOrDefault(p => _columns.TryGetValue(p.Name, out var c) && c.Contains(column));

            BulkColumn bound;
            if (property != null)
            {
                bound = property.BindTo(column!);
            }
            else
            {
                property = _properties.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
                if (property is null)
                {
                    throw new ArgumentException($"The type {_type.Name} has no property for the column '{name}' of the table {_target.Table}.", parameterName);
                }

                bound = Bind(property);
            }

            if (list.Any(c => c.Name == bound.Name)) throw new ArgumentException($"The column '{name}' is given twice.", parameterName);
            list.Add(bound);
        }

        if (list.Count == 0) throw new ArgumentException("The list of columns is empty.", parameterName);
        return list;
    }

    private void Add(string property, TableColumn column)
    {
        if (!_columns.TryGetValue(property, out var columns)) _columns[property] = columns = new List<TableColumn>();
        columns.Add(column);
    }

    private static TableColumn? Prefer(IEnumerable<TableColumn> columns, string name, StringComparison comparison) =>
        columns.FirstOrDefault(c => string.Equals(c.Name, name, comparison));

    // Dapper gives the backing field for an auto property without a setter.
    private static string? PropertyOfBackingField(string? field) =>
        field != null && field.StartsWith("<", StringComparison.Ordinal) && field.EndsWith(BackingFieldEnd, StringComparison.Ordinal)
            ? field.Substring(1, field.Length - 1 - BackingFieldEnd.Length)
            : null;

    private static bool NameMatches(string column, string property) =>
        string.Equals(column, property, StringComparison.OrdinalIgnoreCase)
        || (DefaultTypeMap.MatchNamesWithUnderscores && string.Equals(column.Replace("_", string.Empty), property, StringComparison.OrdinalIgnoreCase));
}

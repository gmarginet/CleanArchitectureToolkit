using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Cat.Dapper;

/// <summary>
/// One column of a bulk call: its name, the type of its values and how to read it from a row.
/// </summary>
internal sealed class BulkColumn
{
    internal BulkColumn(string name, Type fieldType, Func<object, object?> getter, bool hasSetter = true, string? dataType = null, bool databaseFilled = false)
    {
        Name = name;
        FieldType = fieldType;
        Getter = getter;
        HasSetter = hasSetter;
        DataType = dataType;
        DatabaseFilled = databaseFilled;
    }

    /// <summary>
    /// The property name for a column of a row class, and the name in the table once the column is bound to one.
    /// </summary>
    internal string Name { get; }

    internal Type FieldType { get; }

    internal Func<object, object?> Getter { get; }

    /// <summary>
    /// Dapper only maps a property with a setter.
    /// </summary>
    internal bool HasSetter { get; }

    /// <summary>
    /// The type name of the column, for a type that the database cannot tell from the value.
    /// </summary>
    internal string? DataType { get; }

    /// <summary>
    /// True for a column that the database fills, such as an identity. A bulk operation never writes it.
    /// </summary>
    internal bool DatabaseFilled { get; }

    internal BulkColumn BindTo(TableColumn column) =>
        new(column.Name, FieldType, Getter, HasSetter, column.DataType, column.DatabaseFilled);
}

/// <summary>
/// Finds the properties of a row class by reflection, once per type, and keeps them.
/// </summary>
internal static class BulkColumns
{
    private static readonly ConcurrentDictionary<Type, IReadOnlyList<BulkColumn>> Cache = new();

    /// <summary>
    /// All public readable instance properties of the type, in declaration order.
    /// </summary>
    internal static IReadOnlyList<BulkColumn> ForType(Type type) => Cache.GetOrAdd(type, Build);

    private static IReadOnlyList<BulkColumn> Build(Type type)
    {
        var columns = type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
            .Select(p => Create(type, p))
            .ToList();

        if (columns.Count == 0) throw new ArgumentException($"The type {type.Name} has no public readable properties.");
        return columns;
    }

    private static BulkColumn Create(Type type, PropertyInfo property)
    {
        var fieldType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
        if (fieldType.IsEnum) fieldType = Enum.GetUnderlyingType(fieldType);

        var row = Expression.Parameter(typeof(object), "row");
        Expression value = Expression.Property(Expression.Convert(row, type), property);

        var propertyType = property.PropertyType;
        var plainType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
        if (plainType.IsEnum)
        {
            var target = Nullable.GetUnderlyingType(propertyType) is null ? fieldType : typeof(Nullable<>).MakeGenericType(fieldType);
            value = Expression.Convert(value, target);
        }

        var getter = Expression.Lambda<Func<object, object?>>(Expression.Convert(value, typeof(object)), row).Compile();
        return new BulkColumn(property.Name, fieldType, getter, property.GetSetMethod(true) != null);
    }
}

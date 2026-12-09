namespace Cat.EFCore.Entities.SqlServer;

/// <summary>
/// Base class for entities that live in a temporal table.
/// The database keeps the history of every change in a separate history table.
/// The id is the same as of <see cref="CatSqlServerEntityBase"/>.
/// The period properties exist on <c>net11.0</c> only, because EF Core 10 needs them as shadow properties.
/// </summary>
public class CatTemporalEntityBase : CatSqlServerEntityBase
{
#if NET11_0_OR_GREATER
    /// <summary>
    /// The start of the period in which this version of the row was current.
    /// EF Core and the database set it. Do not set it yourself.
    /// SQL Server stores it in UTC, and it comes back with <see cref="DateTimeKind.Unspecified"/>. A temporal query such as <c>TemporalAsOf</c> takes a time in UTC too.
    /// </summary>
    public DateTime ValidFrom { get; set; }

    /// <summary>
    /// The end of the period in which this version of the row was current.
    /// EF Core and the database set it. Do not set it yourself.
    /// SQL Server stores it in UTC, and it comes back with <see cref="DateTimeKind.Unspecified"/>.
    /// </summary>
    public DateTime ValidUntil { get; set; }
#endif
}

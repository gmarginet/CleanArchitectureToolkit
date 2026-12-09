namespace Cat.EFCore.Entities;

/// <summary>
/// The common part of the entities that live in a table you own.
/// It gives every entity a unique id and a database generated sequence number.
/// Do not derive from it. Derive from the base class of your database instead:
/// <c>CatSqlServerEntityBase</c> or <c>CatTemporalEntityBase</c> on SQL Server, and <c>CatPostgreSqlEntityBase</c> on PostgreSQL.
/// Use this class where code works with the entities of any database, such as in a generic constraint.
/// </summary>
public abstract class CatEntityBase
{
    // Only the base classes of the databases can derive, because each database sorts a Guid in its own way.
    private protected CatEntityBase(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// Gets or sets the unique id of the entity. It is the primary key, and on SQL Server a non-clustered one.
    /// A new time ordered <see cref="Guid"/> is created when the entity is instantiated,
    /// in the order of the database of the base class, so the index on the id fills at the end and not at random places.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the sequence number of the entity.
    /// The database generates it as a <c>bigint</c> identity column. On SQL Server it is the clustered index.
    /// It never changes after the first save.
    /// On SQL Server, entities added in one save get their numbers in no useful order, because EF Core sorts the rows of a batch by their <see cref="Id"/>.
    /// Keep a property of your own when the order of such entities matters.
    /// </summary>
    public long SequenceId { get; set; }
}

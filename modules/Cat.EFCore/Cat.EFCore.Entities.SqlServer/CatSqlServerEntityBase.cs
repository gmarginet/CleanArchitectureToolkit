using Cat.EFCore.Entities;
using SequentialGuid;

namespace Cat.EFCore.Entities.SqlServer;

/// <summary>
/// Base class for entities that live in a regular SQL Server table.
/// </summary>
/// <remarks>
/// <see cref="CatEntityBase.Id"/> gets a time ordered <see cref="Guid"/> in the byte order of SQL Server,
/// which sorts a <c>uniqueidentifier</c> on its last six bytes first. New ids therefore land at the end of the index.
/// The text form of such an id does not read as a UUID version 7.
/// </remarks>
public class CatSqlServerEntityBase : CatEntityBase
{
    /// <summary>
    /// Creates the entity with a new id.
    /// </summary>
    public CatSqlServerEntityBase() : base(GuidV7.NewSqlGuid())
    {
    }
}

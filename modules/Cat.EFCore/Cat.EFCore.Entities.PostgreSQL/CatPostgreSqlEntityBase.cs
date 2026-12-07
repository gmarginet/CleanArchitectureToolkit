using Cat.EFCore.Entities;
using SequentialGuid;

namespace Cat.EFCore.Entities.PostgreSQL;

/// <summary>
/// Base class for entities that live in a PostgreSQL table.
/// </summary>
/// <remarks>
/// <see cref="CatEntityBase.Id"/> gets a time ordered <see cref="Guid"/> (UUID version 7).
/// PostgreSQL sorts a <c>uuid</c> from its first byte, where the time is, so new ids land at the end of the index.
/// </remarks>
public class CatPostgreSqlEntityBase : CatEntityBase
{
    /// <summary>
    /// Creates the entity with a new id.
    /// </summary>
    public CatPostgreSqlEntityBase() : base(GuidV7.NewGuid())
    {
    }
}

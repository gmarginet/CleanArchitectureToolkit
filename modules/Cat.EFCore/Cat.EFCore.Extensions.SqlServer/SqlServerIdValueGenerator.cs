using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using SequentialGuid;

namespace Cat.EFCore.Extensions.SqlServer;

/// <summary>
/// Gives an entity with an empty id the same kind of id as <c>CatSqlServerEntityBase</c> does.
/// </summary>
internal sealed class SqlServerIdValueGenerator : ValueGenerator<Guid>
{
    /// <inheritdoc />
    public override bool GeneratesTemporaryValues => false;

    /// <inheritdoc />
    public override Guid Next(EntityEntry entry) => GuidV7.NewSqlGuid();
}

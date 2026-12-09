#if (DatabaseFirst)
#if (SqlServer)
using Cat.EFCore.Entities.SqlServer;
#else
using Cat.EFCore.Entities.PostgreSQL;
#endif

namespace ServiceName.DataModels.Entities;

/// <summary>
/// The example entity. Scaffold the entities from the database again when the schema changes, see the readme.
/// The scaffold derives a table with the columns Id and SequenceId from the base class, so the entity has no Id or SequenceId of its own.
/// Replace it with the entities of the service.
/// </summary>
public partial class ExampleItem
#if (SqlServer)
    : CatSqlServerEntityBase
#else
    : CatPostgreSqlEntityBase
#endif
{
    public string Name { get; set; } = null!;
}
#else
#if (SqlServer)
using Cat.EFCore.Entities.SqlServer;
#else
using Cat.EFCore.Entities.PostgreSQL;
#endif

namespace ServiceName.DataModels.Entities;

/// <summary>The example entity. Replace it with the entities of the service.</summary>
public class ExampleItem
#if (SqlServer)
    : CatSqlServerEntityBase
#else
    : CatPostgreSqlEntityBase
#endif
{
    public required string Name { get; set; }
}
#endif

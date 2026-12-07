#if (DatabaseFirst)
namespace ServiceName.DataModels.Entities;

/// <summary>
/// The example entity. Scaffold the entities from the database again when the schema changes, see the readme.
/// Replace it with the entities of the service.
/// </summary>
public partial class ExampleItem
{
    public Guid Id { get; set; }

    public int SequenceId { get; set; }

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

#if (SqlServer)
using Cat.EFCore.Entities.SqlServer;
#else
using Cat.EFCore.Entities.PostgreSQL;
#endif

namespace ServiceName.DataModels.Entities;

/// <summary>The entity ItemName. It has an id and a sequence number from its base class. Add the properties.</summary>
public class ItemName
#if (SqlServer)
    : CatSqlServerEntityBase
#else
    : CatPostgreSqlEntityBase
#endif
{
    public required string Name { get; set; }
}

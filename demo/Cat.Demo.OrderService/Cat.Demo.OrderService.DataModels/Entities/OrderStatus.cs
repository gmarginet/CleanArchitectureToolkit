using Cat.EFCore.Entities.SqlServer;

namespace Cat.Demo.OrderService.DataModels.Entities;

public class OrderStatus : CatSqlServerEntityBase
{
    public required string Code { get; set; }
}

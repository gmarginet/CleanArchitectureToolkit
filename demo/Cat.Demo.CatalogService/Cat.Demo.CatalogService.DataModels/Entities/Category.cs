using Cat.EFCore.Entities.SqlServer;
using Cat.Localizations.Abstractions;

namespace Cat.Demo.CatalogService.DataModels.Entities;

/// <summary>A book category. <see cref="Name"/> is the English default. The Dutch name lives in the translation table.</summary>
public class Category : CatSqlServerEntityBase, ICatTranslatable
{
    public required string Name { get; set; }
}

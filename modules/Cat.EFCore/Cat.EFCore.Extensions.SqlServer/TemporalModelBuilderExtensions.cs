using Cat.EFCore.Entities.SqlServer;
using Cat.EFCore.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cat.EFCore.Extensions.SqlServer;

/// <summary>
/// Extension methods on <see cref="ModelBuilder"/> that set up SQL Server temporal tables.
/// </summary>
public static class TemporalModelBuilderExtensions
{
    /// <summary>
    /// Configures a temporal entity with the table name and schema already known to the model.
    /// The history table gets the same name in the schema <c>&lt;schema&gt;_history</c>, such as <c>sales_history</c> for <c>sales</c>.
    /// Pick another name with <c>UseHistoryTable</c> in the build action.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <param name="modelBuilder">The model builder to configure.</param>
    /// <param name="entityTypeBuildAction">Optional extra configuration for the entity.</param>
    /// <exception cref="InvalidOperationException">The entity type has no table name in the model.</exception>
    public static void ConfigureCatTemporalEntity<TEntity>(
        this ModelBuilder modelBuilder,
        Action<EntityTypeBuilder<TEntity>>? entityTypeBuildAction = null)
        where TEntity : CatTemporalEntityBase
    {
        var entityType = modelBuilder.Model.FindEntityType(typeof(TEntity));
        var tableName = entityType?.GetTableName();
        var schemaName = entityType?.GetSchema() ?? modelBuilder.Model.GetDefaultSchema() ?? "dbo";

        if (tableName is null) throw CatEntityConfigurator.UnknownEntityType<TEntity>();

        modelBuilder.ConfigureCatTemporalEntity(tableName, schemaName, entityTypeBuildAction);
    }

    /// <summary>
    /// Configures a temporal entity with an explicit table name.
    /// The schema comes from the entity, then from the default schema of the model, and falls back to <c>dbo</c>.
    /// Call <c>HasDefaultSchema</c> before this method.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <param name="modelBuilder">The model builder to configure.</param>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="entityTypeBuildAction">Optional extra configuration for the entity.</param>
    public static void ConfigureCatTemporalEntity<TEntity>(
        this ModelBuilder modelBuilder,
        string tableName,
        Action<EntityTypeBuilder<TEntity>>? entityTypeBuildAction = null)
        where TEntity : CatTemporalEntityBase
    {
        var entityType = modelBuilder.Model.FindEntityType(typeof(TEntity));
        var schemaName = entityType?.GetSchema() ?? modelBuilder.Model.GetDefaultSchema() ?? "dbo";

        modelBuilder.ConfigureCatTemporalEntity(tableName, schemaName, entityTypeBuildAction);
    }

    /// <summary>
    /// Configures a temporal entity with an explicit table name and schema.
    /// The history table gets the same name in the schema <c>&lt;schema&gt;_history</c>, such as <c>sales_history</c> for <c>sales</c>.
    /// Pick another name with <c>UseHistoryTable</c> in the build action.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <param name="modelBuilder">The model builder to configure.</param>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="schemaName">The name of the schema.</param>
    /// <param name="entityTypeBuildAction">Optional extra configuration for the entity.</param>
    public static void ConfigureCatTemporalEntity<TEntity>(
        this ModelBuilder modelBuilder,
        string tableName,
        string schemaName,
        Action<EntityTypeBuilder<TEntity>>? entityTypeBuildAction = null)
        where TEntity : CatTemporalEntityBase
    {
        modelBuilder.ConfigureCatEntity(tableName, schemaName, entityTypeBuildAction, t =>
        {
            t.IsTemporal(tt =>
            {
                tt.UseHistoryTable(tableName, schemaName + "_history");
#if NET11_0_OR_GREATER
                tt.HasPeriodStart(x => x.ValidFrom);
                tt.HasPeriodEnd(x => x.ValidUntil);
#else
                tt.HasPeriodStart("ValidFrom");
                tt.HasPeriodEnd("ValidUntil");
#endif
            });
        });
    }
}

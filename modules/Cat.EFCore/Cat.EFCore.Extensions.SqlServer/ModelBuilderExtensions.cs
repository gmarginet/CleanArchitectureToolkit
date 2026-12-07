using Cat.EFCore.Entities;
using Cat.EFCore.Entities.SqlServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cat.EFCore.Extensions.SqlServer;

/// <summary>
/// Extension methods on <see cref="ModelBuilder"/> that apply the standard Cat table setup on SQL Server.
/// </summary>
public static class ModelBuilderExtensions
{
    internal static void ConfigureCatEntity<TEntity>(
        this ModelBuilder modelBuilder,
        string tableName,
        string schemaName,
        Action<EntityTypeBuilder<TEntity>>? entityTypeBuildAction,
        Action<TableBuilder<TEntity>>? tableBuildAction)
        where TEntity : CatSqlServerEntityBase
    {
        Action<EntityTypeBuilder<TEntity>> internalEntityTypeBuildAction = (e) =>
        {
            e.HasKey(x => x.Id)
                .IsClustered(false);

            e.Property(x => x.SequenceId)
                .UseIdentityColumn();

            e.HasIndex(x => x.SequenceId)
                .IsUnique()
                .IsClustered();

            // A filled id says nothing about a saved row, because the base class fills it. So EF Core never
            // generates it as a database key, and the generator only fills an id that is empty.
            e.Property(x => x.Id)
                .ValueGeneratedNever()
                .HasValueGenerator<SqlServerIdValueGenerator>();

            entityTypeBuildAction?.Invoke(e);
        };

        CatEntityConfigurator.ConfigureCatEntityBase(
            modelBuilder,
            tableName,
            schemaName,
            internalEntityTypeBuildAction,
            tableBuildAction);
    }

    /// <summary>
    /// Configures an entity with the table name and schema already known to the model.
    /// The schema falls back to the default schema of the model, and then to <c>dbo</c>.
    /// Call <c>HasDefaultSchema</c> before this method. Sets the non-clustered primary key on <see cref="CatEntityBase.Id"/>
    /// and a unique clustered index on the identity column <see cref="CatEntityBase.SequenceId"/>.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <param name="modelBuilder">The model builder to configure.</param>
    /// <param name="entityTypeBuildAction">Optional extra configuration for the entity.</param>
    /// <exception cref="InvalidOperationException">The entity type has no table name in the model.</exception>
    public static void ConfigureCatEntity<TEntity>(
        this ModelBuilder modelBuilder,
        Action<EntityTypeBuilder<TEntity>>? entityTypeBuildAction = null)
        where TEntity : CatSqlServerEntityBase
    {
        var entityType = modelBuilder.Model.FindEntityType(typeof(TEntity));
        var tableName = entityType?.GetTableName();
        var schemaName = entityType?.GetSchema() ?? modelBuilder.Model.GetDefaultSchema() ?? "dbo";

        if (tableName is null) throw CatEntityConfigurator.UnknownEntityType<TEntity>();

        modelBuilder.ConfigureCatEntity(tableName, schemaName, entityTypeBuildAction, null);
    }

    /// <summary>
    /// Configures an entity with an explicit table name.
    /// The schema comes from the entity, then from the default schema of the model, and falls back to <c>dbo</c>.
    /// Call <c>HasDefaultSchema</c> before this method.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <param name="modelBuilder">The model builder to configure.</param>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="entityTypeBuildAction">Optional extra configuration for the entity.</param>
    public static void ConfigureCatEntity<TEntity>(
        this ModelBuilder modelBuilder,
        string tableName,
        Action<EntityTypeBuilder<TEntity>>? entityTypeBuildAction = null)
        where TEntity : CatSqlServerEntityBase
    {
        var entityType = modelBuilder.Model.FindEntityType(typeof(TEntity));
        var schemaName = entityType?.GetSchema() ?? modelBuilder.Model.GetDefaultSchema() ?? "dbo";

        modelBuilder.ConfigureCatEntity(tableName, schemaName, entityTypeBuildAction, null);
    }

    /// <summary>
    /// Configures an entity with an explicit table name and schema.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <param name="modelBuilder">The model builder to configure.</param>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="schemaName">The name of the schema.</param>
    /// <param name="entityTypeBuildAction">Optional extra configuration for the entity.</param>
    public static void ConfigureCatEntity<TEntity>(
        this ModelBuilder modelBuilder,
        string tableName,
        string schemaName,
        Action<EntityTypeBuilder<TEntity>>? entityTypeBuildAction = null)
        where TEntity : CatSqlServerEntityBase
    {
        modelBuilder.ConfigureCatEntity(tableName, schemaName, entityTypeBuildAction, null);
    }

    /// <summary>
    /// Configures an entity that maps a table owned by someone else.
    /// Sets a non-clustered primary key and excludes the table from migrations.
    /// Use it to define foreign keys to a table of another service in a shared database.
    /// The id is never generated and never inserted, so a new object on a navigation fails the save and does not write to the table of the owner.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <param name="modelBuilder">The model builder to configure.</param>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="schemaName">The name of the schema. Defaults to <c>dbo</c>.</param>
    public static void ConfigureCatReferenceEntity<TEntity>(
        this ModelBuilder modelBuilder,
        string tableName,
        string schemaName = "dbo")
        where TEntity : CatReferenceEntityBase
    {
        Action<EntityTypeBuilder<TEntity>> internalEntityTypeBuildAction = (e) =>
        {
            e.HasKey(x => x.Id)
                .IsClustered(false);

            e.Property(x => x.Id)
                .ValueGeneratedNever()
                .Metadata.SetBeforeSaveBehavior(PropertySaveBehavior.Throw);
        };

        CatEntityConfigurator.ConfigureCatReferenceEntityBase<TEntity>(
            modelBuilder,
            tableName,
            schemaName,
            internalEntityTypeBuildAction);
    }
}

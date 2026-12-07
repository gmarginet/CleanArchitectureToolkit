using System.Data.SqlTypes;
using Cat.EFCore.Entities;
using Cat.EFCore.Entities.SqlServer;
using Cat.EFCore.Extensions.SqlServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Cat.EFCore.Tests;

public class ConfigureCatEntityTests
{
    private static ConfiguredDbContext NewContext(Action<ModelBuilder> configure) =>
        new(
            new DbContextOptionsBuilder<ConfiguredDbContext>()
                .UseSqlServer("Server=.;Database=Shape;Trusted_Connection=True;TrustServerCertificate=True")
                .ReplaceService<IModelCacheKeyFactory, ModelPerContext>()
                .Options,
            configure);

    [Test]
    public void ConfigureCatEntity_NeverGeneratesTheIdAsADatabaseKey()
    {
        using var context = NewContext(b => b.ConfigureCatEntity<Parent>("Parent"));

        var id = Model(context).FindEntityType(typeof(Parent))!.FindProperty(nameof(CatEntityBase.Id))!;

        Assert.That(id.ValueGenerated, Is.EqualTo(ValueGenerated.Never));
    }

    [Test]
    public void ANewChildOfALoadedEntity_IsInserted()
    {
        using var context = NewContext(ConfigureFamily);
        var parent = new Parent();
        context.Attach(parent);
        var child = new Child();

        parent.Children.Add(child);
        context.ChangeTracker.DetectChanges();

        Assert.That(context.Entry(child).State, Is.EqualTo(EntityState.Added));
    }

    [Test]
    public void ConfigureCatReferenceEntity_NeverGeneratesTheId()
    {
        using var context = NewContext(b => b.ConfigureCatReferenceEntity<Reference>("Reference"));

        var id = Model(context).FindEntityType(typeof(Reference))!.FindProperty(nameof(CatReferenceEntityBase.Id))!;

        Assert.That(id.ValueGenerated, Is.EqualTo(ValueGenerated.Never));
    }

    [Test]
    public void ConfigureCatReferenceEntity_RefusesAnIdOnInsert()
    {
        using var context = NewContext(b => b.ConfigureCatReferenceEntity<Reference>("Reference"));

        var id = Model(context).FindEntityType(typeof(Reference))!.FindProperty(nameof(CatReferenceEntityBase.Id))!;

        Assert.That(id.GetBeforeSaveBehavior(), Is.EqualTo(PropertySaveBehavior.Throw));
    }

    [Test]
    public void ADefaultSchemaThatIsSetFirst_AlsoAppliesToAnEntityWithoutADbSet()
    {
        using var context = NewContext(b =>
        {
            b.HasDefaultSchema("sales");
            b.ConfigureCatEntity<Parent>("Parent");
        });

        Assert.That(Model(context).FindEntityType(typeof(Parent))!.GetSchema(), Is.EqualTo("sales"));
    }

    [Test]
    public void ADefaultSchemaThatIsSetFirst_AppliesToAnEntityThatIsInTheModel()
    {
        using var context = NewContext(b =>
        {
            b.HasDefaultSchema("sales");
            b.Entity<Parent>().ToTable("Parent");
            b.ConfigureCatEntity<Parent>();
        });

        Assert.That(Model(context).FindEntityType(typeof(Parent))!.GetSchema(), Is.EqualTo("sales"));
    }

    [Test]
    public void ADefaultSchemaThatIsSetAfterTheCall_IsNotUsed()
    {
        using var context = NewContext(b =>
        {
            b.ConfigureCatEntity<Parent>("Parent");
            b.HasDefaultSchema("sales");
        });

        Assert.That(Model(context).FindEntityType(typeof(Parent))!.GetSchema(), Is.EqualTo("dbo"));
    }

    [Test]
    public void ConfigureCatEntity_ForATypeThatTheModelDoesNotKnow_NamesTheTypeAndTheFix()
    {
        var builder = new ModelBuilder();

        Assert.That(
            () => builder.ConfigureCatEntity<Parent>(),
            Throws.InvalidOperationException.With.Message.Contains("`Parent`").And.Message.Contains("DbSet<Parent>"));
    }

    [Test]
    public void Add_FillsAnEmptyIdInTheOrderOfSqlServer()
    {
        using var context = NewContext(ConfigureFamily);
        var entities = Enumerable.Range(0, 50).Select(_ => new Parent { Id = Guid.Empty }).ToList();

        foreach (var entity in entities) context.Add(entity);

        Assert.That(entities.Select(e => e.Id), Has.None.EqualTo(Guid.Empty));
        Assert.That(entities.Select(e => new SqlGuid(e.Id)), Is.Ordered);
    }

    [TestCase("dbo", "dbo_history")]
    [TestCase("sales", "sales_history")]
    public void ConfigureCatTemporalEntity_PutsTheHistoryInTheHistorySchemaOfItsSchema(string schema, string historySchema)
    {
        using var context = NewContext(b => b.ConfigureCatTemporalEntity<Versioned>("Versioned", schema));

        var entityType = Model(context).FindEntityType(typeof(Versioned))!;

        Assert.That(entityType.GetHistoryTableSchema(), Is.EqualTo(historySchema));
        Assert.That(entityType.GetHistoryTableName(), Is.EqualTo("Versioned"));
    }

    [Test]
    public void ConfigureCatTemporalEntity_UsesADefaultSchemaThatIsSetFirst()
    {
        using var context = NewContext(b =>
        {
            b.HasDefaultSchema("sales");
            b.ConfigureCatTemporalEntity<Versioned>("Versioned");
        });

        var entityType = Model(context).FindEntityType(typeof(Versioned))!;

        Assert.That(entityType.GetSchema(), Is.EqualTo("sales"));
        Assert.That(entityType.GetHistoryTableSchema(), Is.EqualTo("sales_history"));
    }

    [Test]
    public void ConfigureCatTemporalEntity_ForATypeThatTheModelDoesNotKnow_NamesTheTypeAndTheFix()
    {
        var builder = new ModelBuilder();

        Assert.That(
            () => builder.ConfigureCatTemporalEntity<Versioned>(),
            Throws.InvalidOperationException.With.Message.Contains("`Versioned`").And.Message.Contains("DbSet<Versioned>"));
    }

    private class Versioned : CatTemporalEntityBase;

    private static IModel Model(DbContext context) => context.GetService<IDesignTimeModel>().Model;

    private static void ConfigureFamily(ModelBuilder modelBuilder)
    {
        modelBuilder.ConfigureCatEntity<Parent>("Parent", e => e.HasMany(x => x.Children).WithOne().HasForeignKey(x => x.ParentId));
        modelBuilder.ConfigureCatEntity<Child>("Child");
    }

    private class Parent : CatSqlServerEntityBase
    {
        public List<Child> Children { get; } = [];
    }

    private class Child : CatSqlServerEntityBase
    {
        public Guid ParentId { get; set; }
    }

    private class Reference : CatReferenceEntityBase;

    private class ConfiguredDbContext(DbContextOptions<ConfiguredDbContext> options, Action<ModelBuilder> configure) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder) => configure(modelBuilder);
    }

    // Each test builds its own model, so EF Core must not reuse the model of the context type.
    private class ModelPerContext : IModelCacheKeyFactory
    {
        public object Create(DbContext context, bool designTime) => (context, designTime);
    }
}

using Cat.EFCore.Entities;
using Cat.EFCore.Entities.PostgreSQL;
using Cat.EFCore.Extensions.PostgreSQL;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Cat.EFCore.PostgreSQL.Tests;

public class ConfigureCatEntityTests
{
    private static ConfiguredDbContext NewContext(Action<ModelBuilder> configure) =>
        new(
            new DbContextOptionsBuilder<ConfiguredDbContext>()
                .UseNpgsql("Host=localhost;Database=shape;Username=postgres;Password=none")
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

        Assert.That(Model(context).FindEntityType(typeof(Parent))!.GetSchema(), Is.EqualTo("public"));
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
    public void Add_FillsAnEmptyIdWithAGuidOfVersion7()
    {
        using var context = NewContext(ConfigureFamily);
        var entity = new Parent { Id = Guid.Empty };

        context.Add(entity);

        Assert.That(entity.Id.ToString()[14], Is.EqualTo('7'));
    }

    [Test]
    public void NewPostgreSqlEntity_GetsATimeOrderedGuidOfVersion7()
    {
        var ids = Enumerable.Range(0, 200).Select(_ => new Parent().Id.ToString()).ToList();

        Assert.That(ids.Distinct().Count(), Is.EqualTo(200));
        Assert.That(ids.All(id => id[14] == '7'), Is.True);
        // PostgreSQL sorts a uuid from its first byte, which is the order of the text form.
        Assert.That(ids, Is.Ordered.Using((IComparer<string>)StringComparer.Ordinal));
    }

    private static IModel Model(DbContext context) => context.GetService<IDesignTimeModel>().Model;

    private static void ConfigureFamily(ModelBuilder modelBuilder)
    {
        modelBuilder.ConfigureCatEntity<Parent>("Parent", e => e.HasMany(x => x.Children).WithOne().HasForeignKey(x => x.ParentId));
        modelBuilder.ConfigureCatEntity<Child>("Child");
    }

    private class Parent : CatPostgreSqlEntityBase
    {
        public List<Child> Children { get; } = [];
    }

    private class Child : CatPostgreSqlEntityBase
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

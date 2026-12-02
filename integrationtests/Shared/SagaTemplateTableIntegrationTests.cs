using Cat.Sagas.Abstractions;
using Cat.Sagas.EFCore;
using Cat.Sagas.EFCore.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.EFCore.IntegrationTests;

/// <summary>
/// A context with only the sagas. Its tables come from the scripts of the template cat-saga-table, not from EF Core.
/// </summary>
public class TemplateSagaDbContext : DbContext
{
    public TemplateSagaDbContext(DbContextOptions<TemplateSagaDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.AddCatSagas();
}

/// <summary>
/// Runs the scripts of the template cat-saga-table as a database first developer does, and uses the EF Core store on those tables.
/// Nothing else compares the template with the model of AddCatSagas(), so this test fails when the two drift apart.
/// Both database projects compile this file. A project adds the database, the provider and the way to run a script.
/// </summary>
[TestFixture]
public partial class SagaTemplateTableIntegrationTests
{
    // CatSagaWaits points at CatSagas, so CatSagas comes first.
    private static readonly string[] ScriptFiles = ["CatSagas.sql", "CatSagaWaits.sql"];

    private ServiceProvider _provider = null!;

    [OneTimeSetUp]
    public async Task CreateTheTablesFromTheTemplate()
    {
        var services = new ServiceCollection();
        services.AddDbContext<TemplateSagaDbContext>(options => UseDatabase(options, ConnectionString));
        services.AddCatSagasEFCore<TemplateSagaDbContext>();
        _provider = services.BuildServiceProvider();

        using var scope = _provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TemplateSagaDbContext>();
        foreach (var file in ScriptFiles)
        {
            var script = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "SagaTemplate", file));
            foreach (var batch in Batches(script))
            {
                await context.Database.ExecuteSqlRawAsync(batch);
            }
        }
    }

    [OneTimeTearDown]
    public async Task DisposeProvider() => await _provider.DisposeAsync();

    [TestCase("CatSagas", typeof(CatSagaInstance))]
    [TestCase("CatSagaWaits", typeof(CatSagaWaitRow))]
    public async Task TheColumnsOfTheTemplate_MatchTheModel(string table, Type entityType)
    {
        using var scope = _provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TemplateSagaDbContext>();
        var expected = context.Model.FindEntityType(entityType)!.GetProperties().Select(property => property.GetColumnName()).ToList();

        var actual = await context.Database
            .SqlQuery<string>($"SELECT column_name AS \"Value\" FROM information_schema.columns WHERE table_name = {table}")
            .ToListAsync();

        Assert.That(actual, Is.EquivalentTo(expected));
    }

    [TestCase("CatSagas", typeof(CatSagaInstance))]
    [TestCase("CatSagaWaits", typeof(CatSagaWaitRow))]
    public async Task TheIndexesOfTheTemplate_MatchTheModel(string table, Type entityType)
    {
        // The cleanup and the list of waiting instances count on these indexes. A template without one still works, only slowly.
        using var scope = _provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TemplateSagaDbContext>();
        var expected = context.Model.FindEntityType(entityType)!.GetIndexes().Select(index => index.GetDatabaseName()).ToList();

        var actual = await context.Database.SqlQuery<string>(IndexNamesQuery(table)).ToListAsync();

        Assert.That(actual, Is.EquivalentTo(expected));
    }

    [Test]
    public async Task TheStore_WorksOnTheTablesOfTheTemplate()
    {
        var id = Guid.NewGuid();
        var waitId = Guid.NewGuid();
        var old = DateTimeOffset.UtcNow.AddDays(-10);
        using (var scope = _provider.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<ICatSagaStore>().AddAsync(new CatSagaInstance
            {
                Id = id,
                WorkflowType = "Flow",
                State = "{}",
                Status = CatSagaStatus.Waiting,
                CreatedAt = old,
                UpdatedAt = old,
                NewWaitIds = [waitId]
            });
        }

        using (var scope = _provider.CreateScope())
        {
            var store = scope.ServiceProvider.GetRequiredService<ICatSagaStore>();
            var maintenance = scope.ServiceProvider.GetRequiredService<ICatSagaMaintenanceStore>();
            var instance = (await store.FindByWaitAsync(waitId))!;
            Assert.That(instance.Id, Is.EqualTo(id));
            Assert.That((await maintenance.GetWaitingAsync(DateTimeOffset.UtcNow, 10)).Single().Id, Is.EqualTo(id));

            instance.Status = CatSagaStatus.Failed;
            instance.Errors = "[{\"code\":\"X-1\",\"message\":\"broken\"}]";
            await store.UpdateAsync(instance);
        }

        using (var scope = _provider.CreateScope())
        {
            var saved = (await scope.ServiceProvider.GetRequiredService<ICatSagaStore>().FindAsync(id))!;
            Assert.That(saved.Errors, Does.Contain("broken"));
        }

        using (var scope = _provider.CreateScope())
        {
            // The update set UpdatedAt to the old time, so the cleanup takes it. The foreign key deletes the wait row with it.
            var deleted = await scope.ServiceProvider.GetRequiredService<ICatSagaMaintenanceStore>().DeleteFinishedOlderThanAsync(DateTimeOffset.UtcNow);
            Assert.That(deleted, Is.EqualTo(1));
            Assert.That(await scope.ServiceProvider.GetRequiredService<ICatSagaStore>().FindByWaitAsync(waitId), Is.Null);
            Assert.That(await scope.ServiceProvider.GetRequiredService<TemplateSagaDbContext>().Set<CatSagaWaitRow>().CountAsync(), Is.EqualTo(0));
        }
    }
}

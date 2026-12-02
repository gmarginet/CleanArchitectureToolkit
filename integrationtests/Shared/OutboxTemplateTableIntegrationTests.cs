using Cat.Messaging.Abstractions;
using Cat.Outbox.Abstractions;
using Cat.Outbox.EFCore;
using Cat.Outbox.EFCore.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.EFCore.IntegrationTests;

/// <summary>
/// A context with only the outbox. Its tables come from the scripts of the template cat-outbox-table, not from EF Core.
/// </summary>
public class TemplateOutboxDbContext : DbContext
{
    public TemplateOutboxDbContext(DbContextOptions<TemplateOutboxDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.AddCatOutbox();
}

/// <summary>
/// Runs the scripts of the template cat-outbox-table as a database first developer does, and uses the EF Core store on those tables.
/// Nothing else compares the template with the model of AddCatOutbox(), so this test fails when the two drift apart.
/// Both database projects compile this file. A project adds the database, the provider and the way to run a script.
/// </summary>
[TestFixture]
public partial class OutboxTemplateTableIntegrationTests
{
    private ServiceProvider _provider = null!;

    [OneTimeSetUp]
    public async Task CreateTheTablesFromTheTemplate()
    {
        var services = new ServiceCollection();
        services.AddDbContext<TemplateOutboxDbContext>(options => UseDatabase(options, ConnectionString));
        services.AddCatOutboxEfCore<TemplateOutboxDbContext>();
        _provider = services.BuildServiceProvider();

        using var scope = _provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TemplateOutboxDbContext>();
        foreach (var file in ScriptFiles)
        {
            var script = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "OutboxTemplate", file));
            foreach (var batch in Batches(script))
            {
                await context.Database.ExecuteSqlRawAsync(batch);
            }
        }
    }

    [OneTimeTearDown]
    public async Task DisposeProvider() => await _provider.DisposeAsync();

    [TestCase("CatOutbox", typeof(CatOutboxMessage))]
    [TestCase("CatOutboxLease", typeof(CatOutboxLease))]
    public async Task TheColumnsOfTheTemplate_MatchTheModel(string table, Type entityType)
    {
        using var scope = _provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TemplateOutboxDbContext>();
        var expected = context.Model.FindEntityType(entityType)!.GetProperties().Select(property => property.GetColumnName()).ToList();

        var actual = await context.Database
            .SqlQuery<string>($"SELECT column_name AS \"Value\" FROM information_schema.columns WHERE table_name = {table}")
            .ToListAsync();

        Assert.That(actual, Is.EquivalentTo(expected));
    }

    [TestCase("CatOutbox", typeof(CatOutboxMessage))]
    [TestCase("CatOutboxLease", typeof(CatOutboxLease))]
    public async Task TheIndexesOfTheTemplate_MatchTheModel(string table, Type entityType)
    {
        // The queries of the store count on these indexes. A template without one still works, only slowly, so only this test notices.
        using var scope = _provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TemplateOutboxDbContext>();
        var expected = context.Model.FindEntityType(entityType)!.GetIndexes().Select(index => index.GetDatabaseName()).ToList();

        var actual = await context.Database.SqlQuery<string>(IndexNamesQuery(table)).ToListAsync();

        Assert.That(actual, Is.EquivalentTo(expected));
    }

    [Test]
    public async Task TheStore_WorksOnTheTablesOfTheTemplate()
    {
        var now = DateTimeOffset.UtcNow;
        using (var scope = _provider.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<ICatOutboxStore>().AddAsync(new CatOutgoingMessage
            {
                EntityName = "orders",
                Body = [1],
                ContentType = "application/json",
                MessageId = Guid.NewGuid(),
                Subject = "template",
                Properties = new Dictionary<string, string> { ["tenant"] = "acme" }
            });
            await scope.ServiceProvider.GetRequiredService<TemplateOutboxDbContext>().SaveChangesAsync();
        }

        using var work = _provider.CreateScope();
        var store = work.ServiceProvider.GetRequiredService<ICatOutboxStore>();

        Assert.That(await store.TryAcquireLeaseAsync("template", TimeSpan.FromMinutes(2)), Is.True);
        var item = (await store.GetPendingAsync(10, CatOutboxOrderScope.PerEntitySession, now)).Single();
        Assert.That(item.CreatedAt, Is.Not.EqualTo(default(DateTimeOffset)));
        await store.RecordFailedAttemptAsync(item.Id, "first", now.AddSeconds(-1));
        Assert.That((await store.GetRetryingAsync(10)).Single().LastError, Is.EqualTo("first"));
        await store.MarkFailedAsync(item.Id, "second", now);
        Assert.That(await store.GetRetryingAsync(10), Is.Empty);
        Assert.That((await store.GetFailedAsync(10, skip: 0)).Single().AttemptCount, Is.EqualTo(2));
        Assert.That(await store.RetryFailedAsync(item.Id), Is.True);
        await store.MarkSentAsync(item.Id);
        Assert.That(await store.DeleteOlderThanAsync(DateTimeOffset.UtcNow.AddMinutes(1)), Is.EqualTo(1));
        await store.ReleaseLeaseAsync("template");
    }
}

using Cat.Inbox.Abstractions;
using Cat.Inbox.EFCore;
using Cat.Inbox.EFCore.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.EFCore.IntegrationTests;

/// <summary>
/// A context with only the inbox. Its table comes from the script of the template cat-inbox-table, not from EF Core.
/// </summary>
public class TemplateInboxDbContext : DbContext
{
    public TemplateInboxDbContext(DbContextOptions<TemplateInboxDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.AddCatInbox();
}

/// <summary>
/// Runs the script of the template cat-inbox-table as a database first developer does, and uses the EF Core store on that table.
/// Nothing else compares the template with the model of AddCatInbox(), so this test fails when the two drift apart.
/// Both database projects compile this file. A project adds the database, the provider, the folder of the script and the way to run it.
/// </summary>
[TestFixture]
public partial class InboxTemplateTableIntegrationTests
{
    private const string ScriptFile = "CatInbox.sql";

    private ServiceProvider _provider = null!;

    [OneTimeSetUp]
    public async Task CreateTheTableFromTheTemplate()
    {
        var services = new ServiceCollection();
        services.AddDbContext<TemplateInboxDbContext>(options => UseDatabase(options, ConnectionString));
        services.AddCatInboxEfCore<TemplateInboxDbContext>();
        _provider = services.BuildServiceProvider();

        using var scope = _provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TemplateInboxDbContext>();
        var script = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "InboxTemplate", ScriptFile));
        foreach (var batch in Batches(script))
        {
            await context.Database.ExecuteSqlRawAsync(batch);
        }
    }

    [OneTimeTearDown]
    public async Task DisposeProvider() => await _provider.DisposeAsync();

    [SetUp]
    public async Task EmptyTheTable()
    {
        using var scope = _provider.CreateScope();
        await scope.ServiceProvider.GetRequiredService<TemplateInboxDbContext>().Set<CatInboxMessage>().ExecuteDeleteAsync();
    }

    [Test]
    public void TheCopyInTheServiceTemplate_EqualsTheOneOfTheInboxTemplate()
    {
        var item = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "InboxTemplate", ScriptFile));
        var service = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "InboxServiceTemplate", ScriptFile));

        Assert.That(service, Is.EqualTo(item));
    }

    [Test]
    public async Task TheColumnsOfTheTemplate_MatchTheModel()
    {
        using var scope = _provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TemplateInboxDbContext>();
        var expected = context.Model.FindEntityType(typeof(CatInboxMessage))!.GetProperties().Select(property => property.GetColumnName()).ToList();

        var actual = await context.Database
            .SqlQuery<string>($"SELECT column_name AS \"Value\" FROM information_schema.columns WHERE table_name = {"CatInbox"}")
            .ToListAsync();

        Assert.That(actual, Is.EquivalentTo(expected));
    }

    [Test]
    public async Task TheIndexesOfTheTemplate_MatchTheModel()
    {
        // The cleanup counts on the index of HandledAt. A template without it still works, only slowly, so only this test notices.
        using var scope = _provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TemplateInboxDbContext>();
        var expected = context.Model.FindEntityType(typeof(CatInboxMessage))!.GetIndexes().Select(index => index.GetDatabaseName()).ToList();

        var actual = await context.Database.SqlQuery<string>(IndexNamesQuery("CatInbox")).ToListAsync();

        Assert.That(actual, Is.EquivalentTo(expected));
    }

    [Test]
    public async Task TheStore_WorksOnTheTableOfTheTemplate()
    {
        var claimDuration = TimeSpan.FromMinutes(5);

        // A claim, a release, a retry that takes the released claim over and a mark in the save of the work.
        using (var scope = _provider.CreateScope())
        {
            var store = scope.ServiceProvider.GetRequiredService<ICatInboxStore>();
            Assert.That(await store.ClaimAsync("m1", "T", "a", claimDuration), Is.EqualTo(CatInboxClaimResult.Claimed));
            await store.ReleaseAsync("m1", "a");
        }

        using (var scope = _provider.CreateScope())
        {
            var store = scope.ServiceProvider.GetRequiredService<ICatInboxStore>();
            Assert.That(await store.ClaimAsync("m1", "T", "b", claimDuration), Is.EqualTo(CatInboxClaimResult.Released));
            Assert.That(await store.TakeOverAsync("m1", "b", claimDuration, CatInboxTakeOverRule.ReleasedOrExpired),
                Is.EqualTo(CatInboxTakeOverResult.Retried));
            store.MarkHandled("m1");
            await scope.ServiceProvider.GetRequiredService<TemplateInboxDbContext>().SaveChangesAsync();
        }

        // A claim that ran out, taken over by the clock of the database.
        using (var scope = _provider.CreateScope())
        {
            var store = scope.ServiceProvider.GetRequiredService<ICatInboxStore>();
            Assert.That(await store.ClaimAsync("m2", "T", "a", TimeSpan.FromMilliseconds(1)), Is.EqualTo(CatInboxClaimResult.Claimed));
        }

        await Task.Delay(TimeSpan.FromSeconds(1));
        using (var scope = _provider.CreateScope())
        {
            var store = scope.ServiceProvider.GetRequiredService<ICatInboxStore>();
            Assert.That(await store.ClaimAsync("m2", "T", "b", claimDuration), Is.EqualTo(CatInboxClaimResult.Held));
            Assert.That(await store.TakeOverAsync("m2", "b", claimDuration, CatInboxTakeOverRule.ReleasedOrExpired),
                Is.EqualTo(CatInboxTakeOverResult.TakenOver));
            Assert.That(await store.SavePendingAsync(), Is.False);
        }

        using (var scope = _provider.CreateScope())
        {
            var store = scope.ServiceProvider.GetRequiredService<ICatInboxStore>();
            Assert.That(await store.ExistsAsync("m1"), Is.True);
            Assert.That(await store.ExistsAsync("m2"), Is.False);
            Assert.That(await store.DeleteOlderThanAsync(DateTimeOffset.UtcNow.AddMinutes(1)), Is.EqualTo(2));
        }
    }
}

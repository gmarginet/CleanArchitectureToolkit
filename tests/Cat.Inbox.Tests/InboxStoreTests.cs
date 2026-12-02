using Cat.Inbox.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Inbox.Tests;

/// <summary>
/// The claim of the EF Core store on SQLite. A take over of a claim that ran out compares times in the database,
/// which SQLite cannot do, so the integration tests on SQL Server and PostgreSQL cover it.
/// </summary>
[TestFixture]
public class InboxStoreTests
{
    private static readonly TimeSpan FiveMinutes = TimeSpan.FromMinutes(5);

    private InboxTestDatabase _database = null!;

    [SetUp]
    public void SetUp() => _database = new InboxTestDatabase();

    [TearDown]
    public void TearDown() => _database.Dispose();

    private async Task<T> InScopeAsync<T>(Func<ICatInboxStore, InboxTestContext, Task<T>> work)
    {
        using var scope = _database.Provider.CreateScope();
        return await work(scope.ServiceProvider.GetRequiredService<ICatInboxStore>(), scope.ServiceProvider.GetRequiredService<InboxTestContext>());
    }

    private Task<CatInboxClaimResult> ClaimAsync(string holder, TimeSpan? duration = null) =>
        InScopeAsync((store, _) => store.ClaimAsync("m1", "T", holder, duration ?? FiveMinutes));

    private Task HandleAsync(string holder) => InScopeAsync(async (store, context) =>
    {
        await store.ClaimAsync("m1", "T", holder, FiveMinutes);
        store.MarkHandled("m1");
        return await context.SaveChangesAsync();
    });

    private Task ReleaseAsync(string holder) => InScopeAsync(async (store, _) =>
    {
        await store.ReleaseAsync("m1", holder);
        return 0;
    });

    [Test]
    public async Task Claim_OfANewMessage_SavesARunningRowAtOnce()
    {
        var result = await ClaimAsync("a");

        var row = await _database.RowAsync("m1");
        Assert.That(result, Is.EqualTo(CatInboxClaimResult.Claimed));
        Assert.That(row!.ClaimedBy, Is.EqualTo("a"));
        Assert.That(row.ClaimExpiresAt, Is.Not.Null);
    }

    [Test]
    public async Task Claim_WhileAnotherClaimRuns_IsHeld()
    {
        await ClaimAsync("a");

        Assert.That(await ClaimAsync("b"), Is.EqualTo(CatInboxClaimResult.Held));
    }

    [Test]
    public async Task Claim_OfAHandledMessage_IsHandled()
    {
        await HandleAsync("a");

        Assert.That(await ClaimAsync("b"), Is.EqualTo(CatInboxClaimResult.Handled));
    }

    [Test]
    public async Task Claim_OfAReleasedMessage_IsReleased()
    {
        await ClaimAsync("a");
        await ReleaseAsync("a");

        Assert.That(await ClaimAsync("b"), Is.EqualTo(CatInboxClaimResult.Released));
    }

    [Test]
    public async Task Claim_WhenTheInsertFailsAndNoRowExists_ThrowsTheErrorOfTheDatabase()
    {
        // The type is required, so the insert fails for another reason than a copy that got there first.
        await Assert.ThrowsAsync<DbUpdateException>(() => InScopeAsync((store, _) => store.ClaimAsync("m1", null!, "a", FiveMinutes)));

        Assert.That(await _database.RowAsync("m1"), Is.Null);
    }

    [Test]
    public async Task Claim_WithOtherChangesPending_ThrowsAndNamesThem()
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => InScopeAsync((store, context) =>
        {
            context.Add(new Payment { Id = Guid.NewGuid() });
            return store.ClaimAsync("m1", "T", "a", FiveMinutes);
        }));

        Assert.That(exception!.Message, Does.Contain("Payment (Added)").And.Contain("Save them first"));
    }

    [Test]
    public async Task MarkHandled_RidesOnTheNextSaveWithTheWork()
    {
        await InScopeAsync(async (store, context) =>
        {
            await store.ClaimAsync("m1", "T", "a", FiveMinutes);
            store.MarkHandled("m1");
            context.Add(new Payment { Id = Guid.NewGuid() });
            return await context.SaveChangesAsync();
        });

        var row = await _database.RowAsync("m1");
        Assert.That(row!.ClaimExpiresAt, Is.Null);
        Assert.That(await _database.PaymentsAsync(), Is.EqualTo(1));
        Assert.That(await InScopeAsync((store, _) => store.ExistsAsync("m1")), Is.True);
    }

    [Test]
    public async Task MarkHandled_WithoutAClaim_Throws()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => InScopeAsync((store, _) =>
        {
            store.MarkHandled("m1");
            return Task.FromResult(0);
        }));
    }

    [Test]
    public async Task MarkHandled_AfterAnotherCopyTookTheClaimOver_FailsTheSaveOfTheWork()
    {
        using var stale = _database.Provider.CreateScope();
        var staleStore = stale.ServiceProvider.GetRequiredService<ICatInboxStore>();
        var staleContext = stale.ServiceProvider.GetRequiredService<InboxTestContext>();
        await staleStore.ClaimAsync("m1", "T", "a", null);
        staleStore.MarkHandled("m1");
        staleContext.Add(new Payment { Id = Guid.NewGuid() });

        var taken = await InScopeAsync((store, _) => store.TakeOverAsync("m1", "b", null, CatInboxTakeOverRule.Always));

        Assert.That(taken, Is.EqualTo(CatInboxTakeOverResult.TakenOver));
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => staleContext.SaveChangesAsync());
        Assert.That(await _database.PaymentsAsync(), Is.Zero);
    }

    [Test]
    public async Task Release_OfARowThatTheSaveOfTheHandlerMarked_PutsItBackToRunning()
    {
        // The handler saved its work and the mark, then failed.
        await InScopeAsync(async (store, context) =>
        {
            await store.ClaimAsync("m1", "T", "a", FiveMinutes);
            store.MarkHandled("m1");
            await context.SaveChangesAsync();
            await store.ReleaseAsync("m1", "a");
            return 0;
        });

        Assert.That(await InScopeAsync((store, _) => store.ExistsAsync("m1")), Is.False);
        Assert.That(await ClaimAsync("b"), Is.EqualTo(CatInboxClaimResult.Released));
    }

    [Test]
    public async Task Release_WithAnotherToken_ChangesNothing()
    {
        await ClaimAsync("a");

        await ReleaseAsync("b");

        Assert.That(await ClaimAsync("c"), Is.EqualTo(CatInboxClaimResult.Held));
    }

    [Test]
    public async Task Release_DropsTheMarkThatIsStillPending()
    {
        await InScopeAsync(async (store, context) =>
        {
            await store.ClaimAsync("m1", "T", "a", FiveMinutes);
            store.MarkHandled("m1");
            await store.ReleaseAsync("m1", "a");
            Assert.That(await store.SavePendingAsync(), Is.False);
            return await context.SaveChangesAsync();
        });

        Assert.That(await ClaimAsync("b"), Is.EqualTo(CatInboxClaimResult.Released));
    }

    [Test]
    public async Task TakeOver_OfAReleasedRow_IsARetryAndKeepsTheRowTracked()
    {
        await ClaimAsync("a");
        await ReleaseAsync("a");

        await InScopeAsync(async (store, context) =>
        {
            Assert.That(await store.TakeOverAsync("m1", "b", FiveMinutes, CatInboxTakeOverRule.ReleasedOnly), Is.EqualTo(CatInboxTakeOverResult.Retried));
            store.MarkHandled("m1");
            return await context.SaveChangesAsync();
        });

        var row = await _database.RowAsync("m1");
        Assert.That(row!.ClaimedBy, Is.EqualTo("b"));
        Assert.That(row.ClaimExpiresAt, Is.Null);
    }

    [Test]
    public async Task TakeOver_OfARunningClaim_OnlyWhenTheRuleAllowsIt()
    {
        await ClaimAsync("a");

        var releasedOnly = await InScopeAsync((store, _) => store.TakeOverAsync("m1", "b", FiveMinutes, CatInboxTakeOverRule.ReleasedOnly));
        var notExpired = await InScopeAsync((store, _) => store.TakeOverAsync("m1", "b", FiveMinutes, CatInboxTakeOverRule.ReleasedOrExpired));
        var always = await InScopeAsync((store, _) => store.TakeOverAsync("m1", "b", FiveMinutes, CatInboxTakeOverRule.Always));

        Assert.That(releasedOnly, Is.EqualTo(CatInboxTakeOverResult.None));
        Assert.That(notExpired, Is.EqualTo(CatInboxTakeOverResult.None));
        Assert.That(always, Is.EqualTo(CatInboxTakeOverResult.TakenOver));
        Assert.That((await _database.RowAsync("m1"))!.ClaimedBy, Is.EqualTo("b"));
    }

    [Test]
    public async Task TakeOver_OfAHandledRow_TakesNothing()
    {
        await HandleAsync("a");

        var taken = await InScopeAsync((store, _) => store.TakeOverAsync("m1", "b", null, CatInboxTakeOverRule.Always));

        Assert.That(taken, Is.EqualTo(CatInboxTakeOverResult.None));
    }

    [Test]
    public async Task Release_OfACopyWhoseClaimWasTakenOver_DoesNotReleaseTheNewClaim()
    {
        await ClaimAsync("a");
        await InScopeAsync((store, _) => store.TakeOverAsync("m1", "b", null, CatInboxTakeOverRule.Always));

        await ReleaseAsync("a");

        Assert.That(await ClaimAsync("c"), Is.EqualTo(CatInboxClaimResult.Held));
    }

    [Test]
    public async Task Exists_DoesNotCountAClaimThatRuns()
    {
        await ClaimAsync("a");

        Assert.That(await InScopeAsync((store, _) => store.ExistsAsync("m1")), Is.False);
    }

    [Test]
    public async Task Add_SavesAHandledRowWithoutAClaim()
    {
        await InScopeAsync((store, context) =>
        {
            store.Add("m1", "T");
            return context.SaveChangesAsync();
        });

        Assert.That(await InScopeAsync((store, _) => store.ExistsAsync("m1")), Is.True);
        Assert.That(await ClaimAsync("a"), Is.EqualTo(CatInboxClaimResult.Handled));
    }
}

using Cat.EventProcessor.Abstractions;
using Cat.Inbox.Abstractions;
using Cat.Inbox.EFCore;
using Cat.Inbox.EFCore.Extensions;
using Cat.Messaging.Abstractions;
using Cat.Outbox.Abstractions;
using Cat.Outbox.EFCore;
using Cat.Outbox.EFCore.Extensions;
using Cat.Sagas.Abstractions;
using Cat.Sagas.EFCore;
using Cat.Sagas.EFCore.Extensions;
using Cat.Scheduling.Abstractions;
using Cat.Scheduling.EFCore;
using Cat.Scheduling.EFCore.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.EFCore.IntegrationTests;

/// <summary>
/// The tests of the outbox, the inbox and the scheduler claim store. Both database projects compile this file, so the same
/// tests run on SQL Server and on PostgreSQL. A project adds the other part of this class: the base class with its database, and the provider.
/// </summary>
public class StoreDbContext : DbContext
{
    public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        Cat.Outbox.EFCore.ModelBuilderExtensions.AddCatOutbox(modelBuilder);
        Cat.Inbox.EFCore.ModelBuilderExtensions.AddCatInbox(modelBuilder);
        Cat.Scheduling.EFCore.ModelBuilderExtensions.AddCatScheduling(modelBuilder);
        Cat.Sagas.EFCore.ModelBuilderExtensions.AddCatSagas(modelBuilder);
    }
}

[TestFixture]
public partial class EfCoreStoreIntegrationTests
{
    private static readonly DateTimeOffset Due = new(2030, 1, 1, 8, 0, 0, TimeSpan.Zero);

    private static bool _created;
    private ServiceProvider _provider = null!;

    [SetUp]
    public async Task SetUp()
    {
        var services = new ServiceCollection();
        services.AddDbContext<StoreDbContext>(options => UseDatabase(options, ConnectionString));
        services.AddCatOutboxEfCore<StoreDbContext>();
        services.AddCatInboxEfCore<StoreDbContext>();
        services.AddCatSchedulingEFCore<StoreDbContext>();
        services.AddCatSagasEFCore<StoreDbContext>();
        _provider = services.BuildServiceProvider();

        using var scope = _provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
        if (!_created)
        {
            await context.Database.EnsureCreatedAsync();
            _created = true;
        }

        await context.Set<CatOutboxMessage>().ExecuteDeleteAsync();
        await context.Set<CatOutboxLease>().ExecuteDeleteAsync();
        await context.Set<CatInboxMessage>().ExecuteDeleteAsync();
        await context.Set<CatJobRun>().ExecuteDeleteAsync();
        await context.Set<CatSagaWaitRow>().ExecuteDeleteAsync();
        await context.Set<CatSagaInstance>().ExecuteDeleteAsync();
    }

    [TearDown]
    public async Task TearDown() => await _provider.DisposeAsync();

    private static CatOutgoingMessage NewMessage(string subject) => new()
    {
        EntityName = "orders",
        Kind = CatMessageKind.Event,
        Body = [1, 2, 3],
        ContentType = "application/json",
        MessageId = Guid.NewGuid(),
        CorrelationId = Guid.NewGuid(),
        Subject = subject,
        Properties = new Dictionary<string, string> { ["tenant"] = "acme" }
    };

    private static Task<IReadOnlyList<CatOutboxItem>> PendingAsync(ICatOutboxStore store, int maxCount = 10,
        CatOutboxOrderScope orderScope = CatOutboxOrderScope.PerEntitySession) =>
        store.GetPendingAsync(maxCount, orderScope, DateTimeOffset.UtcNow);

    // The scope is the unit of work. Saving it writes what the stores added.
    private async Task InScopeAsync(Func<IServiceProvider, Task> work, bool save = false)
    {
        using var scope = _provider.CreateScope();
        await work(scope.ServiceProvider);
        if (save) await scope.ServiceProvider.GetRequiredService<StoreDbContext>().SaveChangesAsync();
    }

    [Test]
    public async Task Outbox_ManyRowsInOneSave_ComeBackInTheOrderTheyWereAdded()
    {
        // EF Core inserts these rows in one batch, in the order of their key. The sender sends the rows of one entity and session
        // in the order of CreatedAt, so each row must get a later CreatedAt than the row added before it, also after the database rounds it.
        var subjects = Enumerable.Range(0, 40).Select(number => $"step.{number:D2}").ToList();
        await InScopeAsync(async services =>
        {
            var store = services.GetRequiredService<ICatOutboxStore>();
            foreach (var subject in subjects)
            {
                var message = NewMessage(subject);
                message.SessionId = "order-1";
                await store.AddAsync(message);
            }
        }, save: true);

        await InScopeAsync(async services =>
        {
            var rows = await services.GetRequiredService<StoreDbContext>().Set<CatOutboxMessage>()
                .OrderBy(row => row.CreatedAt).ToListAsync();
            Assert.That(rows.Select(row => row.Subject), Is.EqualTo(subjects));
            Assert.That(rows.Select(row => row.CreatedAt).Distinct().Count(), Is.EqualTo(subjects.Count));

            var pending = await PendingAsync(services.GetRequiredService<ICatOutboxStore>(), maxCount: 50);
            Assert.That(pending.Select(item => item.Message.Subject), Is.EqualTo(subjects));
        });
    }

    [Test]
    public async Task Outbox_AScheduledTimeWithAnOffset_IsSavedAndComesBackAsTheSameMoment()
    {
        // PostgreSQL only stores a time with offset 0, so the store puts the time of the developer in UTC first.
        var scheduledAt = new DateTimeOffset(2030, 12, 24, 9, 0, 0, TimeSpan.FromHours(1));
        await InScopeAsync(async services =>
        {
            var message = NewMessage("reminder");
            message.ScheduledAt = scheduledAt;
            await services.GetRequiredService<ICatOutboxStore>().AddAsync(message);
        }, save: true);

        await InScopeAsync(async services =>
        {
            var item = (await PendingAsync(services.GetRequiredService<ICatOutboxStore>())).Single();
            Assert.That(item.Message.ScheduledAt, Is.EqualTo(scheduledAt));
            Assert.That(item.Message.ScheduledAt!.Value.Offset, Is.EqualTo(TimeSpan.Zero));
        });
    }

    [Test]
    public async Task Outbox_AddThenGetPending_ReturnsTheMessageWithItsContent()
    {
        var message = NewMessage("order.placed");
        await InScopeAsync(services => services.GetRequiredService<ICatOutboxStore>().AddAsync(message), save: true);

        await InScopeAsync(async services =>
        {
            var pending = await PendingAsync(services.GetRequiredService<ICatOutboxStore>());

            var item = pending.Single();
            Assert.That(item.Message.Subject, Is.EqualTo("order.placed"));
            Assert.That(item.Message.Body, Is.EqualTo(new byte[] { 1, 2, 3 }));
            Assert.That(item.Message.MessageId, Is.EqualTo(message.MessageId));
            Assert.That(item.Message.Kind, Is.EqualTo(CatMessageKind.Event));
            Assert.That(item.Message.Properties, Is.EqualTo(new Dictionary<string, string> { ["tenant"] = "acme" }));
        });
    }

    [Test]
    public async Task Outbox_AddInsideAnActivity_SendsTheMessageWithTheTraceParentAsItsDiagnosticId()
    {
        using var activity = new System.Diagnostics.Activity("caller");
        activity.SetIdFormat(System.Diagnostics.ActivityIdFormat.W3C);
        activity.Start();
        var traceParent = activity.Id;
        await InScopeAsync(services => services.GetRequiredService<ICatOutboxStore>().AddAsync(NewMessage("traced")), save: true);
        activity.Stop();

        await InScopeAsync(async services =>
        {
            var pending = await PendingAsync(services.GetRequiredService<ICatOutboxStore>());

            Assert.That(pending.Single().Message.Properties["Diagnostic-Id"], Is.EqualTo(traceParent));
        });
    }

    [Test]
    public async Task Outbox_AddOutsideAnActivity_AddsNoDiagnosticId()
    {
        System.Diagnostics.Activity.Current = null;
        await InScopeAsync(services => services.GetRequiredService<ICatOutboxStore>().AddAsync(NewMessage("untraced")), save: true);

        await InScopeAsync(async services =>
        {
            var pending = await PendingAsync(services.GetRequiredService<ICatOutboxStore>());

            Assert.That(pending.Single().Message.Properties.ContainsKey("Diagnostic-Id"), Is.False);
        });
    }

    [Test]
    public async Task Outbox_GetPending_ReturnsTheOldestFirstAndHonoursTheLimit()
    {
        foreach (var subject in new[] { "first", "second", "third" })
        {
            await InScopeAsync(services => services.GetRequiredService<ICatOutboxStore>().AddAsync(NewMessage(subject)), save: true);
            await Task.Delay(20);
        }

        await InScopeAsync(async services =>
        {
            var pending = await PendingAsync(services.GetRequiredService<ICatOutboxStore>(), maxCount: 2);

            Assert.That(pending.Select(item => item.Message.Subject), Is.EqualTo(new[] { "first", "second" }));
        });
    }

    [Test]
    public async Task Outbox_MarkSent_RemovesTheMessageFromThePendingList()
    {
        await InScopeAsync(services => services.GetRequiredService<ICatOutboxStore>().AddAsync(NewMessage("a")), save: true);
        await InScopeAsync(services => services.GetRequiredService<ICatOutboxStore>().AddAsync(NewMessage("b")), save: true);

        await InScopeAsync(async services =>
        {
            var store = services.GetRequiredService<ICatOutboxStore>();
            var first = (await PendingAsync(store)).First();
            await store.MarkSentAsync(first.Id);

            var pending = await PendingAsync(store);
            Assert.That(pending, Has.Count.EqualTo(1));
            Assert.That(pending.Single().Id, Is.Not.EqualTo(first.Id));
        });
    }

    [Test]
    public async Task Outbox_DeleteOlderThan_DeletesOnlyTheSentRowsBeforeTheLimit()
    {
        var oldSent = Guid.NewGuid();
        var newSent = Guid.NewGuid();
        var pending = Guid.NewGuid();
        await InScopeAsync(services =>
        {
            services.GetRequiredService<StoreDbContext>().Set<CatOutboxMessage>().AddRange(
                NewRow(oldSent, DateTimeOffset.UtcNow.AddDays(-10), DateTimeOffset.UtcNow.AddDays(-10)),
                NewRow(newSent, DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(-1)),
                NewRow(pending, DateTimeOffset.UtcNow.AddDays(-10), null));
            return Task.CompletedTask;
        }, save: true);

        int deleted = 0;
        await InScopeAsync(async services =>
            deleted = await services.GetRequiredService<ICatOutboxStore>().DeleteOlderThanAsync(DateTimeOffset.UtcNow.AddDays(-5)));

        Assert.That(deleted, Is.EqualTo(1));
        await InScopeAsync(async services =>
        {
            var ids = await services.GetRequiredService<StoreDbContext>().Set<CatOutboxMessage>().Select(row => row.Id).ToListAsync();
            Assert.That(ids, Is.EquivalentTo(new[] { newSent, pending }));
        });
    }

    private static CatOutboxMessage NewRow(Guid id, DateTimeOffset createdAt, DateTimeOffset? sentAt, string entityName = "orders",
        string? sessionId = null, int attemptCount = 0, DateTimeOffset? nextAttemptAt = null, DateTimeOffset? failedAt = null) => new()
    {
        Id = id,
        CreatedAt = createdAt,
        SentAt = sentAt,
        EntityName = entityName,
        SessionId = sessionId,
        AttemptCount = attemptCount,
        NextAttemptAt = nextAttemptAt,
        FailedAt = failedAt,
        ContentType = "application/json",
        Subject = id.ToString()
    };

    private async Task AddRowsAsync(params CatOutboxMessage[] rows) =>
        await InScopeAsync(services =>
        {
            services.GetRequiredService<StoreDbContext>().Set<CatOutboxMessage>().AddRange(rows);
            return Task.CompletedTask;
        }, save: true);

    private async Task<CatOutboxMessage> RowAsync(Guid id)
    {
        using var scope = _provider.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<StoreDbContext>().Set<CatOutboxMessage>().AsNoTracking().SingleAsync(row => row.Id == id);
    }

    private async Task<List<Guid>> PendingIdsAsync(CatOutboxOrderScope orderScope)
    {
        using var scope = _provider.CreateScope();
        var pending = await PendingAsync(scope.ServiceProvider.GetRequiredService<ICatOutboxStore>(), orderScope: orderScope);
        return pending.Select(item => item.Id).ToList();
    }

    [Test]
    public async Task Outbox_GetPending_PerEntitySession_GivesOnlyTheFirstRowOfABlockedKey()
    {
        var now = DateTimeOffset.UtcNow;
        Guid failing = Guid.NewGuid(), behind = Guid.NewGuid(), otherEntity = Guid.NewGuid(), otherSession = Guid.NewGuid();
        await AddRowsAsync(
            NewRow(failing, now.AddMinutes(-5), null, attemptCount: 2),
            NewRow(behind, now.AddMinutes(-4), null),
            NewRow(otherEntity, now.AddMinutes(-3), null, entityName: "payments"),
            NewRow(otherSession, now.AddMinutes(-2), null, sessionId: "b"));

        var ids = await PendingIdsAsync(CatOutboxOrderScope.PerEntitySession);

        Assert.That(ids, Is.EqualTo(new[] { failing, otherEntity, otherSession }));
    }

    [Test]
    public async Task Outbox_GetPending_Global_GivesOnlyTheFirstRowWhenItFailedBefore()
    {
        var now = DateTimeOffset.UtcNow;
        Guid failing = Guid.NewGuid(), otherEntity = Guid.NewGuid();
        await AddRowsAsync(
            NewRow(failing, now.AddMinutes(-5), null, attemptCount: 1),
            NewRow(otherEntity, now.AddMinutes(-3), null, entityName: "payments"));

        var ids = await PendingIdsAsync(CatOutboxOrderScope.Global);

        Assert.That(ids, Is.EqualTo(new[] { failing }));
    }

    [Test]
    public async Task Outbox_GetPending_None_HoldsBackNothing()
    {
        var now = DateTimeOffset.UtcNow;
        Guid failing = Guid.NewGuid(), behind = Guid.NewGuid();
        await AddRowsAsync(
            NewRow(failing, now.AddMinutes(-5), null, attemptCount: 3),
            NewRow(behind, now.AddMinutes(-4), null));

        var ids = await PendingIdsAsync(CatOutboxOrderScope.None);

        Assert.That(ids, Is.EqualTo(new[] { failing, behind }));
    }

    [Test]
    public async Task Outbox_GetPending_LeavesOutARowWaitingForItsNextTryAndTheRowsBehindIt()
    {
        var now = DateTimeOffset.UtcNow;
        Guid waiting = Guid.NewGuid(), behind = Guid.NewGuid(), other = Guid.NewGuid();
        await AddRowsAsync(
            NewRow(waiting, now.AddMinutes(-5), null, attemptCount: 1, nextAttemptAt: now.AddMinutes(1)),
            NewRow(behind, now.AddMinutes(-4), null),
            NewRow(other, now.AddMinutes(-3), null, entityName: "payments"));

        var ids = await PendingIdsAsync(CatOutboxOrderScope.PerEntitySession);

        Assert.That(ids, Is.EqualTo(new[] { other }));
    }

    [Test]
    public async Task Outbox_GetPending_AFailedRowHoldsBackNothing()
    {
        var now = DateTimeOffset.UtcNow;
        Guid failed = Guid.NewGuid(), behind = Guid.NewGuid();
        await AddRowsAsync(
            NewRow(failed, now.AddMinutes(-5), null, attemptCount: 15, failedAt: now.AddMinutes(-1)),
            NewRow(behind, now.AddMinutes(-4), null));

        var ids = await PendingIdsAsync(CatOutboxOrderScope.Global);

        Assert.That(ids, Is.EqualTo(new[] { behind }));
    }

    [Test]
    public async Task Outbox_GetPending_ARowWithBrokenProperties_ComesBackWithAReadError()
    {
        var now = DateTimeOffset.UtcNow;
        var broken = NewRow(Guid.NewGuid(), now.AddMinutes(-5), null);
        broken.PropertiesJson = "{\"tenant\": \"acme\"";
        var fine = NewRow(Guid.NewGuid(), now.AddMinutes(-4), null, entityName: "payments");
        await AddRowsAsync(broken, fine);

        using var scope = _provider.CreateScope();
        var pending = await PendingAsync(scope.ServiceProvider.GetRequiredService<ICatOutboxStore>());

        Assert.That(pending, Has.Count.EqualTo(2));
        Assert.That(pending[0].ReadError, Does.StartWith("System.Text.Json.JsonException"));
        Assert.That(pending[0].Message.EntityName, Is.EqualTo("orders"));
        Assert.That(pending[1].ReadError, Is.Null);
    }

    [Test]
    public async Task Outbox_RecordFailedAttempt_CountsTheTryAndKeepsTheErrorAndTheNextTry()
    {
        var id = Guid.NewGuid();
        var next = new DateTimeOffset(2030, 1, 1, 8, 0, 5, TimeSpan.Zero);
        await AddRowsAsync(NewRow(id, DateTimeOffset.UtcNow, null));

        await InScopeAsync(services => services.GetRequiredService<ICatOutboxStore>().RecordFailedAttemptAsync(id, new string('x', 3000), next));
        await InScopeAsync(services => services.GetRequiredService<ICatOutboxStore>().RecordFailedAttemptAsync(id, "second", next));

        var row = await RowAsync(id);
        Assert.That(row.AttemptCount, Is.EqualTo(2));
        Assert.That(row.LastError, Is.EqualTo("second"));
        Assert.That(row.NextAttemptAt, Is.EqualTo(next));
        Assert.That(row.FailedAt, Is.Null);
    }

    [Test]
    public async Task Outbox_MarkFailed_CutsALongErrorAndShowsTheRowInTheFailedList()
    {
        var id = Guid.NewGuid();
        var failedAt = new DateTimeOffset(2030, 1, 1, 9, 0, 0, TimeSpan.Zero);
        await AddRowsAsync(NewRow(id, DateTimeOffset.UtcNow, null, attemptCount: 14, nextAttemptAt: failedAt));

        await InScopeAsync(services => services.GetRequiredService<ICatOutboxStore>().MarkFailedAsync(id, new string('x', 3000), failedAt));

        await InScopeAsync(async services =>
        {
            var failed = (await services.GetRequiredService<ICatOutboxStore>().GetFailedAsync(10)).Single();
            Assert.That(failed.Id, Is.EqualTo(id));
            Assert.That(failed.AttemptCount, Is.EqualTo(15));
            Assert.That(failed.FailedAt, Is.EqualTo(failedAt));
            Assert.That(failed.LastError, Has.Length.EqualTo(CatOutboxFailedItem.LastErrorMaxLength));
        });
        Assert.That((await RowAsync(id)).NextAttemptAt, Is.Null);
    }

    [Test]
    public async Task Outbox_GetFailed_PagesInTheOrderOfTheFailure()
    {
        var now = DateTimeOffset.UtcNow;
        Guid first = Guid.NewGuid(), second = Guid.NewGuid(), third = Guid.NewGuid();
        await AddRowsAsync(
            NewRow(third, now.AddMinutes(-9), null, attemptCount: 15, failedAt: now.AddMinutes(-1)),
            NewRow(first, now.AddMinutes(-8), null, attemptCount: 15, failedAt: now.AddMinutes(-3)),
            NewRow(second, now.AddMinutes(-7), null, attemptCount: 15, failedAt: now.AddMinutes(-2)),
            NewRow(Guid.NewGuid(), now.AddMinutes(-6), null, attemptCount: 2, nextAttemptAt: now));

        await InScopeAsync(async services =>
        {
            var store = services.GetRequiredService<ICatOutboxStore>();
            var page1 = await store.GetFailedAsync(2);
            var page2 = await store.GetFailedAsync(2, skip: 2);
            Assert.That(page1.Select(item => item.Id), Is.EqualTo(new[] { first, second }));
            Assert.That(page2.Select(item => item.Id), Is.EqualTo(new[] { third }));
        });
    }

    [Test]
    public async Task Outbox_GetRetrying_ListsThePendingRowsThatFailedAtLeastOnce_OldestFirst()
    {
        var now = DateTimeOffset.UtcNow;
        var next = new DateTimeOffset(2030, 1, 1, 8, 5, 0, TimeSpan.Zero);
        Guid older = Guid.NewGuid(), newer = Guid.NewGuid(), oldest = Guid.NewGuid();
        await AddRowsAsync(
            NewRow(newer, now.AddMinutes(-2), null, entityName: "payments", attemptCount: 1, nextAttemptAt: next),
            NewRow(oldest, now.AddMinutes(-9), null, attemptCount: 40, nextAttemptAt: next),
            NewRow(older, now.AddMinutes(-5), null, sessionId: "b", attemptCount: 3, nextAttemptAt: next),
            NewRow(Guid.NewGuid(), now.AddMinutes(-8), null),
            NewRow(Guid.NewGuid(), now.AddMinutes(-7), null, attemptCount: 15, failedAt: now),
            NewRow(Guid.NewGuid(), now.AddMinutes(-6), now, attemptCount: 2));
        await InScopeAsync(services => services.GetRequiredService<ICatOutboxStore>().RecordFailedAttemptAsync(oldest, "the topic is missing", next));

        await InScopeAsync(async services =>
        {
            var store = services.GetRequiredService<ICatOutboxStore>();
            var page1 = await store.GetRetryingAsync(2);
            var page2 = await store.GetRetryingAsync(2, skip: 2);

            Assert.That(page1.Select(item => item.Id), Is.EqualTo(new[] { oldest, older }));
            Assert.That(page2.Select(item => item.Id), Is.EqualTo(new[] { newer }));
            Assert.That(page1[0].AttemptCount, Is.EqualTo(41));
            Assert.That(page1[0].LastError, Is.EqualTo("the topic is missing"));
            Assert.That(page1[0].NextAttemptAt, Is.EqualTo(next));
            Assert.That(page1[0].EntityName, Is.EqualTo("orders"));
            Assert.That(page1[1].SessionId, Is.EqualTo("b"));
        });
    }

    [Test]
    public async Task Outbox_GetPending_FillsTheStoredTime()
    {
        await InScopeAsync(services => services.GetRequiredService<ICatOutboxStore>().AddAsync(NewMessage("created")), save: true);

        await InScopeAsync(async services =>
        {
            var item = (await PendingAsync(services.GetRequiredService<ICatOutboxStore>())).Single();
            var row = await services.GetRequiredService<StoreDbContext>().Set<CatOutboxMessage>().AsNoTracking().SingleAsync();
            Assert.That(item.CreatedAt, Is.EqualTo(row.CreatedAt));
            Assert.That(item.CreatedAt, Is.Not.EqualTo(default(DateTimeOffset)));
        });
    }

    [Test]
    public async Task Outbox_RetryFailed_MakesTheRowPendingAgain()
    {
        var now = DateTimeOffset.UtcNow;
        Guid failed = Guid.NewGuid(), pending = Guid.NewGuid();
        await AddRowsAsync(
            NewRow(failed, now.AddMinutes(-5), null, attemptCount: 15, failedAt: now),
            NewRow(pending, now.AddMinutes(-4), null, entityName: "payments"));

        bool retried = false, again = true;
        await InScopeAsync(async services => retried = await services.GetRequiredService<ICatOutboxStore>().RetryFailedAsync(failed));
        await InScopeAsync(async services => again = await services.GetRequiredService<ICatOutboxStore>().RetryFailedAsync(pending));

        Assert.That(retried, Is.True);
        Assert.That(again, Is.False, "A row that is not failed is not retried.");
        var row = await RowAsync(failed);
        Assert.That(row.FailedAt, Is.Null);
        Assert.That(row.AttemptCount, Is.EqualTo(0));
        Assert.That(await PendingIdsAsync(CatOutboxOrderScope.PerEntitySession), Is.EqualTo(new[] { failed, pending }));
    }

    [Test]
    public async Task Outbox_RetryAllFailed_MakesEveryFailedRowPendingAgain()
    {
        var now = DateTimeOffset.UtcNow;
        await AddRowsAsync(
            NewRow(Guid.NewGuid(), now.AddMinutes(-5), null, attemptCount: 15, failedAt: now),
            NewRow(Guid.NewGuid(), now.AddMinutes(-4), null, entityName: "payments", attemptCount: 15, failedAt: now),
            NewRow(Guid.NewGuid(), now.AddMinutes(-3), now));

        int retried = 0;
        await InScopeAsync(async services => retried = await services.GetRequiredService<ICatOutboxStore>().RetryAllFailedAsync());

        Assert.That(retried, Is.EqualTo(2));
        Assert.That(await PendingIdsAsync(CatOutboxOrderScope.PerEntitySession), Has.Count.EqualTo(2));
    }

    [Test]
    public async Task Outbox_DeleteOlderThanAndDeleteFailed_WithMoreRowsThanOneChunk_DeleteThemAll()
    {
        // The store deletes 1000 rows per statement, so 2500 old sent rows take three statements.
        var now = DateTimeOffset.UtcNow;
        var oldSent = Enumerable.Range(0, 2500).Select(_ => NewRow(Guid.NewGuid(), now.AddDays(-100), now.AddDays(-100))).ToArray();
        var oldFailed = Enumerable.Range(0, 1200).Select(_ => NewRow(Guid.NewGuid(), now.AddDays(-100), null, failedAt: now.AddDays(-100))).ToArray();
        var kept = Guid.NewGuid();
        await AddRowsAsync([.. oldSent, .. oldFailed, NewRow(kept, now.AddDays(-1), now.AddDays(-1))]);

        int deletedSent = 0, deletedFailed = 0;
        await InScopeAsync(async services =>
        {
            var store = services.GetRequiredService<ICatOutboxStore>();
            deletedSent = await store.DeleteOlderThanAsync(now.AddDays(-30));
            deletedFailed = await store.DeleteFailedOlderThanAsync(now.AddDays(-30));
        });

        Assert.That(deletedSent, Is.EqualTo(2500));
        Assert.That(deletedFailed, Is.EqualTo(1200));
        await InScopeAsync(async services =>
        {
            var left = await services.GetRequiredService<StoreDbContext>().Set<CatOutboxMessage>().Select(row => row.Id).ToListAsync();
            Assert.That(left, Is.EqualTo(new[] { kept }));
        });
    }

    [Test]
    public async Task Outbox_DeleteFailedOlderThan_DeletesOnlyTheFailedRowsBeforeTheLimit()
    {
        var now = DateTimeOffset.UtcNow;
        Guid oldFailed = Guid.NewGuid(), newFailed = Guid.NewGuid(), oldSent = Guid.NewGuid(), pending = Guid.NewGuid();
        await AddRowsAsync(
            NewRow(oldFailed, now.AddDays(-100), null, failedAt: now.AddDays(-95)),
            NewRow(newFailed, now.AddDays(-10), null, failedAt: now.AddDays(-9)),
            NewRow(oldSent, now.AddDays(-100), now.AddDays(-100)),
            NewRow(pending, now.AddDays(-100), null));

        int deleted = 0;
        await InScopeAsync(async services =>
            deleted = await services.GetRequiredService<ICatOutboxStore>().DeleteFailedOlderThanAsync(now.AddDays(-90)));

        Assert.That(deleted, Is.EqualTo(1));
        await InScopeAsync(async services =>
        {
            var ids = await services.GetRequiredService<StoreDbContext>().Set<CatOutboxMessage>().Select(row => row.Id).ToListAsync();
            Assert.That(ids, Is.EquivalentTo(new[] { newFailed, oldSent, pending }));
        });
    }

    private async Task<bool> TryLeaseAsync(string holder, TimeSpan duration)
    {
        using var scope = _provider.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ICatOutboxStore>().TryAcquireLeaseAsync(holder, duration);
    }

    [Test]
    public async Task OutboxLease_OneHolderAtATime_AndTheHolderCanRenew()
    {
        Assert.That(await TryLeaseAsync("a", TimeSpan.FromMinutes(2)), Is.True, "The first call creates the lease.");
        Assert.That(await TryLeaseAsync("b", TimeSpan.FromMinutes(2)), Is.False);
        Assert.That(await TryLeaseAsync("a", TimeSpan.FromMinutes(2)), Is.True, "The holder renews.");
        Assert.That(await TryLeaseAsync("b", TimeSpan.FromMinutes(2)), Is.False);
    }

    [Test]
    public async Task OutboxLease_AfterRelease_AnotherSenderTakesItAtOnce()
    {
        await TryLeaseAsync("a", TimeSpan.FromMinutes(2));

        await InScopeAsync(services => services.GetRequiredService<ICatOutboxStore>().ReleaseLeaseAsync("a"));

        Assert.That(await TryLeaseAsync("b", TimeSpan.FromMinutes(2)), Is.True);
    }

    [Test]
    public async Task OutboxLease_ReleaseByAnotherSender_DoesNothing()
    {
        await TryLeaseAsync("a", TimeSpan.FromMinutes(2));

        await InScopeAsync(services => services.GetRequiredService<ICatOutboxStore>().ReleaseLeaseAsync("b"));

        Assert.That(await TryLeaseAsync("b", TimeSpan.FromMinutes(2)), Is.False);
    }

    [Test]
    public async Task OutboxLease_WhenItRunsOut_AnotherSenderTakesIt()
    {
        await TryLeaseAsync("a", TimeSpan.FromMinutes(2));
        Assert.That(await TryLeaseAsync("a", TimeSpan.FromSeconds(1)), Is.True, "The holder renews it for one second.");

        await Task.Delay(TimeSpan.FromSeconds(2));

        Assert.That(await TryLeaseAsync("b", TimeSpan.FromMinutes(2)), Is.True);
        Assert.That(await TryLeaseAsync("a", TimeSpan.FromMinutes(2)), Is.False);
    }

    [Test]
    public async Task OutboxLease_ManySendersAtTheFirstRound_OnlyOneWins()
    {
        var results = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(i => Task.Run(() => TryLeaseAsync("sender" + i, TimeSpan.FromMinutes(2)))));

        Assert.That(results.Count(won => won), Is.EqualTo(1));
    }

    [Test]
    public async Task Inbox_AddThenExists_FindsTheMessage()
    {
        await InScopeAsync(services => { services.GetRequiredService<ICatInboxStore>().Add("m1", "T"); return Task.CompletedTask; }, save: true);

        await InScopeAsync(async services =>
        {
            var store = services.GetRequiredService<ICatInboxStore>();
            Assert.That(await store.ExistsAsync("m1"), Is.True);
            Assert.That(await store.ExistsAsync("other"), Is.False);
        });
    }

    [Test]
    public async Task Inbox_AddOfTheSameMessageTwice_IsStoppedByTheKey()
    {
        await InScopeAsync(services => { services.GetRequiredService<ICatInboxStore>().Add("m1", "T"); return Task.CompletedTask; }, save: true);

        await Assert.ThrowsAsync<DbUpdateException>(() =>
            InScopeAsync(services => { services.GetRequiredService<ICatInboxStore>().Add("m1", "T"); return Task.CompletedTask; }, save: true));
    }

    [Test]
    public async Task Inbox_DeleteOlderThan_DeletesOnlyTheRowsHandledBeforeTheLimit()
    {
        await InScopeAsync(services =>
        {
            services.GetRequiredService<StoreDbContext>().Set<CatInboxMessage>().AddRange(
                new CatInboxMessage { MessageId = "old", MessageType = "T", HandledAt = DateTimeOffset.UtcNow.AddDays(-10) },
                new CatInboxMessage { MessageId = "new", MessageType = "T", HandledAt = DateTimeOffset.UtcNow.AddDays(-1) });
            return Task.CompletedTask;
        }, save: true);

        int deleted = 0;
        await InScopeAsync(async services =>
            deleted = await services.GetRequiredService<ICatInboxStore>().DeleteOlderThanAsync(DateTimeOffset.UtcNow.AddDays(-5)));

        Assert.That(deleted, Is.EqualTo(1));
        await InScopeAsync(async services =>
        {
            var store = services.GetRequiredService<ICatInboxStore>();
            Assert.That(await store.ExistsAsync("old"), Is.False);
            Assert.That(await store.ExistsAsync("new"), Is.True);
        });
    }

    [Test]
    public async Task Inbox_DeleteOlderThan_DeletesMoreRowsThanOneBatch()
    {
        // The store deletes in batches of 1000 until a batch is not full.
        var old = DateTimeOffset.UtcNow.AddDays(-10);
        await InScopeAsync(services =>
        {
            var rows = services.GetRequiredService<StoreDbContext>().Set<CatInboxMessage>();
            rows.AddRange(Enumerable.Range(0, 2500)
                .Select(i => new CatInboxMessage { MessageId = "old" + i, MessageType = "T", HandledAt = old.AddSeconds(i) }));
            rows.Add(new CatInboxMessage { MessageId = "new", MessageType = "T", HandledAt = DateTimeOffset.UtcNow });
            return Task.CompletedTask;
        }, save: true);

        int deleted = 0;
        await InScopeAsync(async services =>
            deleted = await services.GetRequiredService<ICatInboxStore>().DeleteOlderThanAsync(DateTimeOffset.UtcNow.AddDays(-5)));

        Assert.That(deleted, Is.EqualTo(2500));
        await InScopeAsync(async services => Assert.That(await services.GetRequiredService<ICatInboxStore>().ExistsAsync("new"), Is.True));
    }

    [Test]
    public async Task Inbox_DeleteOlderThan_TakesATimeWithAnOffset()
    {
        await InScopeAsync(services =>
        {
            services.GetRequiredService<StoreDbContext>().Set<CatInboxMessage>().Add(
                new CatInboxMessage { MessageId = "old", MessageType = "T", HandledAt = DateTimeOffset.UtcNow.AddDays(-10) });
            return Task.CompletedTask;
        }, save: true);

        // Npgsql only writes a time with offset 0 to a timestamp with time zone, so the store turns a local time into UTC.
        var local = DateTimeOffset.UtcNow.AddDays(-5).ToOffset(TimeSpan.FromHours(2));
        int deleted = 0;
        await InScopeAsync(async services => deleted = await services.GetRequiredService<ICatInboxStore>().DeleteOlderThanAsync(local));

        Assert.That(deleted, Is.EqualTo(1));
    }

    [Test]
    public async Task ClaimStore_FirstClaimOfARun_Claims()
    {
        var store = _provider.GetRequiredService<ICatJobClaimStore>();

        var result = await store.TryClaimAsync("job", Due, Due, true, TimeSpan.FromMinutes(5));

        Assert.That(result.Status, Is.EqualTo(CatJobClaimStatus.Claimed));
        Assert.That(result.Claim!.JobName, Is.EqualTo("job"));
        Assert.That(result.Claim.DueTime, Is.EqualTo(Due));
    }

    [Test]
    public async Task ClaimStore_SecondClaimOfTheSameRun_IsTakenByOther()
    {
        var store = _provider.GetRequiredService<ICatJobClaimStore>();
        await store.TryClaimAsync("job", Due, Due, true, TimeSpan.FromMinutes(5));

        var second = await store.TryClaimAsync("job", Due, Due, true, TimeSpan.FromMinutes(5));

        Assert.That(second.Status, Is.EqualTo(CatJobClaimStatus.TakenByOther));
    }

    [Test]
    public async Task ClaimStore_WhenARunIsStillRunningAndOverlapIsNotAllowed_IsBusy()
    {
        var store = _provider.GetRequiredService<ICatJobClaimStore>();
        await store.TryClaimAsync("job", Due, Due, false, TimeSpan.FromMinutes(5));

        var next = await store.TryClaimAsync("job", Due.AddMinutes(1), Due.AddMinutes(1), false, TimeSpan.FromMinutes(5));

        Assert.That(next.Status, Is.EqualTo(CatJobClaimStatus.Busy));
    }

    [Test]
    public async Task ClaimStore_WhenTheRunningClaimIsOlderThanTheDeadLimit_ClaimsAgain()
    {
        var store = _provider.GetRequiredService<ICatJobClaimStore>();
        await store.TryClaimAsync("job", Due, Due, false, TimeSpan.FromMinutes(5));

        var next = await store.TryClaimAsync("job", Due.AddMinutes(10), Due.AddMinutes(10), false, TimeSpan.FromMinutes(5));

        Assert.That(next.Status, Is.EqualTo(CatJobClaimStatus.Claimed));
    }

    [Test]
    public async Task ClaimStore_Complete_SavesTheResultAndFreesTheJob()
    {
        var store = _provider.GetRequiredService<ICatJobClaimStore>();
        var claim = (await store.TryClaimAsync("job", Due, Due, false, TimeSpan.FromMinutes(5))).Claim!;

        await store.CompleteAsync(claim, new CatJobRunResult(CatJobRunStatus.Succeeded, null, 1), Due.AddSeconds(30));

        using var scope = _provider.CreateScope();
        var row = await scope.ServiceProvider.GetRequiredService<StoreDbContext>().Set<CatJobRun>().SingleAsync();
        Assert.That(row.Status, Is.EqualTo(CatJobRunStatus.Succeeded));
        Assert.That(row.Attempts, Is.EqualTo(1));
        Assert.That(row.FinishedAt, Is.Not.Null);
        var next = await store.TryClaimAsync("job", Due.AddMinutes(1), Due.AddMinutes(1), false, TimeSpan.FromMinutes(5));
        Assert.That(next.Status, Is.EqualTo(CatJobClaimStatus.Claimed));
    }

    [Test]
    public async Task ClaimStore_GetLastDueTime_ReturnsTheLatestRunOfTheJob()
    {
        var store = _provider.GetRequiredService<ICatJobClaimStore>();
        Assert.That(await store.GetLastDueTimeAsync("job"), Is.Null);
        await store.TryClaimAsync("job", Due, Due, true, TimeSpan.FromMinutes(5));
        await store.TryClaimAsync("job", Due.AddHours(1), Due.AddHours(1), true, TimeSpan.FromMinutes(5));
        await store.TryClaimAsync("other", Due.AddHours(5), Due.AddHours(5), true, TimeSpan.FromMinutes(5));

        Assert.That(await store.GetLastDueTimeAsync("job"), Is.EqualTo(Due.AddHours(1)));
    }

    [Test]
    public async Task ClaimStore_ManyInstancesClaimingTheSameRun_OnlyOneWins()
    {
        var store = _provider.GetRequiredService<ICatJobClaimStore>();

        var results = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(_ => Task.Run(() => store.TryClaimAsync("job", Due, Due, true, TimeSpan.FromMinutes(5)))));

        Assert.That(results.Count(r => r.Status == CatJobClaimStatus.Claimed), Is.EqualTo(1));
        Assert.That(results.Count(r => r.Status == CatJobClaimStatus.TakenByOther), Is.EqualTo(7));
    }

    private async Task<CatJobRun> ReadJobRunAsync(string job, DateTimeOffset due)
    {
        using var scope = _provider.CreateScope();
        var utc = due.UtcDateTime;
        return await scope.ServiceProvider.GetRequiredService<StoreDbContext>().Set<CatJobRun>().AsNoTracking()
            .SingleAsync(row => row.JobName == job && row.DueTime == utc);
    }

    [Test]
    public async Task ClaimStore_ARenewedLease_KeepsALongRunBusy()
    {
        var store = _provider.GetRequiredService<ICatJobClaimStore>();
        var runStore = _provider.GetRequiredService<ICatJobRunStore>();
        var claim = (await store.TryClaimAsync("job", Due, Due, false, TimeSpan.FromMinutes(2))).Claim!;

        // The run works for ten minutes and renews its lease every minute.
        for (var minute = 1; minute <= 10; minute++)
        {
            Assert.That(await runStore.RenewLeaseAsync(claim, Due.AddMinutes(minute + 2)), Is.True);
        }

        var next = await store.TryClaimAsync("job", Due.AddMinutes(11), Due.AddMinutes(11), false, TimeSpan.FromMinutes(2));

        Assert.That(next.Status, Is.EqualTo(CatJobClaimStatus.Busy));
        var row = await ReadJobRunAsync("job", Due);
        Assert.That(row.Status, Is.EqualTo(CatJobRunStatus.Running));
        Assert.That(row.LeaseUntil, Is.EqualTo(Due.AddMinutes(12).UtcDateTime));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task ClaimStore_ADeadRun_IsMarkedAbandonedByTheNextClaim(bool allowOverlap)
    {
        var store = _provider.GetRequiredService<ICatJobClaimStore>();
        await store.TryClaimAsync("job", Due, Due, allowOverlap, TimeSpan.FromMinutes(2));
        await store.TryClaimAsync("other", Due, Due, allowOverlap, TimeSpan.FromMinutes(2));

        // The instance died, so the lease ran out without a renewal.
        var next = await store.TryClaimAsync("job", Due.AddMinutes(5), Due.AddMinutes(5), allowOverlap, TimeSpan.FromMinutes(2));

        Assert.That(next.Status, Is.EqualTo(CatJobClaimStatus.Claimed));
        var dead = await ReadJobRunAsync("job", Due);
        Assert.That(dead.Status, Is.EqualTo(CatJobRunStatus.Failed));
        Assert.That(dead.ErrorCode, Is.EqualTo(CatJobRunResult.AbandonedErrorCode));
        Assert.That(dead.FinishedAt, Is.Null);
        Assert.That((await ReadJobRunAsync("other", Due)).Status, Is.EqualTo(CatJobRunStatus.Running), "Only the runs of the claimed job are marked.");
        Assert.That((await ReadJobRunAsync("job", Due.AddMinutes(5))).Status, Is.EqualTo(CatJobRunStatus.Running));
    }

    [Test]
    public async Task ClaimStore_RenewalOfAnAbandonedRun_ReturnsFalse()
    {
        var store = _provider.GetRequiredService<ICatJobClaimStore>();
        var claim = (await store.TryClaimAsync("job", Due, Due, true, TimeSpan.FromMinutes(2))).Claim!;
        await store.TryClaimAsync("job", Due.AddMinutes(5), Due.AddMinutes(5), true, TimeSpan.FromMinutes(2));

        Assert.That(await _provider.GetRequiredService<ICatJobRunStore>().RenewLeaseAsync(claim, Due.AddMinutes(7)), Is.False);
    }

    [Test]
    public async Task ClaimStore_Complete_CutsALongErrorCode()
    {
        var store = _provider.GetRequiredService<ICatJobClaimStore>();
        var claim = (await store.TryClaimAsync("job", Due, Due, false, TimeSpan.FromMinutes(2))).Claim!;

        await store.CompleteAsync(claim, new CatJobRunResult(CatJobRunStatus.Failed, new string('E', 300), 1), Due.AddSeconds(5));

        Assert.That((await ReadJobRunAsync("job", Due)).ErrorCode, Has.Length.EqualTo(200));
    }

    [Test]
    public async Task ClaimStore_DeleteOlderThan_KeepsTheLastRunOfEveryJob()
    {
        var store = _provider.GetRequiredService<ICatJobClaimStore>();
        for (var hour = 0; hour < 3; hour++)
        {
            await store.TryClaimAsync("job", Due.AddHours(hour), Due, true, TimeSpan.FromMinutes(2));
        }

        await store.TryClaimAsync("other", Due, Due, true, TimeSpan.FromMinutes(2));
        await store.TryClaimAsync("new", Due.AddDays(30), Due, true, TimeSpan.FromMinutes(2));
        await store.TryClaimAsync("new", Due.AddDays(31), Due, true, TimeSpan.FromMinutes(2));

        // A time with an offset, because Npgsql only writes a time with offset 0.
        var deleted = await _provider.GetRequiredService<ICatJobRunStore>().DeleteOlderThanAsync(Due.AddDays(1).ToOffset(TimeSpan.FromHours(2)));

        Assert.That(deleted, Is.EqualTo(2));
        using var scope = _provider.CreateScope();
        var left = await scope.ServiceProvider.GetRequiredService<StoreDbContext>().Set<CatJobRun>().AsNoTracking()
            .Select(row => new { row.JobName, row.DueTime }).ToListAsync();
        Assert.That(left.Select(row => (row.JobName, row.DueTime)), Is.EquivalentTo(new[]
        {
            ("job", Due.AddHours(2).UtcDateTime),
            ("other", Due.UtcDateTime),
            ("new", Due.AddDays(30).UtcDateTime),
            ("new", Due.AddDays(31).UtcDateTime)
        }));
        Assert.That(await store.GetLastDueTimeAsync("job"), Is.EqualTo(Due.AddHours(2)));
    }

    [Test]
    public async Task ClaimStore_DeleteOlderThan_DeletesMoreRunsThanOneBatch()
    {
        await InScopeAsync(services =>
        {
            services.GetRequiredService<StoreDbContext>().Set<CatJobRun>().AddRange(Enumerable.Range(0, 2500).Select(minute => new CatJobRun
            {
                JobName = "job",
                DueTime = Due.AddMinutes(minute).UtcDateTime,
                Status = CatJobRunStatus.Succeeded,
                StartedAt = Due.AddMinutes(minute).UtcDateTime,
                FinishedAt = Due.AddMinutes(minute).UtcDateTime,
                Attempts = 1
            }));
            return Task.CompletedTask;
        }, save: true);

        var deleted = await _provider.GetRequiredService<ICatJobRunStore>().DeleteOlderThanAsync(Due.AddDays(10));

        Assert.That(deleted, Is.EqualTo(2499), "Every run but the last one of the job.");
    }

    private static CatSagaInstance NewSaga(Guid id) => new()
    {
        Id = id,
        WorkflowType = "Flow",
        State = "{}",
        Status = CatSagaStatus.Waiting,
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    [Test]
    public async Task SagaStore_AddThenFind_ReturnsTheInstanceWithVersionOne()
    {
        var id = Guid.NewGuid();
        await InScopeAsync(services => services.GetRequiredService<ICatSagaStore>().AddAsync(NewSaga(id)));

        await InScopeAsync(async services =>
        {
            var found = await services.GetRequiredService<ICatSagaStore>().FindAsync(id);

            Assert.That(found, Is.Not.Null);
            Assert.That(found!.Version, Is.EqualTo(1));
            Assert.That(found.Status, Is.EqualTo(CatSagaStatus.Waiting));
        });
    }

    [Test]
    public async Task SagaStore_AddOfAnExistingId_ThrowsAConcurrencyException()
    {
        var id = Guid.NewGuid();
        using var scope = _provider.CreateScope();
        var store = scope.ServiceProvider.GetRequiredService<ICatSagaStore>();
        await store.AddAsync(NewSaga(id));

        await Assert.ThrowsAsync<CatSagaConcurrencyException>(() => store.AddAsync(NewSaga(id)));
    }

    [Test]
    public async Task SagaStore_Update_RaisesTheVersionAndSavesTheChange()
    {
        var id = Guid.NewGuid();
        await InScopeAsync(services => services.GetRequiredService<ICatSagaStore>().AddAsync(NewSaga(id)));

        await InScopeAsync(async services =>
        {
            var store = services.GetRequiredService<ICatSagaStore>();
            var instance = (await store.FindAsync(id))!;
            instance.Status = CatSagaStatus.Completed;
            await store.UpdateAsync(instance);
            Assert.That(instance.Version, Is.EqualTo(2));
        });

        await InScopeAsync(async services =>
        {
            var saved = (await services.GetRequiredService<ICatSagaStore>().FindAsync(id))!;
            Assert.That(saved.Status, Is.EqualTo(CatSagaStatus.Completed));
            Assert.That(saved.Version, Is.EqualTo(2));
        });
    }

    [Test]
    public async Task SagaStore_UpdateOfAnInstanceThatChangedMeanwhile_ThrowsAndKeepsTheWinner()
    {
        var id = Guid.NewGuid();
        await InScopeAsync(services => services.GetRequiredService<ICatSagaStore>().AddAsync(NewSaga(id)));

        using var scopeA = _provider.CreateScope();
        using var scopeB = _provider.CreateScope();
        var storeA = scopeA.ServiceProvider.GetRequiredService<ICatSagaStore>();
        var storeB = scopeB.ServiceProvider.GetRequiredService<ICatSagaStore>();
        var a = (await storeA.FindAsync(id))!;
        var b = (await storeB.FindAsync(id))!;
        a.State = "winner";
        b.State = "loser";

        await storeA.UpdateAsync(a);
        await Assert.ThrowsAsync<CatSagaConcurrencyException>(() => storeB.UpdateAsync(b));

        Assert.That(b.Version, Is.EqualTo(1));
        await InScopeAsync(async services =>
        {
            var saved = (await services.GetRequiredService<ICatSagaStore>().FindAsync(id))!;
            Assert.That(saved.State, Is.EqualTo("winner"));
            Assert.That(saved.Version, Is.EqualTo(2));
        });
    }

    [Test]
    public async Task SagaStore_FindByWait_FindsTheInstanceAlsoAfterItsWaitClosed()
    {
        var id = Guid.NewGuid();
        Guid first = Guid.NewGuid(), second = Guid.NewGuid();
        var saga = NewSaga(id);
        saga.NewWaitIds = [first];
        await InScopeAsync(services => services.GetRequiredService<ICatSagaStore>().AddAsync(saga));

        await InScopeAsync(async services =>
        {
            var store = services.GetRequiredService<ICatSagaStore>();
            var instance = (await store.FindByWaitAsync(first))!;
            Assert.That(instance.Id, Is.EqualTo(id));
            instance.NewWaitIds = [second];
            await store.UpdateAsync(instance);
        });

        await InScopeAsync(async services =>
        {
            var store = services.GetRequiredService<ICatSagaStore>();
            Assert.That((await store.FindByWaitAsync(first))!.Id, Is.EqualTo(id), "A closed wait keeps its row until the instance goes.");
            Assert.That((await store.FindByWaitAsync(second))!.Version, Is.EqualTo(2));
            Assert.That(await store.FindByWaitAsync(Guid.NewGuid()), Is.Null);
        });
    }

    [Test]
    public async Task SagaStore_AFailedUpdate_SavesNoWaitRow()
    {
        var id = Guid.NewGuid();
        await InScopeAsync(services => services.GetRequiredService<ICatSagaStore>().AddAsync(NewSaga(id)));
        var stale = NewSaga(id);
        stale.Version = 7;
        var waitId = Guid.NewGuid();
        stale.NewWaitIds = [waitId];

        await InScopeAsync(async services =>
            await Assert.ThrowsAsync<CatSagaConcurrencyException>(() => services.GetRequiredService<ICatSagaStore>().UpdateAsync(stale)));

        await InScopeAsync(async services => Assert.That(await services.GetRequiredService<ICatSagaStore>().FindByWaitAsync(waitId), Is.Null));
    }

    [Test]
    public async Task SagaStore_KeepsTheErrorsOfAFailedSaga()
    {
        var id = Guid.NewGuid();
        var saga = NewSaga(id);
        saga.Status = CatSagaStatus.Failed;
        saga.Errors = "[{\"code\":\"ORD-1\",\"message\":\"The stock is gone.\"}]";
        await InScopeAsync(services => services.GetRequiredService<ICatSagaStore>().AddAsync(saga));

        await InScopeAsync(async services =>
            Assert.That((await services.GetRequiredService<ICatSagaStore>().FindAsync(id))!.Errors, Is.EqualTo(saga.Errors)));
    }

    private async Task AddSagasAsync(params CatSagaInstance[] sagas) =>
        await InScopeAsync(services =>
        {
            var context = services.GetRequiredService<StoreDbContext>();
            context.Set<CatSagaInstance>().AddRange(sagas);
            context.Set<CatSagaWaitRow>().AddRange(sagas.Select(saga => new CatSagaWaitRow { WaitId = Guid.NewGuid(), InstanceId = saga.Id }));
            return Task.CompletedTask;
        }, save: true);

    private static CatSagaInstance Saga(CatSagaStatus status, DateTimeOffset updatedAt)
    {
        var saga = NewSaga(Guid.NewGuid());
        saga.Status = status;
        saga.UpdatedAt = updatedAt;
        saga.Version = 1;
        return saga;
    }

    [Test]
    public async Task SagaStore_DeleteFinishedOlderThan_DeletesOnlyFinishedOldInstancesAndTheirWaits()
    {
        var now = DateTimeOffset.UtcNow;
        var oldCompleted = Saga(CatSagaStatus.Completed, now.AddDays(-40));
        var oldFailed = Saga(CatSagaStatus.Failed, now.AddDays(-40));
        var oldWaiting = Saga(CatSagaStatus.Waiting, now.AddDays(-40));
        var newCompleted = Saga(CatSagaStatus.Completed, now.AddDays(-1));
        await AddSagasAsync(oldCompleted, oldFailed, oldWaiting, newCompleted);

        // A time with an offset, because Npgsql only writes a time with offset 0.
        int deleted = 0;
        await InScopeAsync(async services => deleted = await services.GetRequiredService<ICatSagaMaintenanceStore>()
            .DeleteFinishedOlderThanAsync(now.AddDays(-30).ToOffset(TimeSpan.FromHours(2))));

        Assert.That(deleted, Is.EqualTo(2));
        await InScopeAsync(async services =>
        {
            var context = services.GetRequiredService<StoreDbContext>();
            var left = await context.Set<CatSagaInstance>().Select(row => row.Id).ToListAsync();
            Assert.That(left, Is.EquivalentTo(new[] { oldWaiting.Id, newCompleted.Id }));
            var waitOwners = await context.Set<CatSagaWaitRow>().Select(row => row.InstanceId).ToListAsync();
            Assert.That(waitOwners, Is.EquivalentTo(new[] { oldWaiting.Id, newCompleted.Id }), "The foreign key deletes the wait rows with their instance.");
        });
    }

    [Test]
    public async Task SagaStore_DeleteFinishedOlderThan_DeletesMoreInstancesThanOneBatch()
    {
        var old = DateTimeOffset.UtcNow.AddDays(-40);
        await AddSagasAsync(Enumerable.Range(0, 2500).Select(i => Saga(CatSagaStatus.Completed, old.AddSeconds(i))).ToArray());

        int deleted = 0;
        await InScopeAsync(async services => deleted = await services.GetRequiredService<ICatSagaMaintenanceStore>()
            .DeleteFinishedOlderThanAsync(DateTimeOffset.UtcNow.AddDays(-30)));

        Assert.That(deleted, Is.EqualTo(2500));
    }

    [Test]
    public async Task SagaStore_GetWaiting_PagesTheOldWaitingInstances_OldestFirst()
    {
        var now = DateTimeOffset.UtcNow;
        var oldest = Saga(CatSagaStatus.Waiting, now.AddHours(-30));
        var older = Saga(CatSagaStatus.Waiting, now.AddHours(-20));
        var old = Saga(CatSagaStatus.Waiting, now.AddHours(-10));
        old.Waits = "[{\"stepName\":\"payment\"}]";
        await AddSagasAsync(old, oldest, older,
            Saga(CatSagaStatus.Waiting, now.AddMinutes(-5)),
            Saga(CatSagaStatus.Failed, now.AddHours(-40)));

        await InScopeAsync(async services =>
        {
            var store = services.GetRequiredService<ICatSagaMaintenanceStore>();
            var page1 = await store.GetWaitingAsync(now.AddHours(-1), 2);
            var page2 = await store.GetWaitingAsync(now.AddHours(-1), 2, skip: 2);

            Assert.That(page1.Select(item => item.Id), Is.EqualTo(new[] { oldest.Id, older.Id }));
            Assert.That(page2.Select(item => item.Id), Is.EqualTo(new[] { old.Id }));
            Assert.That(page2[0].Waits, Is.EqualTo(old.Waits));
            Assert.That(page2[0].WorkflowType, Is.EqualTo("Flow"));
        });
    }
}
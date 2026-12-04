using System.Collections.Concurrent;
using Cat.Inbox.Abstractions;
using Cat.Inbox.EFCore;
using Cat.Inbox.EFCore.Extensions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Cat.Inbox.Tests;

/// <summary>
/// The interceptor that puts the mark of the inbox in the first save of the work, on the real store and SQLite.
/// Every test runs the steps of the receiver: open the handling, claim, mark, then save work in a scope of its own.
/// </summary>
[TestFixture]
public class InboxInterceptorTests
{
    private const string MessageId = "message-1";

    private SqliteConnection _connection = null!;
    private ServiceProvider _provider = null!;
    private CollectingLoggerProvider _logs = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _logs = new CollectingLoggerProvider();
        _provider = Build(services => services.AddDbContext<InboxTestContext>(options => options.UseSqlite(_connection)));
    }

    [TearDown]
    public void TearDown()
    {
        _provider.Dispose();
        _connection.Dispose();
        _logs.Dispose();
    }

    private ServiceProvider Build(Action<IServiceCollection> addContext)
    {
        var services = new ServiceCollection();
        services.AddLogging(logging => logging.AddProvider(_logs));
        addContext(services);
        services.AddCatInboxEfCore<InboxTestContext>();
        services.AddDbContext<OtherContext>(options => options.UseSqlite(_connection));
        var provider = services.BuildServiceProvider();

        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<InboxTestContext>();
        context.Database.EnsureCreated();
        return provider;
    }

    /// <summary>
    /// Claims and marks the message in a scope of its own, the way the receiver does. The scope stays open, as the one of the receiver does.
    /// </summary>
    private async Task<(IServiceScope Scope, ICatInboxStore Store)> ClaimAndMarkAsync(ServiceProvider? provider = null)
    {
        var scope = (provider ?? _provider).CreateScope();
        var store = scope.ServiceProvider.GetRequiredService<ICatInboxStore>();
        var claim = await store.ClaimAsync(MessageId, "Test", "holder-1", null);
        Assert.That(claim, Is.EqualTo(CatInboxClaimResult.Claimed));
        store.MarkHandled(MessageId);
        return (scope, store);
    }

    /// <summary>
    /// Saves a payment in a scope and a context of its own, such as a command does.
    /// </summary>
    private async Task SavePaymentAsync(ServiceProvider? provider = null, Guid? id = null)
    {
        using var scope = (provider ?? _provider).CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<InboxTestContext>();
        context.Set<Payment>().Add(new Payment { Id = id ?? Guid.NewGuid(), Note = "work" });
        await context.SaveChangesAsync();
    }

    private async Task<bool> IsHandledAsync(ServiceProvider? provider = null)
    {
        using var scope = (provider ?? _provider).CreateScope();
        return await scope.ServiceProvider.GetRequiredService<InboxTestContext>().Set<CatInboxMessage>()
            .AnyAsync(row => row.MessageId == MessageId && row.ClaimExpiresAt == null);
    }

    [Test]
    public async Task Save_InAScopeOfItsOwn_CarriesTheMark()
    {
        using var handling = CatInboxHandling.Begin();
        var (scope, store) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        var beforeTheWork = await IsHandledAsync();
        await SavePaymentAsync();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(beforeTheWork, Is.False, "The save of the claim doesn't carry the mark.");
            Assert.That(await IsHandledAsync(), Is.True);
            Assert.That(await store.SavePendingAsync(), Is.False, "The mark went out with the work, so nothing is left to save.");
        }
    }

    [Test]
    public async Task Save_TheSecondOne_DoesNotCarryTheMarkAgainAndLogsAWarning()
    {
        using var handling = CatInboxHandling.Begin();
        var (scope, _) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        await SavePaymentAsync();
        await SavePaymentAsync();

        Assert.That(_logs.Warnings, Has.Count.EqualTo(1));
        Assert.That(_logs.Warnings[0], Does.Contain("saves again"));
    }

    [Test]
    public async Task Save_OfTheContextThatTracksTheRow_CarriesTheMarkWithoutAStub()
    {
        using var handling = CatInboxHandling.Begin();
        var (scope, store) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        // The handler runs in the scope of the receiver and saves its context.
        var context = scope.ServiceProvider.GetRequiredService<InboxTestContext>();
        context.Set<Payment>().Add(new Payment { Id = Guid.NewGuid(), Note = "work" });
        await context.SaveChangesAsync();
        await SavePaymentAsync();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await IsHandledAsync(), Is.True);
            Assert.That(await store.SavePendingAsync(), Is.False);
            Assert.That(_logs.Warnings, Has.Count.EqualTo(1), "The command after the save of the receiver is a second save.");
        }
    }

    [Test]
    public async Task Save_OfAnotherContextType_DoesNotCarryTheMark()
    {
        using var handling = CatInboxHandling.Begin();
        var (scope, store) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        using (var other = _provider.CreateScope())
        {
            var context = other.ServiceProvider.GetRequiredService<OtherContext>();
            context.Set<Payment>().Add(new Payment { Id = Guid.NewGuid(), Note = "other" });
            await context.SaveChangesAsync();
        }

        var afterTheOtherSave = await IsHandledAsync();
        var saved = await store.SavePendingAsync();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(afterTheOtherSave, Is.False);
            Assert.That(saved, Is.True, "The receiver saves the mark itself.");
            Assert.That(await IsHandledAsync(), Is.True);
        }
    }

    [Test]
    public async Task Save_ThatFails_KeepsTheMarkForTheNextSave()
    {
        // Saved before the handling, so the save below fails on the key.
        var taken = Guid.NewGuid();
        await SavePaymentAsync(id: taken);

        using var handling = CatInboxHandling.Begin();
        var (scope, _) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        await Assert.ThatAsync(() => SavePaymentAsync(id: taken), Throws.InstanceOf<DbUpdateException>());
        var afterTheFailure = await IsHandledAsync();
        await SavePaymentAsync();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(afterTheFailure, Is.False, "The failed save rolled the mark back.");
            Assert.That(await IsHandledAsync(), Is.True);
            Assert.That(_logs.Warnings, Is.Empty);
        }
    }

    [Test]
    public async Task Save_InsideAHold_DoesNotCarryTheMark()
    {
        using var handling = CatInboxHandling.Begin();
        var (scope, store) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        using (CatInboxHold.Open())
        {
            await SavePaymentAsync();
            await SavePaymentAsync();
        }

        var afterTheHold = await IsHandledAsync();
        await SavePaymentAsync();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(afterTheHold, Is.False);
            Assert.That(await IsHandledAsync(), Is.True, "The first save after the hold carries the mark.");
            Assert.That(await store.SavePendingAsync(), Is.False);
            Assert.That(_logs.Warnings, Is.Empty);
        }
    }

    [Test]
    public async Task Save_InsideAHold_KeepsTheRowOfTheReceiverBack()
    {
        using var handling = CatInboxHandling.Begin();
        var (scope, store) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        var context = scope.ServiceProvider.GetRequiredService<InboxTestContext>();
        using (CatInboxHold.Open())
        {
            // A step of a workflow that saves the context of the receiver.
            context.Set<Payment>().Add(new Payment { Id = Guid.NewGuid(), Note = "step" });
            await context.SaveChangesAsync();
        }

        var afterTheHold = await IsHandledAsync();
        var saved = await store.SavePendingAsync();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(afterTheHold, Is.False);
            Assert.That(saved, Is.True, "The row is pending again after the hold, so the receiver saves it.");
            Assert.That(await IsHandledAsync(), Is.True);
        }
    }

    [Test]
    public async Task Save_AfterTheHandlingEnded_DoesNotCarryTheMark()
    {
        IServiceScope scope;
        using (CatInboxHandling.Begin())
        {
            (scope, _) = await ClaimAndMarkAsync();
        }

        using var receiverScope = scope;
        await SavePaymentAsync();

        Assert.That(await IsHandledAsync(), Is.False);
    }

    [Test]
    public async Task Save_AfterARelease_DoesNotCarryTheMark()
    {
        using var handling = CatInboxHandling.Begin();
        var (scope, store) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        await store.ReleaseAsync(MessageId, "holder-1");
        await SavePaymentAsync();

        Assert.That(await IsHandledAsync(), Is.False);
    }

    [Test]
    public async Task MarkHandled_WithoutAHandling_LeavesTheMarkToTheReceiver()
    {
        var (scope, store) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        await SavePaymentAsync();
        var afterTheWork = await IsHandledAsync();
        var saved = await store.SavePendingAsync();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(afterTheWork, Is.False);
            Assert.That(saved, Is.True);
            Assert.That(await IsHandledAsync(), Is.True);
        }
    }

    [Test]
    public async Task Save_InATransactionThatCommits_CarriesTheMark()
    {
        using var handling = CatInboxHandling.Begin();
        var (scope, store) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        using (var command = _provider.CreateScope())
        {
            var context = command.ServiceProvider.GetRequiredService<InboxTestContext>();
            await using var transaction = await context.Database.BeginTransactionAsync();
            context.Set<Payment>().Add(new Payment { Id = Guid.NewGuid(), Note = "first" });
            await context.SaveChangesAsync();
            context.Set<Payment>().Add(new Payment { Id = Guid.NewGuid(), Note = "second" });
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await IsHandledAsync(), Is.True);
            Assert.That(await store.SavePendingAsync(), Is.False);
            Assert.That(_logs.Warnings, Is.Empty, "A second save in the transaction that holds the mark commits with it.");
        }
    }

    [Test]
    public async Task Save_InATransactionThatRollsBack_LeavesTheMarkPending()
    {
        using var handling = CatInboxHandling.Begin();
        var (scope, store) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        using (var command = _provider.CreateScope())
        {
            var context = command.ServiceProvider.GetRequiredService<InboxTestContext>();
            await using var transaction = await context.Database.BeginTransactionAsync();
            context.Set<Payment>().Add(new Payment { Id = Guid.NewGuid(), Note = "rolled back" });
            await context.SaveChangesAsync();
            await transaction.RollbackAsync();
        }

        var afterTheRollback = await IsHandledAsync();
        await SavePaymentAsync();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(afterTheRollback, Is.False);
            Assert.That(await IsHandledAsync(), Is.True, "The next save carries the mark.");
            Assert.That(await store.SavePendingAsync(), Is.False);
        }
    }

    [Test]
    public async Task Save_InATransactionThatIsDisposedWithoutACommit_LeavesTheMarkPending()
    {
        using var handling = CatInboxHandling.Begin();
        var (scope, store) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        using (var command = _provider.CreateScope())
        {
            var context = command.ServiceProvider.GetRequiredService<InboxTestContext>();
            await using var transaction = await context.Database.BeginTransactionAsync();
            context.Set<Payment>().Add(new Payment { Id = Guid.NewGuid(), Note = "disposed" });
            await context.SaveChangesAsync();
        }

        var saved = await store.SavePendingAsync();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(saved, Is.True, "No save carried the mark, so the receiver saves it.");
            Assert.That(await IsHandledAsync(), Is.True);
        }
    }

    [Test]
    public async Task Save_InATransactionOfTheReceiverThatRollsBack_LeavesTheMarkToTheReceiver()
    {
        using var handling = CatInboxHandling.Begin();
        var (scope, store) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        // The handler runs in the scope of the receiver, saves in a transaction, rolls back and still returns a success.
        var context = scope.ServiceProvider.GetRequiredService<InboxTestContext>();
        await using (var transaction = await context.Database.BeginTransactionAsync())
        {
            context.Set<Payment>().Add(new Payment { Id = Guid.NewGuid(), Note = "rolled back" });
            await context.SaveChangesAsync();
            await transaction.RollbackAsync();
        }

        var saved = await store.SavePendingAsync();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(saved, Is.True, "The rollback took the mark back, so the receiver saves it.");
            Assert.That(await IsHandledAsync(), Is.True);
        }
    }

    [Test]
    public async Task Save_InATransactionThatRollsBack_AfterTheReceiverRowWasDetached_LeavesTheMarkToTheReceiver()
    {
        using var handling = CatInboxHandling.Begin();
        var (scope, store) = await ClaimAndMarkAsync();
        using var receiverScope = scope;

        using (var command = _provider.CreateScope())
        {
            var commandContext = command.ServiceProvider.GetRequiredService<InboxTestContext>();
            await using var transaction = await commandContext.Database.BeginTransactionAsync();
            commandContext.Set<Payment>().Add(new Payment { Id = Guid.NewGuid(), Note = "first" });
            await commandContext.SaveChangesAsync();

            // A save of the receiver while the mark waits for the commit. It detaches the row of the receiver.
            var receiverContext = scope.ServiceProvider.GetRequiredService<InboxTestContext>();
            receiverContext.Set<Payment>().Add(new Payment { Id = Guid.NewGuid(), Note = "receiver" });
            await receiverContext.SaveChangesAsync();

            await transaction.RollbackAsync();
        }

        var saved = await store.SavePendingAsync();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(saved, Is.True);
            Assert.That(await IsHandledAsync(), Is.True);
        }
    }

    [Test]
    public async Task Save_WithAPooledContext_CarriesTheMark()
    {
        using var provider = Build(services => services.AddDbContextPool<InboxTestContext>(options => options.UseSqlite(_connection)));
        using var handling = CatInboxHandling.Begin();
        var (scope, _) = await ClaimAndMarkAsync(provider);
        using var receiverScope = scope;

        await SavePaymentAsync(provider);

        Assert.That(await IsHandledAsync(provider), Is.True);
    }

    [Test]
    public async Task Save_WithAContextOfAPooledFactory_CarriesTheMark()
    {
        using var provider = Build(services =>
        {
            services.AddPooledDbContextFactory<InboxTestContext>(options => options.UseSqlite(_connection));
            services.AddScoped(sp => sp.GetRequiredService<IDbContextFactory<InboxTestContext>>().CreateDbContext());
        });
        using var handling = CatInboxHandling.Begin();
        var (scope, _) = await ClaimAndMarkAsync(provider);
        using var receiverScope = scope;

        await SavePaymentAsync(provider);

        Assert.That(await IsHandledAsync(provider), Is.True);
    }

    [Test]
    public async Task Save_OfAContextThatOnlyUsesOnConfiguring_CarriesTheMarkWithTheLineOfTheReadme()
    {
        var services = new ServiceCollection();
        services.AddSingleton(_connection);
        services.AddDbContext<OnConfiguringContext>();
        services.AddCatInboxEfCore<OnConfiguringContext>();
        using var provider = services.BuildServiceProvider();
        using (var setup = provider.CreateScope())
        {
            await setup.ServiceProvider.GetRequiredService<OnConfiguringContext>().Database.EnsureCreatedAsync();
        }

        using var handling = CatInboxHandling.Begin();
        using var receiverScope = provider.CreateScope();
        var store = receiverScope.ServiceProvider.GetRequiredService<ICatInboxStore>();
        await store.ClaimAsync(MessageId, "Test", "holder-1", null);
        store.MarkHandled(MessageId);

        using (var command = provider.CreateScope())
        {
            var context = command.ServiceProvider.GetRequiredService<OnConfiguringContext>();
            context.Set<Payment>().Add(new Payment { Id = Guid.NewGuid(), Note = "work" });
            await context.SaveChangesAsync();
        }

        Assert.That(await store.SavePendingAsync(), Is.False, "The interceptor of OnConfiguring carried the mark.");
    }

    /// <summary>
    /// A second context type on the same database, with only the work table.
    /// </summary>
    private sealed class OtherContext(DbContextOptions<OtherContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(payment => payment.Id);
                entity.Property(payment => payment.Id).ValueGeneratedNever();
            });
        }
    }

    /// <summary>
    /// A context that configures itself, so <c>ConfigureDbContext</c> of <c>AddCatInboxEfCore</c> doesn't reach it.
    /// </summary>
    private sealed class OnConfiguringContext(SqliteConnection connection) : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(connection).AddCatInboxInterceptor<OnConfiguringContext>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.AddCatInbox();
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(payment => payment.Id);
                entity.Property(payment => payment.Id).ValueGeneratedNever();
            });
        }
    }

    private sealed class CollectingLoggerProvider : ILoggerProvider
    {
        private readonly ConcurrentQueue<string> _warnings = new();

        public List<string> Warnings => _warnings.ToList();

        public ILogger CreateLogger(string categoryName) => new Logger(this);

        public void Dispose()
        {
        }

        private sealed class Logger(CollectingLoggerProvider owner) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Warning;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                // EF Core logs its own warnings, such as about SQLite. Only the warnings of the inbox count.
                if (logLevel == LogLevel.Warning && formatter(state, exception).Contains("mark of the inbox"))
                {
                    owner._warnings.Enqueue(formatter(state, exception));
                }
            }
        }
    }
}

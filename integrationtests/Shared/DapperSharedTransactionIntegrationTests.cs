using System.Data;
using System.Data.Common;
using System.Text.Json;
using Cat.Dapper;
using Cat.Dapper.Abstractions;
using Cat.Dapper.EFCore;
using Cat.EventProcessor.Abstractions;
using Cat.EventProcessor.Extensions;
using Cat.Inbox.EFCore;
using Cat.Inbox.EFCore.Extensions;
using Cat.Messaging.Abstractions;
using Cat.Messaging.Extensions;
using Cat.Outbox.EFCore;
using Cat.Outbox.EFCore.Extensions;
using Cat.Outbox.Extensions;
using Cat.Responses;
using Cat.Responses.Abstractions;
using Cat.ServiceRequests.Abstractions;
using Cat.ServiceRequests.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.EFCore.IntegrationTests;

/// <summary>
/// The error that the retries of these tests run again.
/// </summary>
public class PassingError : Exception
{
}

/// <summary>
/// Retries on <see cref="PassingError"/> only, because a test cannot make a transient error of a database.
/// </summary>
public class PassingErrorStrategy : ExecutionStrategy
{
    public PassingErrorStrategy(ExecutionStrategyDependencies dependencies) : base(dependencies, 3, TimeSpan.FromMilliseconds(10))
    {
    }

    protected override bool ShouldRetryOn(Exception exception) => exception is PassingError;
}

/// <summary>
/// Throws once just before a commit, when all the work is written but not committed.
/// </summary>
public class FailingCommit : DbTransactionInterceptor
{
    public bool Armed { get; set; }

    public override ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction transaction, TransactionEventData eventData,
        InterceptionResult result, CancellationToken cancellationToken = default)
    {
        if (Armed)
        {
            Armed = false;
            throw new PassingError();
        }

        return new ValueTask<InterceptionResult>(result);
    }
}

/// <summary>
/// The message of a handler that writes with Dapper inside the transaction of the context.
/// </summary>
public class RecordVisitWithDapper : CatEventMessage, ICatServiceRequest
{
    public string Note { get; set; } = "";

    public bool Publish { get; set; }

    public bool Fail { get; set; }
}

public class RecordVisitWithDapperHandler : ICatServiceRequestHandler<RecordVisitWithDapper>
{
    // Both databases take quoted names, and Entity Framework Core creates the table with them.
    internal const string InsertSql = "INSERT INTO \"Visits\" (\"Id\", \"Note\") VALUES (@Id, @Note)";

    private readonly ReceiverDbContext _dbContext;
    private readonly ICatDbSession _session;
    private readonly ICatMessageSender _sender;

    public RecordVisitWithDapperHandler(ReceiverDbContext dbContext, ICatDbSession session, ICatMessageSender sender)
    {
        _dbContext = dbContext;
        _session = session;
        _sender = sender;
    }

    public Task<ICatResponse> HandleAsync(RecordVisitWithDapper serviceRequest, CancellationToken cancellationToken = default) =>
        _dbContext.ExecuteWithSessionAsync(_session, async token =>
        {
            await _session.ExecuteAsync(InsertSql, new { Id = Guid.NewGuid(), serviceRequest.Note }, token);
            if (serviceRequest.Publish)
            {
                await _sender.PublishAsync(new VisitRecorded { Note = serviceRequest.Note }, cancellationToken: token);
            }

            return serviceRequest.Fail ? CatResponse.NotFound() : CatResponse.Ok();
        }, cancellationToken);
}

/// <summary>
/// The work of a Dapper session, the outbox and the inbox in one transaction of the context, on a real database.
/// Both database projects compile this file. A project adds the other part of this class: the base class with its database,
/// the provider and the session.
/// </summary>
[TestFixture]
public partial class DapperSharedTransactionIntegrationTests
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly List<ServiceProvider> _providers = [];
    private FailingCommit _commit = null!;

    [OneTimeSetUp]
    public async Task CreateSchema()
    {
        _commit = new FailingCommit();
        await using var provider = BuildProvider(retries: false);
        using var scope = provider.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ReceiverDbContext>().Database.EnsureCreatedAsync();
    }

    [SetUp]
    public async Task SetUp()
    {
        _commit = new FailingCommit();
        using var scope = Provider().CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ReceiverDbContext>();
        await context.Set<CatInboxMessage>().ExecuteDeleteAsync();
        await context.Set<Visit>().ExecuteDeleteAsync();
        await context.Set<CatOutboxMessage>().ExecuteDeleteAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        foreach (var provider in _providers)
        {
            await provider.DisposeAsync();
        }

        _providers.Clear();
    }

    private ServiceProvider Provider(bool retries = false)
    {
        var provider = BuildProvider(retries);
        _providers.Add(provider);
        return provider;
    }

    private ServiceProvider BuildProvider(bool retries)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(new HandlerGate());
        services.AddDbContext<ReceiverDbContext>(options => UseDatabase(options.AddInterceptors(_commit), ConnectionString, retries));
        AddDapper(services, ConnectionString);
        services.AddCatInboxEfCore<ReceiverDbContext>();
        services.AddCatMessagingModule();
        services.AddCatOutboxEfCore<ReceiverDbContext>();
        services.AddCatOutbox();
        services.AddCatServiceRequestsModule(typeof(RecordVisitWithDapperHandler));
        services.AddCatEventProcessor(new ConfigurationBuilder().Build(), processor => processor
            .Receive<RecordVisitWithDapper>(options => options.UseInbox = true));
        return services.BuildServiceProvider();
    }

    private static Task<CatSettlementResult> ReceiveAsync(ServiceProvider provider, string messageId, RecordVisitWithDapper request,
        int deliveryCount = 1)
    {
        var message = new CatIncomingMessage
        {
            Body = JsonSerializer.SerializeToUtf8Bytes(request, Json),
            ContentType = "application/json",
            MessageId = messageId,
            DeliveryCount = deliveryCount
        };

        return provider.GetRequiredService<ICatMessageReceiver>().ReceiveAsync(typeof(RecordVisitWithDapper), message);
    }

    private async Task<(int Visits, int Messages, int Handled)> CountAsync()
    {
        using var scope = Provider().CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ReceiverDbContext>();
        return (await context.Set<Visit>().CountAsync(),
            await context.Set<CatOutboxMessage>().CountAsync(),
            await context.Set<CatInboxMessage>().CountAsync(row => row.ClaimExpiresAt == null));
    }

    private static async Task<ICatResponse> InsertAndPublishAsync(IServiceProvider services, CancellationToken cancellationToken,
        bool fail = false)
    {
        var session = services.GetRequiredService<ICatDbSession>();
        await session.ExecuteAsync(RecordVisitWithDapperHandler.InsertSql, new { Id = Guid.NewGuid(), Note = "direct" }, cancellationToken);
        await services.GetRequiredService<ICatMessageSender>().PublishAsync(new VisitRecorded { Note = "direct" }, cancellationToken: cancellationToken);
        return fail ? CatResponse.NotFound() : CatResponse.Ok();
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task Execute_ThatSucceeds_CommitsTheDapperRowAndTheOutboxRowTogether(bool retries)
    {
        using (var scope = Provider(retries).CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ReceiverDbContext>();
            var session = scope.ServiceProvider.GetRequiredService<ICatDbSession>();

            var response = await context.ExecuteWithSessionAsync(session, token => InsertAndPublishAsync(scope.ServiceProvider, token));

            Assert.That(response.IsSucceeded, Is.True);
            Assert.That(session.Transaction, Is.Null);
        }

        Assert.That(await CountAsync(), Is.EqualTo((1, 1, 0)));
    }

    [Test]
    public async Task Execute_WithAFailedResponse_SavesNothing_AlsoNotWithALaterSave()
    {
        using (var scope = Provider().CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ReceiverDbContext>();
            var session = scope.ServiceProvider.GetRequiredService<ICatDbSession>();

            var response = await context.ExecuteWithSessionAsync(session, token => InsertAndPublishAsync(scope.ServiceProvider, token, fail: true));
            await context.SaveChangesAsync();

            Assert.That(response.IsSucceeded, Is.False);
        }

        Assert.That(await CountAsync(), Is.EqualTo((0, 0, 0)));
    }

    [Test]
    public async Task Execute_ThatThrows_SavesNothingAndReleasesTheSession()
    {
        using (var scope = Provider().CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ReceiverDbContext>();
            var session = scope.ServiceProvider.GetRequiredService<ICatDbSession>();

            await Assert.ThatAsync(
                () => context.ExecuteWithSessionAsync<ICatResponse>(session, async token =>
                {
                    await InsertAndPublishAsync(scope.ServiceProvider, token);
                    throw new InvalidOperationException("broken");
                }),
                Throws.InvalidOperationException.With.Message.EqualTo("broken"));

            await context.SaveChangesAsync();
            Assert.That(session.Transaction, Is.Null);
            Assert.That(await session.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM \"Visits\""), Is.Zero);
        }

        Assert.That(await CountAsync(), Is.EqualTo((0, 0, 0)));
    }

    [Test]
    public async Task Execute_RetriedAtTheCommit_LeavesOneRowAndOneMessage()
    {
        var tries = 0;
        using (var scope = Provider(retries: true).CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ReceiverDbContext>();
            var session = scope.ServiceProvider.GetRequiredService<ICatDbSession>();
            _commit.Armed = true;

            var response = await context.ExecuteWithSessionAsync(session, token =>
            {
                tries++;
                return InsertAndPublishAsync(scope.ServiceProvider, token);
            });

            Assert.That(response.IsSucceeded, Is.True);
        }

        Assert.That(tries, Is.EqualTo(2));
        Assert.That(await CountAsync(), Is.EqualTo((1, 1, 0)));
    }

    [Test]
    public async Task Execute_AfterAQueryOnTheSession_WithAnIsolationLevel_UsesBoth()
    {
        using var scope = Provider().CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ReceiverDbContext>();
        var session = scope.ServiceProvider.GetRequiredService<ICatDbSession>();
        await session.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM \"Visits\"");

        IsolationLevel? level = null;
        await context.ExecuteWithSessionAsync(session, token =>
        {
            level = session.Transaction!.IsolationLevel;
            return InsertAndPublishAsync(scope.ServiceProvider, token);
        }, isolationLevel: IsolationLevel.Serializable);

        Assert.That(level, Is.EqualTo(IsolationLevel.Serializable));
        // The session is back on a connection of its own.
        Assert.That(await session.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM \"Visits\""), Is.EqualTo(1));
    }

    [Test]
    public async Task Execute_WithATrackedEntity_Throws()
    {
        using var scope = Provider().CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ReceiverDbContext>();
        var session = scope.ServiceProvider.GetRequiredService<ICatDbSession>();
        context.Set<Visit>().Add(new Visit { Id = Guid.NewGuid(), Note = "tracked" });

        await Assert.ThatAsync(
            () => context.ExecuteWithSessionAsync(session, token => InsertAndPublishAsync(scope.ServiceProvider, token)),
            Throws.InvalidOperationException.With.Message.Contains("already tracks"));
    }

    [Test]
    public async Task Receive_OfADapperHandler_SavesTheMarkWithTheWork_AlsoWithNothingElseToSave()
    {
        var provider = Provider();

        var first = await ReceiveAsync(provider, "dapper-1", new RecordVisitWithDapper { Note = "first" });
        var second = await ReceiveAsync(provider, "dapper-1", new RecordVisitWithDapper { Note = "again" });

        Assert.That(first.Settlement, Is.EqualTo(CatSettlement.Complete));
        Assert.That(second.Settlement, Is.EqualTo(CatSettlement.Complete));
        Assert.That(await CountAsync(), Is.EqualTo((1, 0, 1)));
    }

    [Test]
    public async Task Receive_OfADapperHandlerThatFails_RollsTheWorkTheMessageAndTheMarkBack()
    {
        var result = await ReceiveAsync(Provider(), "dapper-2", new RecordVisitWithDapper { Note = "no", Publish = true, Fail = true });

        Assert.That(result.Settlement, Is.EqualTo(CatSettlement.DeadLetter));
        Assert.That(await CountAsync(), Is.EqualTo((0, 0, 0)));
    }

    [Test]
    public async Task Receive_OfADapperHandlerRetriedAtTheCommit_SavesEverythingOnce()
    {
        var provider = Provider(retries: true);
        _commit.Armed = true;

        var result = await ReceiveAsync(provider, "dapper-3", new RecordVisitWithDapper { Note = "retried", Publish = true });

        Assert.That(result.Settlement, Is.EqualTo(CatSettlement.Complete));
        Assert.That(_commit.Armed, Is.False, "The commit failed once.");
        Assert.That(await CountAsync(), Is.EqualTo((1, 1, 1)));
    }
}

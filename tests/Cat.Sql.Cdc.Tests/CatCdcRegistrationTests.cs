using Cat.Messaging.Abstractions;
using Cat.Messaging.Extensions;
using Cat.Sql.Cdc.Abstractions;
using Cat.Sql.Cdc.Extensions;
using Cat.Sql.Cdc.Messaging;
using Cat.Sql.Cdc.Messaging.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace Cat.Sql.Cdc.Tests;

[TestFixture]
public class CatCdcRegistrationTests
{
    private class BookPriceChanged : CatEventMessage
    {
        public string Isbn { get; init; } = "";
    }

    private class ForeignMessage : ICatEventMessage
    {
        public Guid MessageId { get; } = Guid.NewGuid();
        public Guid CorrelationId { get; } = Guid.NewGuid();
        public DateTimeOffset OccurredAt { get; } = DateTimeOffset.UtcNow;
    }

    // Stands in for the outbox: it only stores the message.
    private sealed class StoringSink : ICatOutgoingMessageSink
    {
        public List<CatOutgoingMessage> Stored { get; } = [];

        public Task AcceptAsync(CatOutgoingMessage message, CancellationToken cancellationToken = default)
        {
            Stored.Add(message);
            return Task.CompletedTask;
        }
    }

    private sealed class SystemTokenProvider : ICatTokenProvider
    {
        public Task<string?> GetTokenAsync(CatTokenSubject subject, CancellationToken cancellationToken = default) =>
            Task.FromResult<string?>("system-token");
    }

    private static CatChange Change() => new()
    {
        Table = "dbo_BookPrice",
        Source = "Bookshop",
        Operation = CatChangeOperation.Update,
        Lsn = Lsn.Of(5),
        SequenceValue = Lsn.Of(1),
        TransactionId = [0xAB, 0xCD],
        TransactionTime = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero),
        Keys = new Dictionary<string, object?> { ["Id"] = 1 },
        Old = new Dictionary<string, object?> { ["Price"] = 10m },
        New = new Dictionary<string, object?> { ["Price"] = 12m }
    };

    private static (CatMessagingChangeSink Sink, RecordingDirectSender Sender) CreateSink(CatCdcMessageToken token = CatCdcMessageToken.None)
    {
        var sender = new RecordingDirectSender();
        var services = new ServiceCollection();
        services.AddScoped<ICatDirectMessageSender>(_ => sender);
        var provider = services.BuildServiceProvider();
        var options = new CatSqlCdcMessagingOptions { Token = token };
        return (new CatMessagingChangeSink(provider.GetRequiredService<IServiceScopeFactory>(), options), sender);
    }

    private static IConfiguration Configuration(Dictionary<string, string?>? values = null)
    {
        var all = new Dictionary<string, string?> { ["CatSqlCdc:ConnectionString"] = "Server=x" };
        foreach (var pair in values ?? [])
        {
            all[pair.Key] = pair.Value;
        }

        return new ConfigurationBuilder().AddInMemoryCollection(all).Build();
    }

    [Test]
    public async Task Sink_ChangeWithoutMapping_PublishesTheDefaultMessage()
    {
        var (sink, sender) = CreateSink();
        var change = Change();

        await sink.SendAsync(change, change);

        var message = sender.Of<CatCdcChangeMessage>().Single();
        Assert.That(message.MessageId, Is.EqualTo(change.MessageId));
        Assert.That(message.Table, Is.EqualTo("dbo_BookPrice"));
        Assert.That(message.Source, Is.EqualTo("Bookshop"));
        Assert.That(message.Operation, Is.EqualTo(CatChangeOperation.Update));
        Assert.That(message.TransactionId, Is.EqualTo("ABCD"));
        Assert.That(message.New!["Price"], Is.EqualTo(12m));
        Assert.That(message.Old!["Price"], Is.EqualTo(10m));
    }

    [Test]
    public async Task Sink_MappedMessage_GetsTheIdOfTheChange()
    {
        var (sink, sender) = CreateSink();
        var change = Change();

        await sink.SendAsync(change, new BookPriceChanged { Isbn = "1" });

        Assert.That(sender.Of<ICatEventMessage>().Single().MessageId, Is.EqualTo(change.MessageId));
    }

    [Test]
    public async Task Sink_SendsWithoutAToken_ByDefault()
    {
        var (sink, sender) = CreateSink();

        await sink.SendAsync(Change(), new BookPriceChanged());

        Assert.That(sender.Sent.Single().Subject, Is.Null);
    }

    [Test]
    public async Task Sink_SendsAsTheSystem_WhenTheOptionSaysSo()
    {
        var (sink, sender) = CreateSink(CatCdcMessageToken.System);

        await sink.SendAsync(Change(), new BookPriceChanged());

        Assert.That(sender.Sent.Single().Subject, Is.EqualTo(CatTokenSubject.System));
    }

    [Test]
    public async Task Sink_WithTheOutboxOn_StillSendsStraightToTheTransport()
    {
        var transport = new FakeTransport();
        var outbox = new StoringSink();
        var services = new ServiceCollection();
        services.AddSingleton<ICatMessageTransport>(transport);
        services.AddCatMessagingModule();
        // AddCatOutbox replaces the outgoing sink like this, so ICatMessageSender would only store the message.
        services.Replace(ServiceDescriptor.Scoped<ICatOutgoingMessageSink>(_ => outbox));
        services.AddCatSqlCdcMessaging();
        var provider = services.BuildServiceProvider();
        var sink = provider.GetRequiredService<ICatChangeSink>();
        var change = Change();

        await sink.SendAsync(change, change);

        Assert.That(transport.Sent.Single().MessageId, Is.EqualTo(change.MessageId));
        Assert.That(outbox.Stored, Is.Empty);
    }

    [Test]
    public void Sink_AsTheSystemWithoutATokenProvider_FailsWhenItIsCreated()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ICatMessageTransport>(new FakeTransport());
        services.AddCatMessagingModule();
        services.AddCatSqlCdcMessaging(options => options.Token = CatCdcMessageToken.System);
        var provider = services.BuildServiceProvider();

        var exception = Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<ICatChangeSink>());
        Assert.That(exception!.Message, Does.Contain("ICatTokenProvider"));
    }

    [Test]
    public void Sink_AsTheSystemWithATokenProvider_IsCreated()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ICatMessageTransport>(new FakeTransport());
        services.AddSingleton<ICatTokenProvider, SystemTokenProvider>();
        services.AddCatMessagingModule();
        services.AddCatSqlCdcMessaging(options => options.Token = CatCdcMessageToken.System);
        var provider = services.BuildServiceProvider();

        Assert.That(provider.GetRequiredService<ICatChangeSink>(), Is.TypeOf<CatMessagingChangeSink>());
    }

    [Test]
    public async Task Sink_MessageThatCannotTakeTheId_Throws()
    {
        var (sink, _) = CreateSink();

        await Assert.ThrowsAsync<InvalidOperationException>(() => sink.SendAsync(Change(), new ForeignMessage()));
    }

    [Test]
    public async Task Sink_MessageThatIsNotAnEvent_Throws()
    {
        var (sink, _) = CreateSink();

        await Assert.ThrowsAsync<InvalidOperationException>(() => sink.SendAsync(Change(), "text"));
    }

    [Test]
    public void AddTable_NameWithSqlCharacters_Throws()
    {
        var builder = new CatCdcBuilder();

        Assert.Throws<ArgumentException>(() => builder.AddTable("dbo_Book]; DROP TABLE x;--"));
    }

    [Test]
    public void AddTable_SameTableTwice_Throws()
    {
        var builder = new CatCdcBuilder().AddTable("dbo_Book");

        Assert.Throws<InvalidOperationException>(() => builder.AddTable("DBO_BOOK"));
    }

    [Test]
    public void AddTable_WithoutMapping_Throws()
    {
        var builder = new CatCdcBuilder();

        Assert.Throws<InvalidOperationException>(() => builder.AddTable<BookPriceChanged>("dbo_Book", _ => { }));
    }

    [Test]
    public void AddCatSqlCdc_RegistersTheHostedServiceAndBindsTheSettings()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["CatSqlCdc:ConnectionString"] = "Server=x",
            ["CatSqlCdc:BatchSize"] = "50",
            ["CatSqlCdc:OnRetentionGap"] = "SkipToOldest"
        }).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<ICatMessageTransport>(new FakeTransport());
        services.AddCatMessagingModule();
        services.AddCatSqlCdcMessaging();

        services.AddCatSqlCdc(configuration, b => b.AddTable("dbo_Book"));
        var provider = services.BuildServiceProvider();

        var settings = provider.GetRequiredService<CatCdcSettings>();
        Assert.That(settings.BatchSize, Is.EqualTo(50));
        Assert.That(settings.OnRetentionGap, Is.EqualTo(CatCdcGapBehavior.SkipToOldest));
        Assert.That(provider.GetServices<IHostedService>().OfType<CatCdcService>(), Has.Exactly(1).Items);
        Assert.That(provider.GetRequiredService<ICatChangeSink>(), Is.TypeOf<CatMessagingChangeSink>());
    }

    [Test]
    public void AddCatSqlCdc_CalledTwice_ReadsTheTablesOfBothCalls_WithOneReader()
    {
        var services = new ServiceCollection();

        services.AddCatSqlCdc(Configuration(), cdc => cdc.AddTable("dbo_Order"));
        services.AddCatSqlCdc(Configuration(), cdc => cdc.AddTable("dbo_Invoice"));

        var provider = services.BuildServiceProvider();
        var tables = provider.GetRequiredService<IReadOnlyList<CatCdcTable>>();
        Assert.That(tables.Select(t => t.CaptureInstance), Is.EqualTo(new[] { "dbo_Order", "dbo_Invoice" }));
        Assert.That(services.Count(d => d.ImplementationType == typeof(CatCdcService)), Is.EqualTo(1));
        Assert.That(services.Count(d => d.ServiceType == typeof(CatCdcSettings)), Is.EqualTo(1));
    }

    [Test]
    public void AddCatSqlCdc_SameTableInTwoCalls_ThrowsAndNamesTheTable()
    {
        var services = new ServiceCollection();
        services.AddCatSqlCdc(Configuration(), cdc => cdc.AddTable("dbo_Order"));

        var exception = Assert.Throws<InvalidOperationException>(() => services.AddCatSqlCdc(Configuration(), cdc => cdc.AddTable("dbo_Order")));
        Assert.That(exception!.Message, Does.Contain("dbo_Order"));
    }

    [TestCase("BatchSize", "0", "BatchSize")]
    [TestCase("BatchSize", "100001", "BatchSize")]
    [TestCase("PollInterval", "00:00:00", "PollInterval")]
    [TestCase("PollInterval", "-00:00:01", "PollInterval")]
    [TestCase("ClaimLease", "00:00:00", "ClaimLease")]
    [TestCase("ClaimLease", "00:00:01", "ClaimLease")]
    [TestCase("MaxAttempts", "0", "MaxAttempts")]
    [TestCase("RetryDelay", "00:00:00", "RetryDelay")]
    [TestCase("MaxRetryDelay", "00:00:00.500", "MaxRetryDelay")]
    public void AddCatSqlCdc_SettingThatBreaksTheReader_ThrowsAndNamesIt(string key, string value, string named)
    {
        var configuration = Configuration(new Dictionary<string, string?> { ["CatSqlCdc:" + key] = value });

        var exception = Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddCatSqlCdc(configuration, _ => { }));
        Assert.That(exception!.Message, Does.Contain("CatSqlCdc:" + named));
    }

    [Test]
    public void AddCatSqlCdc_ConnectionStringName_ReadsTheNamedConnectionString()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:inventory"] = "Server=inventory",
            ["CatSqlCdc:ConnectionStringName"] = "inventory"
        }).Build();
        var services = new ServiceCollection();

        services.AddCatSqlCdc(configuration, _ => { });

        Assert.That(services.BuildServiceProvider().GetRequiredService<CatCdcSettings>().ConnectionString, Is.EqualTo("Server=inventory"));
    }

    [Test]
    public void AddCatSqlCdc_ConnectionStringWins_OverTheName()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:inventory"] = "Server=inventory",
            ["CatSqlCdc:ConnectionString"] = "Server=own",
            ["CatSqlCdc:ConnectionStringName"] = "inventory"
        }).Build();
        var services = new ServiceCollection();

        services.AddCatSqlCdc(configuration, _ => { });

        Assert.That(services.BuildServiceProvider().GetRequiredService<CatCdcSettings>().ConnectionString, Is.EqualTo("Server=own"));
    }

    [Test]
    public void AddCatSqlCdc_NamedConnectionStringMissing_ThrowsAndNamesBothKeys()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["CatSqlCdc:ConnectionStringName"] = "inventory"
        }).Build();

        var exception = Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddCatSqlCdc(configuration, _ => { }));
        Assert.That(exception!.Message, Does.Contain("CatSqlCdc:ConnectionString").And.Contain("ConnectionStrings:inventory"));
    }

    [Test]
    public void AddCatSqlCdc_NoConnectionStringAtAll_ThrowsAndNamesBothSettings()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>()).Build();

        var exception = Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddCatSqlCdc(configuration, _ => { }));
        Assert.That(exception!.Message, Does.Contain("CatSqlCdc:ConnectionString").And.Contain("CatSqlCdc:ConnectionStringName"));
    }

    [Test]
    public void AddCatSqlCdc_TheDefaults_PassTheCheck()
    {
        Assert.DoesNotThrow(() => new ServiceCollection().AddCatSqlCdc(Configuration(), _ => { }));
    }

    [Test]
    public void SqlServerDatabase_WithoutConnectionString_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => new SqlServerCdcDatabase(new CatCdcSettings()));
    }

    [Test]
    public void SqlServerDatabase_SchemaWithSqlCharacters_Throws()
    {
        Assert.Throws<InvalidOperationException>(() =>
            new SqlServerCdcDatabase(new CatCdcSettings { ConnectionString = "Server=x", Schema = "x]; DROP TABLE y;--" }));
    }
}

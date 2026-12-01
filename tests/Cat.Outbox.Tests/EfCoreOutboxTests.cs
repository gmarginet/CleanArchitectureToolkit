using Cat.Messaging.Abstractions;
using Cat.Outbox.Abstractions;
using Cat.Outbox.EFCore;
using Cat.Outbox.EFCore.Extensions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Cat.Outbox.Tests;

[TestFixture]
public class EfCoreOutboxTests
{
    [Test]
    public void AddCatOutbox_MapsTheOutboxTable()
    {
        using var context = new OutboxTestContext();

        var entity = context.Model.FindEntityType(typeof(CatOutboxMessage));

        Assert.That(entity, Is.Not.Null);
        Assert.That(entity!.GetTableName(), Is.EqualTo("CatOutbox"));
        Assert.That(entity.FindPrimaryKey()!.Properties.Single().Name, Is.EqualTo(nameof(CatOutboxMessage.Id)));
    }

    [Test]
    public async Task Store_AMessageThatIsNeverSaved_LogsAWarningWithTheMessageWhenTheScopeEnds()
    {
        var logs = new ListLoggerProvider();
        using var connection = new SqliteConnection("Data Source=:memory:");
        await using var provider = BuildServices(connection, logs);
        var message = NewMessage();

        using (var scope = provider.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<ICatOutboxStore>().AddAsync(message);
        }

        var warning = logs.Lines.Single(line => line.Level == LogLevel.Warning);
        Assert.That(warning.Text, Does.Contain(message.MessageId.ToString()));
        Assert.That(warning.Text, Does.Contain("orders"));
    }

    [Test]
    public async Task Store_AMessageThatIsSaved_LogsNothingWhenTheScopeEnds()
    {
        var logs = new ListLoggerProvider();
        using var connection = new SqliteConnection("Data Source=:memory:");
        await using var provider = BuildServices(connection, logs);

        using (var scope = provider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<SqliteOutboxContext>();
            await context.Database.EnsureCreatedAsync();
            await scope.ServiceProvider.GetRequiredService<ICatOutboxStore>().AddAsync(NewMessage());
            await context.SaveChangesAsync();
        }

        Assert.That(logs.Lines.Where(line => line.Level >= LogLevel.Warning), Is.Empty);
    }

    private static ServiceProvider BuildServices(SqliteConnection connection, ListLoggerProvider logs)
    {
        connection.Open();
        var services = new ServiceCollection();
        services.AddLogging(builder => builder.AddProvider(logs));
        services.AddDbContext<SqliteOutboxContext>(options => options.UseSqlite(connection));
        services.AddCatOutboxEfCore<SqliteOutboxContext>();
        return services.BuildServiceProvider();
    }

    private static CatOutgoingMessage NewMessage() => new()
    {
        EntityName = "orders",
        Kind = CatMessageKind.Event,
        Body = [1],
        ContentType = "application/json",
        MessageId = Guid.NewGuid(),
        CorrelationId = Guid.NewGuid(),
        Subject = "order.placed"
    };

    private sealed class OutboxTestContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
            optionsBuilder.UseSqlServer("Server=localhost;Database=Unused;");

        protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.AddCatOutbox();
    }

    private sealed class SqliteOutboxContext(DbContextOptions<SqliteOutboxContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.AddCatOutbox();
    }

    /// <summary>
    /// A logger provider that keeps every line of every category, so a test can check what was logged.
    /// </summary>
    private sealed class ListLoggerProvider : ILoggerProvider
    {
        public List<(LogLevel Level, string Text)> Lines { get; } = [];

        public ILogger CreateLogger(string categoryName) => new ListLogger(Lines);

        public void Dispose()
        {
        }

        private sealed class ListLogger(List<(LogLevel Level, string Text)> lines) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
                Func<TState, Exception?, string> formatter)
            {
                lock (lines)
                {
                    lines.Add((logLevel, formatter(state, exception)));
                }
            }
        }
    }
}

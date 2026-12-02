using Cat.Inbox.EFCore;
using Cat.Inbox.EFCore.Extensions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Inbox.Tests;

/// <summary>
/// A row that an endpoint or a handler of the tests saves as its work.
/// </summary>
public class Payment
{
    public Guid Id { get; set; }

    public string Note { get; set; } = "";
}

/// <summary>
/// A context with the inbox and the rows of the work, so one save writes both.
/// </summary>
public class InboxTestContext(DbContextOptions<InboxTestContext> options) : DbContext(options)
{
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

/// <summary>
/// The real EF Core inbox store on SQLite in memory. The connection stays open, because SQLite drops the database when it closes.
/// </summary>
public sealed class InboxTestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public InboxTestDatabase(Action<IServiceCollection>? configure = null)
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var services = new ServiceCollection();
        services.AddDbContext<InboxTestContext>(options => options.UseSqlite(_connection));
        services.AddCatInboxEfCore<InboxTestContext>();
        configure?.Invoke(services);
        Provider = services.BuildServiceProvider();

        using var scope = Provider.CreateScope();
        scope.ServiceProvider.GetRequiredService<InboxTestContext>().Database.EnsureCreated();
    }

    public ServiceProvider Provider { get; }

    /// <summary>
    /// Adds the context to a service collection of its own, such as the one of a web application, on the same database.
    /// </summary>
    public void AddTo(IServiceCollection services)
    {
        services.AddDbContext<InboxTestContext>(options => options.UseSqlite(_connection));
        services.AddCatInboxEfCore<InboxTestContext>();
    }

    public async Task<CatInboxMessage?> RowAsync(string messageId)
    {
        using var scope = Provider.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<InboxTestContext>().Set<CatInboxMessage>().AsNoTracking()
            .SingleOrDefaultAsync(row => row.MessageId == messageId);
    }

    public async Task<List<CatInboxMessage>> RowsAsync()
    {
        using var scope = Provider.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<InboxTestContext>().Set<CatInboxMessage>().AsNoTracking().ToListAsync();
    }

    public async Task<int> PaymentsAsync()
    {
        using var scope = Provider.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<InboxTestContext>().Set<Payment>().CountAsync();
    }

    public void Dispose()
    {
        Provider.Dispose();
        _connection.Dispose();
    }
}

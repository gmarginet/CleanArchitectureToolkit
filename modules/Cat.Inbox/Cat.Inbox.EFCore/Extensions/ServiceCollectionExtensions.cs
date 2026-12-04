using Cat.Inbox.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Cat.Inbox.EFCore.Extensions;

/// <summary>
/// Registration helpers for the EF Core inbox.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the inbox store on the given context, and the interceptor that adds the mark of the inbox to the first save of the work.
    /// The context must call <see cref="ModelBuilderExtensions.AddCatInbox"/> in <c>OnModelCreating</c>.
    /// </summary>
    /// <remarks>
    /// The interceptor reaches the context through <c>ConfigureDbContext</c>, so it works with <c>AddDbContext</c>, <c>AddDbContextPool</c>,
    /// <c>AddDbContextFactory</c> and <c>AddPooledDbContextFactory</c>, before or after this call. A context that only uses <c>OnConfiguring</c>
    /// needs <see cref="DbContextOptionsBuilderExtensions.AddCatInboxInterceptor{TDbContext}"/> there.
    /// </remarks>
    /// <typeparam name="TDbContext">The context of the service that holds the inbox table.</typeparam>
    /// <param name="services">The service collection to add to.</param>
    /// <returns>The same service collection, so calls can be chained.</returns>
    public static IServiceCollection AddCatInboxEfCore<TDbContext>(this IServiceCollection services)
        where TDbContext : DbContext
    {
        services.AddScoped<ICatInboxStore, EfCoreInboxStore<TDbContext>>();
        services.TryAddSingleton(provider => new CatInboxInterceptor<TDbContext>(provider.GetService<ILoggerFactory>()));
        services.ConfigureDbContext<TDbContext>((provider, options) =>
            options.AddInterceptors(provider.GetRequiredService<CatInboxInterceptor<TDbContext>>()));
        return services;
    }
}

using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cat.Inbox.EFCore.Extensions;

/// <summary>
/// Adds the interceptor of the inbox to a context that <c>AddCatInboxEfCore</c> can't reach.
/// </summary>
public static class DbContextOptionsBuilderExtensions
{
    /// <summary>
    /// Adds the interceptor that puts the mark of the inbox in the first save of the work. Call it in <c>OnConfiguring</c> of a context that only
    /// configures itself there. <c>AddCatInboxEfCore</c> adds it to every other context, and the line next to it does no harm.
    /// </summary>
    /// <typeparam name="TDbContext">The context type of the inbox store, the same one as in <c>AddCatInboxEfCore</c>.</typeparam>
    /// <param name="optionsBuilder">The options builder of the context.</param>
    /// <param name="loggerFactory">Logs the warning of a second save after the mark. Optional.</param>
    /// <returns>The same options builder, so calls can be chained.</returns>
    public static DbContextOptionsBuilder AddCatInboxInterceptor<TDbContext>(this DbContextOptionsBuilder optionsBuilder,
        ILoggerFactory? loggerFactory = null)
        where TDbContext : DbContext
    {
        // OnConfiguring runs for every context, so one interceptor per logger factory is reused. It keeps no state of its own.
        var interceptor = loggerFactory == null
            ? Interceptors<TDbContext>.WithoutLogger
            : Interceptors<TDbContext>.WithLogger.GetValue(loggerFactory, factory => new CatInboxInterceptor<TDbContext>(factory));
        return optionsBuilder.AddInterceptors(interceptor);
    }

    private static class Interceptors<TDbContext>
        where TDbContext : DbContext
    {
        public static readonly CatInboxInterceptor<TDbContext> WithoutLogger = new();

        public static readonly ConditionalWeakTable<ILoggerFactory, CatInboxInterceptor<TDbContext>> WithLogger = new();
    }
}

using System;
using Cat.Sql.Cdc.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Sql.Cdc.Messaging.Extensions;

/// <summary>
/// Registration helpers for the bridge between the change data capture module and <c>Cat.Messaging</c>.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the sink that sends every change as an event message through <c>ICatDirectMessageSender</c>.
    /// It sends straight to the transport and never through the outbox, also when <c>Cat.Outbox</c> is on.
    /// Register <c>Cat.Messaging</c> as well.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="configure">Sets the options, such as the token of the messages. Optional.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddCatSqlCdcMessaging(this IServiceCollection services, Action<CatSqlCdcMessagingOptions>? configure = null)
    {
        var options = new CatSqlCdcMessagingOptions();
        configure?.Invoke(options);

        services.AddSingleton(options);
        services.AddSingleton<ICatChangeSink, CatMessagingChangeSink>();
        return services;
    }
}

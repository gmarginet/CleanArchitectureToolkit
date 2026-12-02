using Cat.Outbox.Abstractions;
using System;
using Cat.Messaging.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Cat.Outbox.Extensions;

/// <summary>
/// Registration helpers for the outbox.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Turns the outbox on. The message sender then stores messages instead of sending them,
    /// and a background service sends the stored messages to the transport.
    /// Call it after <c>AddCatMessagingModule</c>, and register an <see cref="ICatOutboxStore"/> too,
    /// such as the one from <c>Cat.Outbox.EFCore</c>.
    /// The settings are checked when the host starts, so a wrong value stops the host before it takes requests.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="configure">Changes the settings of the outbox sender.</param>
    /// <returns>The same service collection, so calls can be chained.</returns>
    public static IServiceCollection AddCatOutbox(this IServiceCollection services,
        Action<CatOutboxOptions>? configure = null)
    {
        services.RemoveAll<ICatOutgoingMessageSink>();
        services.AddScoped<ICatOutgoingMessageSink, OutboxMessageSink>();

        var options = services.AddOptions<CatOutboxOptions>();
        if (configure is not null)
        {
            options.Configure(configure);
        }

        options.Validate(value => value.MaxAttempts is null || value.MaxAttempts >= 1, "MaxAttempts of the outbox must be at least 1, or null to never give up.")
            .Validate(value => value.BatchSize >= 1, "BatchSize of the outbox must be at least 1.")
            .Validate(value => value.PollInterval > TimeSpan.Zero, "PollInterval of the outbox must be longer than zero.")
            .Validate(value => value.MaxRetryDelay > TimeSpan.Zero, "MaxRetryDelay of the outbox must be longer than zero.")
            .Validate(value => value.LeaseDuration > TimeSpan.Zero, "LeaseDuration of the outbox must be longer than zero.")
            // A wrong value stops the host before it takes requests, not when the sender first reads the settings.
            .ValidateOnStart();

        services.TryAddSingleton(TimeProvider.System);
        services.AddHostedService<OutboxSender>();

        return services;
    }
}

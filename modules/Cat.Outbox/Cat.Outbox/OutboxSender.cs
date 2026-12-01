using Cat.Outbox.Abstractions;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cat.Messaging.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Cat.Outbox;

/// <summary>
/// Background service that sends the pending messages of the outbox to the transport.
/// A message is marked as sent after the transport accepted it, so a crash in between sends it twice, never zero times.
/// A receiver must handle a message more than once, and duplicate detection of the bus helps with the same message ID.
/// Only the instance that holds the lease of the store sends, so in normal work several instances of a service do not send the same row.
/// A send that takes longer than <see cref="CatOutboxOptions.LeaseDuration"/> lets another instance take the lease over, and then a row can go twice too.
/// </summary>
internal sealed class OutboxSender : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<CatOutboxOptions> _options;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<OutboxSender> _logger;

    /// <summary>
    /// Creates the sender.
    /// </summary>
    /// <param name="scopeFactory">Opens a scope for each round, because the store is scoped.</param>
    /// <param name="options">The settings of the outbox.</param>
    /// <param name="timeProvider">The clock for the waits between tries.</param>
    /// <param name="logger">The logger.</param>
    public OutboxSender(IServiceScopeFactory scopeFactory, IOptions<CatOutboxOptions> options, TimeProvider timeProvider,
        ILogger<OutboxSender> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options;
        _timeProvider = timeProvider;
        _logger = logger;
        Holder = Environment.MachineName + "/" + Guid.NewGuid().ToString("N");
    }

    /// <summary>
    /// The name of this sender in the lease. It is unique for every instance of the sender.
    /// </summary>
    internal string Holder { get; }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // The start counts as the end of a round, so the gauge grows when the first round already fails.
        CatOutboxTelemetry.RecordRoundEnded(_timeProvider);

        while (!stoppingToken.IsCancellationRequested)
        {
            bool goOnAtOnce;
            try
            {
                goOnAtOnce = await RunRoundAsync(stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            if (goOnAtOnce)
            {
                continue;
            }

            try
            {
                await Task.Delay(_options.Value.PollInterval, stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        await ReleaseLeaseAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Runs one round and says whether the next round starts at once.
    /// It starts at once only after a full batch in which every message was sent, because more messages are likely waiting.
    /// After a failure, or a batch that was not full, the sender waits <see cref="CatOutboxOptions.PollInterval"/>,
    /// so it does not hammer a bus that is down.
    /// A round that ends without an exception updates the gauge <c>cat.outbox.round.age</c>.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns><see langword="true"/> when the next round starts at once.</returns>
    internal async Task<bool> RunRoundAsync(CancellationToken cancellationToken)
    {
        try
        {
            var (read, sent) = await SendBatchAsync(cancellationToken).ConfigureAwait(false);
            CatOutboxTelemetry.RecordRoundEnded(_timeProvider);
            return read >= _options.Value.BatchSize && sent == read;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "The outbox sender failed. It tries again after the poll interval.");
            return false;
        }
    }

    /// <summary>
    /// Sends one batch, see <see cref="SendBatchAsync"/>.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of messages that were sent.</returns>
    internal async Task<int> SendPendingAsync(CancellationToken cancellationToken) =>
        (await SendBatchAsync(cancellationToken).ConfigureAwait(false)).Sent;

    /// <summary>
    /// Sends one batch. A failing message holds back the messages with the same key for the rest of the round,
    /// and the store holds them back in later rounds until it goes or fails. The key follows <see cref="CatOutboxOptions.OrderScope"/>.
    /// The round stops when the sender does not hold the lease, or lost it.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of messages read from the store, and the number that were sent.</returns>
    private async Task<(int Read, int Sent)> SendBatchAsync(CancellationToken cancellationToken)
    {
        var options = _options.Value;
        var sent = 0;

        using var scope = _scopeFactory.CreateScope();
        var store = scope.ServiceProvider.GetRequiredService<ICatOutboxStore>();
        var transport = scope.ServiceProvider.GetRequiredService<ICatMessageTransport>();

        if (!await store.TryAcquireLeaseAsync(Holder, options.LeaseDuration, cancellationToken).ConfigureAwait(false))
        {
            return (0, 0);
        }

        var pending = await store.GetPendingAsync(options.BatchSize, options.OrderScope, _timeProvider.GetUtcNow(), cancellationToken)
            .ConfigureAwait(false);

        var blockedKeys = new HashSet<string>(StringComparer.Ordinal);
        var first = true;

        foreach (var item in pending)
        {
            var key = KeyOf(item, options.OrderScope);
            if (key is not null && blockedKeys.Contains(key))
            {
                continue;
            }

            if (item.ReadError is not null)
            {
                await store.MarkFailedAsync(item.Id, item.ReadError, _timeProvider.GetUtcNow(), cancellationToken).ConfigureAwait(false);
                _logger.LogError(
                    "The outbox row {OutboxId} with message {MessageId} for {EntityName} cannot be read and is marked as failed. Trying again cannot fix it. Error: {Error}",
                    item.Id, item.Message.MessageId, item.Message.EntityName, item.ReadError);
                CatOutboxTelemetry.RecordMessage(item.Message.EntityName, CatOutboxTelemetry.StatusFailed);
                continue;
            }

            if (!first && !await store.TryAcquireLeaseAsync(Holder, options.LeaseDuration, cancellationToken).ConfigureAwait(false))
            {
                _logger.LogWarning("The outbox sender lost its lease and stops this round. Another instance sends now.");
                break;
            }

            first = false;

            try
            {
                await transport.SendAsync(item.Message, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (!(exception is OperationCanceledException && cancellationToken.IsCancellationRequested))
            {
                await HandleFailureAsync(store, item, exception, options, cancellationToken).ConfigureAwait(false);
                if (key is not null)
                {
                    blockedKeys.Add(key);
                }

                continue;
            }

            await store.MarkSentAsync(item.Id, cancellationToken).ConfigureAwait(false);
            CatOutboxTelemetry.RecordMessage(item.Message.EntityName, CatOutboxTelemetry.StatusSent);
            sent++;
        }

        return (pending.Count, sent);
    }

    /// <summary>
    /// Gets the wait before the next try, after the given number of failed tries.
    /// It starts at the poll interval and doubles after every try, up to <see cref="CatOutboxOptions.MaxRetryDelay"/>.
    /// </summary>
    /// <param name="attemptCount">The number of failed tries, at least 1.</param>
    /// <param name="options">The settings of the outbox.</param>
    /// <returns>The wait.</returns>
    internal static TimeSpan RetryDelay(int attemptCount, CatOutboxOptions options)
    {
        var max = options.MaxRetryDelay;
        var delay = options.PollInterval;
        for (var i = 1; i < attemptCount && delay < max; i++)
        {
            delay = TimeSpan.FromTicks(delay.Ticks * 2);
        }

        return delay < max ? delay : max;
    }

    private async Task HandleFailureAsync(ICatOutboxStore store, CatOutboxItem item, Exception exception, CatOutboxOptions options,
        CancellationToken cancellationToken)
    {
        var attempt = item.AttemptCount + 1;
        var error = Describe(exception);
        var now = _timeProvider.GetUtcNow();
        var message = item.Message;

        if (options.MaxAttempts is int maxAttempts && attempt >= maxAttempts)
        {
            await store.MarkFailedAsync(item.Id, error, now, cancellationToken).ConfigureAwait(false);
            _logger.LogError(exception,
                "The outbox row {OutboxId} (message {MessageId}, entity {EntityName}) failed on try {Attempt} of {MaxAttempts} and is marked as failed. " +
                "Send it again with RetryFailedAsync of the outbox store.",
                item.Id, message.MessageId, message.EntityName, attempt, maxAttempts);
            CatOutboxTelemetry.RecordMessage(message.EntityName, CatOutboxTelemetry.StatusFailed);
            return;
        }

        var nextAttemptAt = now + RetryDelay(attempt, options);
        await store.RecordFailedAttemptAsync(item.Id, error, nextAttemptAt, cancellationToken).ConfigureAwait(false);
        _logger.LogWarning(exception,
            "The outbox row {OutboxId} (message {MessageId}, entity {EntityName}) failed on try {Attempt}. It tries again at {NextAttemptAt}.",
            item.Id, message.MessageId, message.EntityName, attempt, nextAttemptAt);
        CatOutboxTelemetry.RecordMessage(message.EntityName, CatOutboxTelemetry.StatusRetried);
    }

    private async Task ReleaseLeaseAsync()
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var store = scope.ServiceProvider.GetRequiredService<ICatOutboxStore>();
            await store.ReleaseLeaseAsync(Holder, CancellationToken.None).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "The outbox sender could not give its lease back. Another instance takes over when the lease runs out.");
        }
    }

    private static string? KeyOf(CatOutboxItem item, CatOutboxOrderScope orderScope) => orderScope switch
    {
        CatOutboxOrderScope.Global => string.Empty,
        CatOutboxOrderScope.None => null,
        _ => item.Message.EntityName + "\n" + item.Message.SessionId
    };

    private static string Describe(Exception exception)
    {
        var text = exception.GetType().FullName + ": " + exception.Message;
        return text.Length <= CatOutboxFailedItem.LastErrorMaxLength ? text : text.Substring(0, CatOutboxFailedItem.LastErrorMaxLength);
    }
}

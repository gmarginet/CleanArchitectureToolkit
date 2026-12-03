using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cat.Sql.Cdc.Abstractions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Cat.Sql.Cdc;

/// <summary>
/// The hosted service. It runs one loop for every captured table, and frees the tables it holds when it stops.
/// </summary>
internal sealed class CatCdcService : BackgroundService
{
    private static readonly TimeSpan ReleaseTimeout = TimeSpan.FromSeconds(5);

    private readonly IReadOnlyList<CatCdcTable> _tables;
    private readonly ICatCdcDatabase _database;
    private readonly ICatChangeSink _sink;
    private readonly CatCdcSettings _settings;
    private readonly CatCdcStatus _status;
    private readonly ILogger<CatCdcService> _logger;
    private readonly string _owner = $"{Environment.MachineName}:{Guid.NewGuid():N}";

    public CatCdcService(IReadOnlyList<CatCdcTable> tables, ICatCdcDatabase database, ICatChangeSink sink, CatCdcSettings settings,
        CatCdcStatus status, ILogger<CatCdcService> logger)
    {
        _tables = tables;
        _database = database;
        _sink = sink;
        _settings = settings;
        _status = status;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var loops = _tables
            .Select(table => new CatCdcTableReader(table, _database, _sink, _settings, _owner, _logger))
            .Select(reader => Task.Run(() => RunLoopAsync(reader, stoppingToken), stoppingToken))
            .ToList();

        try
        {
            await Task.WhenAll(loops).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The service is stopping.
        }
    }

    private async Task RunLoopAsync(CatCdcTableReader reader, CancellationToken cancellationToken)
    {
        try
        {
            await RunRoundsAsync(reader, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            await ReleaseAsync(reader).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Frees the table when the loop ends, so another instance takes over at its next poll and not after <see cref="CatCdcSettings.ClaimLease"/>.
    /// It has its own short timeout, because the stop token is already cancelled. When it fails, the lease runs out as before.
    /// </summary>
    private async Task ReleaseAsync(CatCdcTableReader reader)
    {
        try
        {
            using var timeout = new CancellationTokenSource(ReleaseTimeout);
            await reader.ReleaseAsync(timeout.Token).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "The reader of {Table} could not release its claim. Another instance takes over when the lease runs out.", reader.Name);
        }
    }

    private async Task RunRoundsAsync(CatCdcTableReader reader, CancellationToken cancellationToken)
    {
        var initialized = false;

        while (!cancellationToken.IsCancellationRequested)
        {
            var delay = _settings.PollInterval;

            try
            {
                if (!initialized)
                {
                    await reader.InitializeAsync(cancellationToken).ConfigureAwait(false);
                    initialized = true;
                }

                var count = await reader.PollAsync(cancellationToken).ConfigureAwait(false);
                _status.Succeed(reader.Name);

                // A full batch means more is waiting, so read again at once.
                if (count >= _settings.BatchSize)
                {
                    delay = TimeSpan.Zero;
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return;
            }
            catch (CatCdcGapException exception)
            {
                _logger.LogError(exception, "The reader of {Table} stops.", reader.Name);
                CatSqlCdcTelemetry.RecordError(reader.Name, "gap");
                _status.Stop(reader.Name, exception.Message);
                return;
            }
            catch (CatCdcChangeFailedException exception)
            {
                // The changes before it are saved. The next round starts with this change, after a wait that grows.
                var change = exception.Change;
                if (exception.GivenUp)
                {
                    _logger.LogError(exception.InnerException,
                        "The change {MessageId} at LSN 0x{Lsn} of {Table} failed {Attempts} times. The table waits on it and tries again in {RetryAfter}.",
                        change.MessageId, Convert.ToHexString(change.Lsn), reader.Name, exception.Attempts, exception.RetryAfter);
                }
                else
                {
                    _logger.LogWarning(exception.InnerException,
                        "The change {MessageId} at LSN 0x{Lsn} of {Table} failed {Attempts} time(s). It tries again in {RetryAfter}.",
                        change.MessageId, Convert.ToHexString(change.Lsn), reader.Name, exception.Attempts, exception.RetryAfter);
                }

                CatSqlCdcTelemetry.RecordError(reader.Name, "change");
                _status.Fail(reader.Name, exception, exception.GivenUp);
                delay = exception.RetryAfter;
            }
            catch (Exception exception)
            {
                // The position did not move, so the next round tries the same changes again.
                _logger.LogError(exception, "The reader of {Table} failed. It tries again.", reader.Name);
                CatSqlCdcTelemetry.RecordError(reader.Name, "poll");
                _status.Fail(reader.Name, exception);
            }

            if (delay > TimeSpan.Zero && !await WaitAsync(reader, delay, cancellationToken).ConfigureAwait(false))
            {
                return;
            }
        }
    }

    /// <summary>
    /// Waits before the next round. A reader that holds the claim renews it every half lease, so a long wait to try a change again
    /// does not hand the table to another instance.
    /// </summary>
    /// <returns><c>false</c> when the service is stopping.</returns>
    private async Task<bool> WaitAsync(CatCdcTableReader reader, TimeSpan delay, CancellationToken cancellationToken)
    {
        var half = TimeSpan.FromTicks(_settings.ClaimLease.Ticks / 2);
        var remaining = delay;

        while (remaining > TimeSpan.Zero)
        {
            var step = remaining < half ? remaining : half;
            try
            {
                await Task.Delay(step, cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return false;
            }

            remaining -= step;
            if (remaining > TimeSpan.Zero && reader.HoldsClaim)
            {
                try
                {
                    await reader.RenewAsync(cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    return false;
                }
                catch (Exception exception)
                {
                    // The next round claims again. Until then the lease may run out, and another instance may take over.
                    _logger.LogWarning(exception, "The reader of {Table} could not renew its claim while it waits.", reader.Name);
                }
            }
        }

        return true;
    }
}

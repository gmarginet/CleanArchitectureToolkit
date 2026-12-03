using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cat.Sql.Cdc.Abstractions;
using Microsoft.Extensions.Logging;

namespace Cat.Sql.Cdc;

/// <summary>
/// Reads one capture instance. One call of <see cref="PollAsync"/> is one round: claim, read, and for every change hand it over and save the position.
/// The position is saved after each change was handed to the sink, so a crash in between repeats only that change (at least once).
/// A change that fails is not skipped: the round ends there and the next round starts with it, after a wait that grows.
/// </summary>
internal sealed class CatCdcTableReader
{
    private readonly CatCdcTable _table;
    private readonly ICatCdcDatabase _database;
    private readonly ICatChangeSink _sink;
    private readonly CatCdcSettings _settings;
    private readonly ILogger _logger;
    private readonly string _owner;
    private readonly TimeProvider _timeProvider;
    private IReadOnlyList<string>? _keyColumns;
    private string _source = string.Empty;
    private long _renewedAt;
    private Guid? _failingChange;
    private int _attempts;

    public CatCdcTableReader(CatCdcTable table, ICatCdcDatabase database, ICatChangeSink sink, CatCdcSettings settings, string owner, ILogger logger,
        TimeProvider? timeProvider = null)
    {
        _table = table;
        _database = database;
        _sink = sink;
        _settings = settings;
        _owner = owner;
        _logger = logger;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public string Name => _table.CaptureInstance;

    /// <summary>
    /// Whether this reader held the claim at the end of its last round.
    /// </summary>
    public bool HoldsClaim { get; private set; }

    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await _database.EnsureCreatedAsync(Name, cancellationToken).ConfigureAwait(false);
        _source = string.IsNullOrWhiteSpace(_settings.Source)
            ? await _database.GetDatabaseNameAsync(cancellationToken).ConfigureAwait(false)
            : _settings.Source;
    }

    /// <summary>
    /// Does one round.
    /// </summary>
    /// <returns>The number of changes handed to the sink or skipped, or -1 when another instance holds the claim.</returns>
    /// <exception cref="CatCdcGapException">The position is older than the oldest change, and the setting says to fail.</exception>
    /// <exception cref="CatCdcChangeFailedException">A change could not be mapped or sent. The changes before it are saved.</exception>
    public async Task<int> PollAsync(CancellationToken cancellationToken)
    {
        if (!await RenewAsync(cancellationToken).ConfigureAwait(false))
        {
            return -1;
        }

        var min = await _database.GetMinLsnAsync(Name, cancellationToken).ConfigureAwait(false)
                  ?? throw new InvalidOperationException($"The capture instance '{Name}' does not exist. Enable change data capture for the table first.");
        var max = await _database.GetMaxLsnAsync(cancellationToken).ConfigureAwait(false);
        if (max == null)
        {
            return 0;
        }

        var position = await _database.GetPositionAsync(Name, cancellationToken).ConfigureAwait(false);
        if (position == null)
        {
            if (_settings.StartAt == CatCdcStartAt.Newest)
            {
                // The first start of the table skips what the change table already holds and saves the newest LSN as the position.
                _logger.LogInformation("The reader of {Table} starts at the newest change, so the changes made before it are not sent.", Name);
                CatSqlCdcTelemetry.SetCaughtUp(Name);
                return await SaveAsync(new CatCdcPosition(max, CatCdcBinary.Highest(max.Length)), cancellationToken).ConfigureAwait(false) ? 0 : -1;
            }

            // The first start reads everything the change table still holds.
            position = new CatCdcPosition(min, null);
        }
        else if (CatCdcBinary.Compare(position.Lsn, min) < 0)
        {
            if (_settings.OnRetentionGap == CatCdcGapBehavior.Fail)
            {
                throw new CatCdcGapException(
                    $"The change table of '{Name}' was cleaned up past the position of the reader, so changes may be lost. Set OnRetentionGap to SkipToOldest to go on.");
            }

            _logger.LogWarning("The change table of {Table} was cleaned up past the position of the reader. Changes are lost. It goes on at the oldest change.", Name);
            CatSqlCdcTelemetry.RecordError(Name, "gap");
            position = new CatCdcPosition(min, null);
        }

        _keyColumns ??= await _database.GetKeyColumnsAsync(Name, cancellationToken).ConfigureAwait(false);
        var changes = await _database.ReadChangesAsync(Name, position, max, _settings.BatchSize, _keyColumns, cancellationToken).ConfigureAwait(false);

        if (changes.Count == 0)
        {
            // Nothing for this table up to the newest LSN. Move the position there, so the clean-up of the
            // change table is not taken for a gap when the table stays quiet for a long time.
            CatSqlCdcTelemetry.SetCaughtUp(Name);
            return await SaveAsync(new CatCdcPosition(max, CatCdcBinary.Highest(max.Length)), cancellationToken).ConfigureAwait(false) ? 0 : -1;
        }

        var handled = 0;
        foreach (var change in changes)
        {
            // A slow sink must not let the lease run out in the middle of a round.
            if (RenewalDue() && !await RenewAsync(cancellationToken).ConfigureAwait(false))
            {
                return -1;
            }

            // This change is the oldest one that is not sent yet, so it sets the lag.
            CatSqlCdcTelemetry.SetPending(Name, change.TransactionTime);
            change.Source = _source;

            if (!await TrySendAsync(change, cancellationToken).ConfigureAwait(false))
            {
                // Skipped after too many tries. Save the position past it and go on.
                if (!await SaveAsync(new CatCdcPosition(change.Lsn, change.SequenceValue), cancellationToken).ConfigureAwait(false))
                {
                    return -1;
                }

                handled++;
                continue;
            }

            CatSqlCdcTelemetry.RecordChange(Name, change.Operation);
            if (!await SaveAsync(new CatCdcPosition(change.Lsn, change.SequenceValue), cancellationToken).ConfigureAwait(false))
            {
                return -1;
            }

            handled++;
        }

        if (changes.Count < _settings.BatchSize)
        {
            // The round read everything up to the newest LSN.
            CatSqlCdcTelemetry.SetCaughtUp(Name);
        }

        // After a full batch more is waiting. The next change is not older than the last one, so the lag stays at its time until the next round.
        return handled;
    }

    /// <summary>
    /// Renews the claim, or takes the table when it is free. Called at the start of a round, during a round and while the service waits.
    /// </summary>
    /// <returns><c>true</c> when this reader holds the claim now.</returns>
    public async Task<bool> RenewAsync(CancellationToken cancellationToken)
    {
        var held = HoldsClaim;
        HoldsClaim = await _database.TryClaimAsync(Name, _owner, _settings.ClaimLease, cancellationToken).ConfigureAwait(false);
        if (HoldsClaim)
        {
            _renewedAt = _timeProvider.GetTimestamp();
        }
        else if (held)
        {
            _logger.LogWarning("The reader of {Table} lost its claim. Another instance goes on from the last saved change.", Name);
            CatSqlCdcTelemetry.Forget(Name);
        }

        return HoldsClaim;
    }

    /// <summary>
    /// Frees the table for another instance, when this reader holds it. Called when the service stops.
    /// </summary>
    public async Task ReleaseAsync(CancellationToken cancellationToken)
    {
        if (!HoldsClaim)
        {
            return;
        }

        HoldsClaim = false;
        CatSqlCdcTelemetry.Forget(Name);
        await _database.ReleaseAsync(Name, _owner, cancellationToken).ConfigureAwait(false);
    }

    /// <returns><c>true</c> when the change was handed to the sink, <c>false</c> when it failed too often and is skipped.</returns>
    private async Task<bool> TrySendAsync(CatChange change, CancellationToken cancellationToken)
    {
        try
        {
            var message = _table.Map(change);
            await _sink.SendAsync(change, message, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            if (_failingChange != change.MessageId)
            {
                _failingChange = change.MessageId;
                _attempts = 0;
            }

            _attempts++;
            var givenUp = _attempts >= _settings.MaxAttempts;

            if (givenUp && _settings.OnPoisonChange == CatCdcPoisonBehavior.Skip)
            {
                _logger.LogError(exception,
                    "The change {MessageId} at LSN 0x{Lsn} of {Table} failed {Attempts} times. It is skipped and lost.",
                    change.MessageId, Convert.ToHexString(change.Lsn), Name, _attempts);
                CatSqlCdcTelemetry.RecordError(Name, "skipped");
                ClearFailure();
                return false;
            }

            throw new CatCdcChangeFailedException(Name, change, _attempts, givenUp, RetryDelay(_attempts), exception);
        }

        if (_failingChange == change.MessageId)
        {
            ClearFailure();
        }

        return true;
    }

    private void ClearFailure()
    {
        _failingChange = null;
        _attempts = 0;
    }

    private TimeSpan RetryDelay(int attempts)
    {
        var delay = _settings.RetryDelay;
        for (var i = 1; i < attempts && delay < _settings.MaxRetryDelay; i++)
        {
            delay += delay;
        }

        return delay < _settings.MaxRetryDelay ? delay : _settings.MaxRetryDelay;
    }

    private bool RenewalDue()
    {
        var half = TimeSpan.FromTicks(_settings.ClaimLease.Ticks / 2);
        return _timeProvider.GetElapsedTime(_renewedAt) >= half;
    }

    private async Task<bool> SaveAsync(CatCdcPosition position, CancellationToken cancellationToken)
    {
        if (await _database.SavePositionAsync(Name, _owner, position, _settings.ClaimLease, cancellationToken).ConfigureAwait(false))
        {
            _renewedAt = _timeProvider.GetTimestamp();
            return true;
        }

        HoldsClaim = false;
        CatSqlCdcTelemetry.Forget(Name);
        _logger.LogWarning("The reader of {Table} lost its claim before it could save its position. Another instance goes on from the last saved change.", Name);
        return false;
    }
}

using System;
using Cat.Sql.Cdc.Abstractions;

namespace Cat.Sql.Cdc;

/// <summary>
/// One change could not be mapped or sent. The reader stays on it and tries it again after <see cref="RetryAfter"/>.
/// </summary>
internal sealed class CatCdcChangeFailedException : Exception
{
    public CatCdcChangeFailedException(string table, CatChange change, int attempts, bool givenUp, TimeSpan retryAfter, Exception innerException)
        : base($"The change {change.MessageId} at LSN 0x{Convert.ToHexString(change.Lsn)} of '{table}' failed {attempts} time(s): {innerException.Message}", innerException)
    {
        Change = change;
        Attempts = attempts;
        GivenUp = givenUp;
        RetryAfter = retryAfter;
    }

    /// <summary>
    /// The change that failed.
    /// </summary>
    public CatChange Change { get; }

    /// <summary>
    /// How many times the change failed in a row.
    /// </summary>
    public int Attempts { get; }

    /// <summary>
    /// The change reached <see cref="CatCdcSettings.MaxAttempts"/>, so the health check reports a failure for the table.
    /// </summary>
    public bool GivenUp { get; }

    /// <summary>
    /// How long to wait before the next try.
    /// </summary>
    public TimeSpan RetryAfter { get; }
}

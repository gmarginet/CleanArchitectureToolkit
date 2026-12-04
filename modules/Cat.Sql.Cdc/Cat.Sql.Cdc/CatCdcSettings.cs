using System;

namespace Cat.Sql.Cdc;

/// <summary>
/// What to do when the change tables were cleaned up past the position of the reader, so changes may be lost.
/// </summary>
public enum CatCdcGapBehavior
{
    /// <summary>
    /// Stop reading the table, log an error, count it and report a failure in the health check. This is the default.
    /// </summary>
    Fail,

    /// <summary>
    /// Log a warning and go on at the oldest change that is still available. The changes in between are lost.
    /// </summary>
    SkipToOldest
}

/// <summary>
/// Where the reader starts a table that has no saved position yet.
/// </summary>
public enum CatCdcStartAt
{
    /// <summary>
    /// At the oldest change the change table still holds, so it sends every change it still has. This is the default.
    /// </summary>
    Oldest,

    /// <summary>
    /// At the newest change of that moment, so it sends only the changes made after the first start.
    /// Use it to add capture to a table that has had it on for a while, without a replay of the old changes.
    /// </summary>
    Newest
}

/// <summary>
/// What to do with a change that still fails after <see cref="CatCdcSettings.MaxAttempts"/> tries.
/// </summary>
public enum CatCdcPoisonBehavior
{
    /// <summary>
    /// Keep the table on the change and keep trying it, with the longest wait. Log an error and report a failure in the health check until it is sent.
    /// No change is lost. This is the default.
    /// </summary>
    Stop,

    /// <summary>
    /// Log an error with the change, count it and move past it. The change is lost. This also skips changes while the bus is down for long.
    /// </summary>
    Skip
}

/// <summary>
/// The settings of the reader. Bind them from the configuration section <c>CatSqlCdc</c>.
/// </summary>
public class CatCdcSettings
{
    /// <summary>
    /// The name of the configuration section.
    /// </summary>
    public const string ConfigurationSectionName = "CatSqlCdc";

    /// <summary>
    /// The largest <see cref="BatchSize"/> the module accepts.
    /// </summary>
    public const int MaxBatchSize = 100_000;

    /// <summary>
    /// The connection string of the captured database. The module keeps its position in this database too.
    /// When it is empty, the module reads the connection string named by <see cref="ConnectionStringName"/>.
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// The name of a connection string in the section <c>ConnectionStrings</c>, such as <c>inventory</c>.
    /// It is used when <see cref="ConnectionString"/> is empty, so a service and Aspire keep the connection string in one place.
    /// </summary>
    public string ConnectionStringName { get; set; } = string.Empty;

    /// <summary>
    /// Where a table without a saved position starts. The default is <see cref="CatCdcStartAt.Oldest"/>.
    /// It only counts on the first start of a table, so a restart or a deploy never skips a change.
    /// </summary>
    public CatCdcStartAt StartAt { get; set; } = CatCdcStartAt.Oldest;

    /// <summary>
    /// Where the change comes from, such as the name of the service. It goes into <see cref="Abstractions.CatChange.Source"/>.
    /// Empty means the name of the captured database.
    /// </summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>
    /// How long the reader waits after a poll that found nothing. Longer than zero. The default is 1 second.
    /// </summary>
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>
    /// The most changes one round reads. From 1 to <see cref="MaxBatchSize"/>. The default is 1000.
    /// The position is saved after every change.
    /// </summary>
    public int BatchSize { get; set; } = 1000;

    /// <summary>
    /// How many times a change is tried before it counts as failing for good. At least 1. The default is 10.
    /// See <see cref="OnPoisonChange"/> for what happens then.
    /// </summary>
    public int MaxAttempts { get; set; } = 10;

    /// <summary>
    /// The wait after the first failed try of a change. It doubles with every try, up to <see cref="MaxRetryDelay"/>.
    /// Longer than zero. The default is 1 second.
    /// </summary>
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>
    /// The longest wait between two tries of a change. At least <see cref="RetryDelay"/>. The default is 5 minutes.
    /// </summary>
    public TimeSpan MaxRetryDelay { get; set; } = TimeSpan.FromMinutes(5);

    /// <summary>
    /// What to do with a change that still fails after <see cref="MaxAttempts"/> tries. The default is <see cref="CatCdcPoisonBehavior.Stop"/>.
    /// </summary>
    public CatCdcPoisonBehavior OnPoisonChange { get; set; } = CatCdcPoisonBehavior.Stop;

    /// <summary>
    /// The schema in the captured database that holds the position table. The default is <c>catcdc</c>.
    /// </summary>
    public string Schema { get; set; } = "catcdc";

    /// <summary>
    /// How long one instance owns a table after it claimed it. A running reader renews the claim after every saved change,
    /// and at least every half lease, also while it waits to try a change again.
    /// If the reader dies, another instance takes over when the lease has run out. At least twice <see cref="PollInterval"/>.
    /// The default is 30 seconds.
    /// </summary>
    public TimeSpan ClaimLease { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// What to do when the position is older than the oldest available change. The default is <see cref="CatCdcGapBehavior.Fail"/>.
    /// </summary>
    public CatCdcGapBehavior OnRetentionGap { get; set; } = CatCdcGapBehavior.Fail;

    /// <summary>
    /// Checks the settings, so a value that breaks the reader stops the host at startup.
    /// </summary>
    /// <exception cref="InvalidOperationException">A setting has a value the reader cannot work with. The message names it.</exception>
    internal void Validate()
    {
        var section = ConfigurationSectionName;

        if (string.IsNullOrWhiteSpace(ConnectionString))
        {
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(ConnectionStringName)
                ? $"Set {section}:ConnectionString, or {section}:ConnectionStringName to the name of a connection string in ConnectionStrings."
                : $"{section}:ConnectionString is empty, and ConnectionStrings:{ConnectionStringName} named by {section}:ConnectionStringName is missing.");
        }

        if (PollInterval <= TimeSpan.Zero)
        {
            throw new InvalidOperationException($"{section}:PollInterval must be longer than zero.");
        }

        if (ClaimLease <= TimeSpan.Zero)
        {
            throw new InvalidOperationException($"{section}:ClaimLease must be longer than zero.");
        }

        if (ClaimLease < PollInterval + PollInterval)
        {
            throw new InvalidOperationException($"{section}:ClaimLease must be at least twice {section}:PollInterval, so the owner of a table keeps its claim between two rounds.");
        }

        if (BatchSize < 1 || BatchSize > MaxBatchSize)
        {
            throw new InvalidOperationException($"{section}:BatchSize must be from 1 to {MaxBatchSize}.");
        }

        if (MaxAttempts < 1)
        {
            throw new InvalidOperationException($"{section}:MaxAttempts must be at least 1.");
        }

        if (RetryDelay <= TimeSpan.Zero)
        {
            throw new InvalidOperationException($"{section}:RetryDelay must be longer than zero.");
        }

        if (MaxRetryDelay < RetryDelay)
        {
            throw new InvalidOperationException($"{section}:MaxRetryDelay must be at least {section}:RetryDelay.");
        }
    }
}

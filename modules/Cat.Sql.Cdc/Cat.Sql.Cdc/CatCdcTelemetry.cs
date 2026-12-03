using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using Cat.Sql.Cdc.Abstractions;

namespace Cat.Sql.Cdc;

/// <summary>
/// The meter of the module. Add <see cref="SourceName"/> to your OpenTelemetry setup to collect the metrics.
/// </summary>
public static class CatSqlCdcTelemetry
{
    /// <summary>
    /// The name of the meter.
    /// </summary>
    public const string SourceName = "Cat.Sql.Cdc";

    /// <summary>
    /// The name of the counter of the changes handed to the sink, with the tags <c>table</c> and <c>operation</c>.
    /// </summary>
    public const string ChangesName = "cat.sql.cdc.changes";

    /// <summary>
    /// The name of the counter of the errors, with the tags <c>table</c> and <c>kind</c>.
    /// </summary>
    public const string ErrorsName = "cat.sql.cdc.errors";

    /// <summary>
    /// The name of the gauge of the lag in seconds, with the tag <c>table</c>.
    /// </summary>
    public const string LagName = "cat.sql.cdc.lag";

    private static readonly Meter Meter = new(SourceName);

    // The commit time of the oldest change that is not sent yet, per table this instance owns. Null means caught up.
    private static readonly ConcurrentDictionary<string, DateTimeOffset?> Pending = new();

    private static readonly Counter<long> Changes = Meter.CreateCounter<long>(
        ChangesName, description: "The number of changes handed to the sink, by table and operation.");

    private static readonly Counter<long> Errors = Meter.CreateCounter<long>(
        ErrorsName, description: "The number of errors, by table and kind. The kind change is a change that failed, skipped is a change that was skipped and lost, gap means changes may be lost, and poll is any other failed round.");

    // Kept in a field, so the gauge lives as long as the meter.
    // ReSharper disable once UnusedMember.Local
    private static readonly ObservableGauge<double> Lag =Meter.CreateObservableGauge(
        LagName, () => Measure(DateTimeOffset.UtcNow), unit: "s",
        description: "How far the reader is behind, by table: the age of the oldest change that is not sent yet. Zero when the reader has caught up. Only the instance that owns the table reports it.");

    internal static void RecordChange(string table, CatChangeOperation operation)
    {
        Changes.Add(1, new KeyValuePair<string, object?>("table", table), new KeyValuePair<string, object?>("operation", operation.ToString()));
    }

    internal static void RecordError(string table, string kind)
    {
        Errors.Add(1, new KeyValuePair<string, object?>("table", table), new KeyValuePair<string, object?>("kind", kind));
    }

    internal static void SetPending(string table, DateTimeOffset transactionTime) => Pending[table] = transactionTime;

    internal static void SetCaughtUp(string table) => Pending[table] = null;

    internal static void Forget(string table) => Pending.TryRemove(table, out _);

    /// <summary>
    /// The lag of every table this instance owns, at <paramref name="now"/>. A change with a commit time in the future, because the clocks differ, counts as zero.
    /// </summary>
    internal static IEnumerable<Measurement<double>> Measure(DateTimeOffset now)
    {
        return Pending
            .Select(pair => new Measurement<double>(
                pair.Value.HasValue ? Math.Max(0, (now - pair.Value.Value).TotalSeconds) : 0,
                new KeyValuePair<string, object?>("table", pair.Key)))
            .ToList();
    }
}

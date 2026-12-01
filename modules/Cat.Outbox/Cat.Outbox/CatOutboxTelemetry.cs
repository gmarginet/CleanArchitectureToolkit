using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Threading;

namespace Cat.Outbox;

/// <summary>
/// The metrics of the outbox sender.
/// </summary>
public static class CatOutboxTelemetry
{
    /// <summary>
    /// The name of the meter. Add it to your OpenTelemetry setup to count the sent and failed messages.
    /// </summary>
    public const string SourceName = "Cat.Outbox";

    /// <summary>
    /// The status of a message that the transport accepted.
    /// </summary>
    public const string StatusSent = "sent";

    /// <summary>
    /// The status of a failed try that the sender tries again later.
    /// </summary>
    public const string StatusRetried = "retried";

    /// <summary>
    /// The status of a message that the sender marked as failed. Alert on it.
    /// </summary>
    public const string StatusFailed = "failed";

    /// <summary>
    /// The name of the gauge with the seconds since the last round of the sender that ended without an exception.
    /// It grows when every round fails or a send hangs. Alert when it passes a few times the poll interval.
    /// </summary>
    public const string RoundAgeName = "cat.outbox.round.age";

    private static readonly Meter Meter = new Meter(SourceName);

    private static readonly Counter<long> Messages = Meter.CreateCounter<long>(
        "cat.outbox.messages", description: "The number of messages the outbox sender handled, by entity and status.");

    private static TimeProvider? _clock;
    private static long _lastRoundEndedTicks;

    // Kept in a field, so the gauge lives as long as the meter.
    private static readonly ObservableGauge<double> RoundAge = Meter.CreateObservableGauge(
        RoundAgeName, ObserveRoundAge, unit: "s",
        description: "The seconds since the last round of the outbox sender that ended without an exception.");

    internal static void RecordRoundEnded(TimeProvider clock)
    {
        _clock = clock;
        Interlocked.Exchange(ref _lastRoundEndedTicks, clock.GetUtcNow().UtcTicks);
    }

    private static IEnumerable<Measurement<double>> ObserveRoundAge()
    {
        // No sender runs in this process, so there is nothing to measure.
        if (_clock is not { } clock)
        {
            return [];
        }

        var age = TimeSpan.FromTicks(clock.GetUtcNow().UtcTicks - Interlocked.Read(ref _lastRoundEndedTicks));
        return [new Measurement<double>(age.TotalSeconds)];
    }

    internal static void RecordMessage(string entityName, string status)
    {
        Messages.Add(1, new KeyValuePair<string, object?>("entity", entityName),
            new KeyValuePair<string, object?>("status", status));
    }
}

using System.Collections.Generic;
using System.Diagnostics.Metrics;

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

    private static readonly Meter Meter = new Meter(SourceName);

    private static readonly Counter<long> Messages = Meter.CreateCounter<long>(
        "cat.outbox.messages", description: "The number of messages the outbox sender handled, by entity and status.");

    internal static void RecordMessage(string entityName, string status)
    {
        Messages.Add(1, new KeyValuePair<string, object?>("entity", entityName),
            new KeyValuePair<string, object?>("status", status));
    }
}

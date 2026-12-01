using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using Cat.EventProcessor.Abstractions;

namespace Cat.EventProcessor;

/// <summary>
/// The trace source and the meter of the event processor.
/// </summary>
public static class CatEventProcessorTelemetry
{
    /// <summary>
    /// The name of the trace source and the meter. Add it to your OpenTelemetry setup, for traces and for metrics,
    /// to see the handling of a message as a span in the trace of the service that sent it, and the counts per settlement.
    /// </summary>
    public const string SourceName = "Cat.EventProcessor";

    /// <summary>
    /// The name of the counter of the handled messages, tagged with <c>type</c> and <c>settlement</c>.
    /// </summary>
    public const string MessagesName = "cat.event_processor.messages";

    /// <summary>
    /// The name of the histogram of the handling time in seconds, tagged with <c>type</c> and <c>settlement</c>.
    /// </summary>
    public const string DurationName = "cat.event_processor.duration";

    /// <summary>
    /// The tag of the span that holds the settlement of the message: <c>Complete</c>, <c>Abandon</c> or <c>DeadLetter</c>.
    /// </summary>
    public const string SettlementTag = "cat.event_processor.settlement";

    private static readonly Meter Meter = new Meter(SourceName);

    private static readonly Counter<long> Messages = Meter.CreateCounter<long>(
        MessagesName, description: "The number of handled messages, by message type and settlement.");

    private static readonly Histogram<double> Duration = Meter.CreateHistogram<double>(
        DurationName, unit: "s", description: "How long the handling of a message took, by message type and settlement.");

    /// <summary>
    /// Records the settlement of a message on the meter and on the span of the handling.
    /// The message type is the <see cref="CatReceiveRegistration.ConfigurationName"/>. The reason is no tag, because its error codes
    /// would make too many series. A settlement other than <c>Complete</c> gives the span the error status.
    /// </summary>
    internal static void Record(string messageTypeName, CatSettlementResult result, long startTimestamp, Activity? activity)
    {
        var seconds = (Stopwatch.GetTimestamp() - startTimestamp) / (double)Stopwatch.Frequency;
        var settlement = result.Settlement.ToString();
        var typeTag = new KeyValuePair<string, object?>("type", messageTypeName);
        var settlementTag = new KeyValuePair<string, object?>("settlement", settlement);
        Messages.Add(1, typeTag, settlementTag);
        Duration.Record(seconds, typeTag, settlementTag);

        if (activity == null)
        {
            return;
        }

        activity.SetTag(SettlementTag, settlement);
        if (result.Settlement != CatSettlement.Complete)
        {
            activity.SetStatus(ActivityStatusCode.Error, result.Reason);
        }
    }

    /// <summary>
    /// The property of a message that holds the W3C <c>traceparent</c> of the code that sent it.
    /// </summary>
    public const string DiagnosticIdProperty = "Diagnostic-Id";

    private static readonly ActivitySource ActivitySource = new ActivitySource(SourceName);

    /// <summary>
    /// Starts the activity of the handling of a message, with the activity of the sender as its parent.
    /// Returns null when nobody listens to the source, or when the current activity already belongs to the trace of the sender,
    /// for example because the SDK of the broker started it.
    /// </summary>
    internal static Activity? StartReceive(string messageTypeName, CatIncomingMessage message)
    {
        var parent = default(ActivityContext);
        var hasParent = message.Properties.TryGetValue(DiagnosticIdProperty, out var diagnosticId)
            && ActivityContext.TryParse(diagnosticId, null, out parent);

        if (hasParent && Activity.Current != null && Activity.Current.TraceId == parent.TraceId)
        {
            return null;
        }

        var name = "Cat.EventProcessor.Receive " + messageTypeName;
        var activity = hasParent
            ? ActivitySource.StartActivity(name, ActivityKind.Consumer, parent)
            : ActivitySource.StartActivity(name, ActivityKind.Consumer);
        activity?.SetTag("messaging.message.id", message.MessageId);
        return activity;
    }
}

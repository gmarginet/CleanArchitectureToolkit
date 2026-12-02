using System.Diagnostics.Metrics;

namespace Cat.Inbox.AspNetCore;

/// <summary>
/// The meter of the endpoint filter of the inbox.
/// </summary>
public static class CatInboxTelemetry
{
    /// <summary>
    /// The name of the meter. Add it to your OpenTelemetry setup to count the repeated calls of an endpoint with <c>WithCatInbox</c>.
    /// </summary>
    public const string SourceName = "Cat.Inbox";

    /// <summary>
    /// The name of the counter of the repeated calls, tagged with <c>route</c> and <c>outcome</c>.
    /// A call that the inbox did not see before is not counted.
    /// </summary>
    public const string RepeatsName = "cat.inbox.repeats";

    /// <summary>
    /// The outcome of a call that was handled before. The filter skips it and answers the repeat status.
    /// </summary>
    public const string OutcomeSkipped = "skipped";

    /// <summary>
    /// The outcome of a call that another copy handles right now. The filter answers <c>409 Conflict</c>.
    /// </summary>
    public const string OutcomeBusy = "busy";

    /// <summary>
    /// The outcome of a call whose handling failed before and released its claim. This copy retries the work.
    /// </summary>
    public const string OutcomeRetried = "retried";

    /// <summary>
    /// The outcome of a call whose claim ran out, such as after a crash. This copy takes the claim over and runs the work again.
    /// </summary>
    public const string OutcomeTakenOver = "taken_over";

    private static readonly Meter Meter = new Meter(SourceName);

    private static readonly Counter<long> Repeats = Meter.CreateCounter<long>(
        RepeatsName, description: "The number of repeated calls of an endpoint with the inbox, by route and outcome.");

    internal static void RecordRepeat(string route, string outcome) =>
        Repeats.Add(1, new KeyValuePair<string, object?>("route", route), new KeyValuePair<string, object?>("outcome", outcome));
}

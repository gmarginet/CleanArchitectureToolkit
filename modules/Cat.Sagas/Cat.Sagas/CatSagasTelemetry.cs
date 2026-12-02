using System.Collections.Generic;
using System.Diagnostics.Metrics;

namespace Cat.Sagas;

/// <summary>
/// The metrics of the sagas. <c>AddCatTelemetry</c> of <c>Cat.Telemetry</c> exports them.
/// Alert when the failed instances or the refused answers go up, and look for the stuck ones with <c>GetWaitingAsync</c>.
/// </summary>
public static class CatSagasTelemetry
{
    /// <summary>
    /// The name of the meter.
    /// </summary>
    public const string SourceName = "Cat.Sagas";

    /// <summary>
    /// The name of the counter of the instances, tagged with <c>saga</c> and <c>status</c>.
    /// </summary>
    public const string InstancesName = "cat.sagas.instances";

    /// <summary>
    /// The status of an instance that the runner started.
    /// </summary>
    public const string StatusStarted = "started";

    /// <summary>
    /// The status of an instance that ran to its end.
    /// </summary>
    public const string StatusCompleted = "completed";

    /// <summary>
    /// The status of an instance that ended with errors. Alert on it.
    /// </summary>
    public const string StatusFailed = "failed";

    /// <summary>
    /// The name of the counter of the answers that reached the dispatcher, tagged with <c>outcome</c>.
    /// </summary>
    public const string AnswersName = "cat.sagas.answers";

    /// <summary>
    /// The outcome of an answer that resumed its wait.
    /// </summary>
    public const string OutcomeResumed = "resumed";

    /// <summary>
    /// The outcome of an answer that the saga did not take: no wait or instance has its id, its wait is closed, or it fits no open wait.
    /// </summary>
    public const string OutcomeRefused = "refused";

    /// <summary>
    /// The outcome of an answer that came after its saga completed or failed. A repeated delivery of the last answer lands here too.
    /// </summary>
    public const string OutcomeLate = "late";

    private static readonly Meter Meter = new Meter(SourceName);

    private static readonly Counter<long> Instances = Meter.CreateCounter<long>(
        InstancesName, description: "The number of saga instances that started, completed or failed, by saga and status.");

    private static readonly Counter<long> Answers = Meter.CreateCounter<long>(
        AnswersName, description: "The number of answers that reached the saga dispatcher, by outcome.");

    internal static void RecordInstance(string saga, string status)
    {
        Instances.Add(1, new KeyValuePair<string, object?>("saga", saga), new KeyValuePair<string, object?>("status", status));
    }

    internal static void RecordAnswer(string outcome)
    {
        Answers.Add(1, new KeyValuePair<string, object?>("outcome", outcome));
    }
}

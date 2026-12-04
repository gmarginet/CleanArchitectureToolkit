using System;
using System.Collections.Concurrent;
using System.Linq;

namespace Cat.Sql.Cdc;

/// <summary>
/// What the readers report: which table stopped for good, and which one is failing.
/// A failing table is stuck when a change reached <see cref="CatCdcSettings.MaxAttempts"/>. Before that, the last poll only failed.
/// The health check reads it.
/// </summary>
internal sealed class CatCdcStatus
{
    private readonly ConcurrentDictionary<string, string> _stopped = new();
    private readonly ConcurrentDictionary<string, (string Reason, bool Unhealthy)> _failing = new();

    public int Stopped => _stopped.Count;

    public string StoppedDescription => string.Join(" ", _stopped.Select(pair => $"{pair.Key}: {pair.Value}"));

    public int Failing => _failing.Count;

    public int Stuck => _failing.Count(pair => pair.Value.Unhealthy);

    public string FailingDescription => string.Join(" ", _failing.Select(pair => $"{pair.Key}: {pair.Value.Reason}"));

    public string StuckDescription => string.Join(" ", _failing.Where(pair => pair.Value.Unhealthy).Select(pair => $"{pair.Key}: {pair.Value.Reason}"));

    public void Stop(string table, string reason) => _stopped[table] = reason;

    public void Fail(string table, Exception exception, bool unhealthy = false) => _failing[table] = (exception.Message, unhealthy);

    public void Succeed(string table) => _failing.TryRemove(table, out _);
}

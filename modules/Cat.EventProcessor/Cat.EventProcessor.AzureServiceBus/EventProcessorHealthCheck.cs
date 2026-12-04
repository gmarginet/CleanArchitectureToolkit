using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Cat.EventProcessor.AzureServiceBus;

/// <summary>
/// Health check of the listeners. It fails when a listener has stopped, or when a queue or subscription is missing
/// or the service lacks the right to read it. A failure gives the failure status of the registration, <c>Degraded</c> by default.
/// The SDK keeps such a listener running and reports the error again on every retry,
/// so the check keeps failing while the problem lasts and turns healthy by itself after the fix.
/// It is always <c>Degraded</c> for a minute after any other error, because the Azure SDK restarts the connection by itself.
/// Do not use it for liveness: a restart does not bring back a missing queue or subscription.
/// </summary>
internal sealed class EventProcessorHealthCheck : IHealthCheck
{
    private static readonly TimeSpan DegradedWindow = TimeSpan.FromMinutes(1);

    private readonly ListenerStatus _status;

    /// <summary>
    /// Creates the health check.
    /// </summary>
    /// <param name="status">The state of the listeners.</param>
    public EventProcessorHealthCheck(ListenerStatus status)
    {
        _status = status;
    }

    /// <inheritdoc />
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var stopped = _status.StoppedCount;
        if (stopped > 0)
        {
            return Task.FromResult(Failure(context, $"{stopped} of {_status.Count} listeners are not processing messages."));
        }

        var failing = _status.FailingEntities;
        if (failing.Count > 0)
        {
            return Task.FromResult(Failure(context,
                $"The listener cannot read {string.Join(", ", failing)}: the queue or subscription is missing, or the service lacks the right to read it."));
        }

        if (_status.LastError is { } lastError && _status.Clock() - lastError < DegradedWindow)
        {
            return Task.FromResult(HealthCheckResult.Degraded("A listener reported an error in the last minute."));
        }

        return Task.FromResult(HealthCheckResult.Healthy($"{_status.Count} listeners are processing messages."));
    }

    /// <summary>Gives a real failure the status of the registration.</summary>
    private static HealthCheckResult Failure(HealthCheckContext context, string description)
    {
        return new HealthCheckResult(context.Registration.FailureStatus, description);
    }
}

using Azure.Messaging.ServiceBus;

namespace Cat.EventProcessor.AzureServiceBus;

/// <summary>
/// Tracks the state of the listeners, for the health check.
/// </summary>
internal sealed class ListenerStatus
{
    /// <summary>
    /// How long a fatal error of an entity keeps the check unhealthy. The SDK reports the error again on every retry,
    /// about every 7 seconds on the emulator, so a lasting problem stays unhealthy and a fixed one turns healthy by itself.
    /// </summary>
    internal static readonly TimeSpan FatalWindow = TimeSpan.FromMinutes(5);

    private readonly object _lock = new();
    private readonly List<Func<bool>> _isRunning = new();
    private readonly Dictionary<string, DateTimeOffset> _fatalErrors = new(StringComparer.OrdinalIgnoreCase);
    private DateTimeOffset? _lastError;

    /// <summary>
    /// The clock, which a test can replace.
    /// </summary>
    internal Func<DateTimeOffset> Clock { get; set; } = () => DateTimeOffset.UtcNow;

    /// <summary>
    /// Adds a listener to watch.
    /// </summary>
    /// <param name="isRunning">Tells whether the listener is processing messages.</param>
    public void Add(Func<bool> isRunning)
    {
        lock (_lock)
        {
            _isRunning.Add(isRunning);
        }
    }

    /// <summary>
    /// Records an error that a listener reported. A missing queue or subscription, or a missing right to read it, is fatal for its entity.
    /// </summary>
    /// <param name="entityPath">The queue or subscription of the error.</param>
    /// <param name="exception">The error.</param>
    public void ReportError(string? entityPath, Exception exception)
    {
        var now = Clock();
        lock (_lock)
        {
            _lastError = now;
            if (IsFatal(exception))
            {
                _fatalErrors[entityPath ?? string.Empty] = now;
            }
        }
    }

    /// <summary>
    /// Tells whether an error means that the listener cannot read its entity at all, so a retry does not help until someone fixes it.
    /// </summary>
    internal static bool IsFatal(Exception exception) =>
        exception is UnauthorizedAccessException ||
        exception is ServiceBusException { Reason: ServiceBusFailureReason.MessagingEntityNotFound };

    /// <summary>
    /// The number of listeners.
    /// </summary>
    public int Count
    {
        get
        {
            lock (_lock)
            {
                return _isRunning.Count;
            }
        }
    }

    /// <summary>
    /// The number of listeners that are not processing.
    /// </summary>
    public int StoppedCount
    {
        get
        {
            lock (_lock)
            {
                return _isRunning.Count(isRunning => !isRunning());
            }
        }
    }

    /// <summary>
    /// The entities with a fatal error in the last <see cref="FatalWindow"/>.
    /// </summary>
    public IReadOnlyList<string> FailingEntities
    {
        get
        {
            var now = Clock();
            lock (_lock)
            {
                return _fatalErrors.Where(pair => now - pair.Value < FatalWindow).Select(pair => pair.Key).OrderBy(key => key).ToList();
            }
        }
    }

    /// <summary>
    /// When the last error was reported, if any.
    /// </summary>
    public DateTimeOffset? LastError
    {
        get
        {
            lock (_lock)
            {
                return _lastError;
            }
        }
    }
}

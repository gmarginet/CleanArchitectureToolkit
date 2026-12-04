using System;
using System.Threading;

namespace Cat.Inbox.Abstractions;

/// <summary>
/// Holds the mark of the inbox back while work that saves more than once runs, such as a workflow of <c>Cat.FluentWorkflows</c>.
/// While a hold is open, a save doesn't carry the mark. The mark then goes out with a later save, such as the save of a saga instance,
/// or with the save of the receiver after the handling.
/// </summary>
/// <remarks>
/// Without an inbox the hold does nothing. Holds nest: the mark stays back until the outer hold is disposed.
/// </remarks>
public static class CatInboxHold
{
    private static readonly AsyncLocal<Hold?> Current = new AsyncLocal<Hold?>();

    /// <summary>
    /// True while a hold is open in the current flow.
    /// </summary>
    internal static bool IsOpen => Current.Value != null;

    /// <summary>
    /// Opens a hold. Dispose the result when the work that saves more than once is done.
    /// </summary>
    /// <returns>Closes the hold when disposed.</returns>
    public static IDisposable Open()
    {
        var hold = new Hold(Current.Value);
        Current.Value = hold;
        return hold;
    }

    private sealed class Hold : IDisposable
    {
        private readonly Hold? _previous;
        private bool _disposed;

        public Hold(Hold? previous)
        {
            _previous = previous;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            Current.Value = _previous;
        }
    }
}

using System;
using System.Threading;

namespace Cat.Inbox.Abstractions;

/// <summary>
/// Opens the handling of one message or call, so the mark of the inbox can follow the work into every scope that the handling opens.
/// The receiver of <c>Cat.EventProcessor</c> and the endpoint filter of <c>Cat.Inbox.AspNetCore</c> open it. A handler doesn't need it.
/// </summary>
/// <remarks>
/// <para>
/// Open it in the method that runs the handler, before the claim, and dispose it after the handling.
/// A value that an <c>async</c> method sets in an <see cref="AsyncLocal{T}"/> is gone when that method returns, so the scope must be opened
/// by the method that also awaits the handler.
/// </para>
/// <para>
/// <see cref="ICatInboxStore.MarkHandled"/> of a store that supports it fills the open scope. The first save of the work then carries the mark,
/// also in a scope and a context of its own, such as the one of a command. After the scope is disposed, no save carries the mark anymore.
/// </para>
/// </remarks>
public static class CatInboxHandling
{
    private static readonly AsyncLocal<Slot?> CurrentSlot = new AsyncLocal<Slot?>();

    /// <summary>
    /// The open handling of the current flow, or null when none is open.
    /// </summary>
    internal static Slot? Current
    {
        get
        {
            var slot = CurrentSlot.Value;
            return slot == null || slot.IsClosed ? null : slot;
        }
    }

    /// <summary>
    /// Opens the handling of one message or call. Dispose the result after the handling.
    /// </summary>
    /// <returns>Closes the handling when disposed.</returns>
    public static IDisposable Begin()
    {
        var previous = CurrentSlot.Value;
        var slot = new Slot();
        CurrentSlot.Value = slot;
        return new Scope(slot, previous);
    }

    /// <summary>
    /// The state of one handling. A store keeps its pending mark in it.
    /// </summary>
    internal sealed class Slot
    {
        private volatile bool _closed;

        /// <summary>
        /// The pending mark that the store set, or null.
        /// </summary>
        public object? Mark { get; set; }

        /// <summary>
        /// True after the handling ended. A task that the handler didn't await then sees no mark anymore.
        /// </summary>
        public bool IsClosed => _closed;

        public void Close() => _closed = true;
    }

    private sealed class Scope : IDisposable
    {
        private readonly Slot _slot;
        private readonly Slot? _previous;
        private bool _disposed;

        public Scope(Slot slot, Slot? previous)
        {
            _slot = slot;
            _previous = previous;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _slot.Close();
            CurrentSlot.Value = _previous;
        }
    }
}

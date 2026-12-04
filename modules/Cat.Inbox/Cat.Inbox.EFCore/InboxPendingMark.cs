using Cat.Inbox.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Cat.Inbox.EFCore;

/// <summary>
/// The mark of one handling that is not saved yet. The EF Core store puts it in the open <see cref="CatInboxHandling"/>,
/// and the interceptor adds it to the first save of the work. Every change goes through a lock, because a handler can run work in parallel.
/// </summary>
/// <remarks>
/// A transaction is known by the <c>TransactionId</c> of EF Core, never by the ADO.NET object. Npgsql reuses one transaction object per connection,
/// so the commit of a later transaction would look like the commit of an earlier one.
/// </remarks>
internal sealed class InboxPendingMark
{
    private readonly CatInboxHandling.Slot _slot;
    private InboxMarkState _state = InboxMarkState.Pending;

    // The context of the save that carries the mark, or of the transaction that holds it.
    private DbContext? _carrier;
    private Guid? _transactionId;

    public InboxPendingMark(CatInboxHandling.Slot slot, Type contextType, string messageId, string messageType, string? token)
    {
        _slot = slot;
        ContextType = contextType;
        MessageId = messageId;
        MessageType = messageType;
        Token = token;
    }

    /// <summary>
    /// The context type of the store. Only a save of this type carries the mark.
    /// </summary>
    public Type ContextType { get; }

    public string MessageId { get; }

    public string MessageType { get; }

    /// <summary>
    /// The token of the claim. The save of the mark only lands on a row that still carries it.
    /// </summary>
    public string? Token { get; }

    /// <summary>
    /// The mark of the open handling of the current flow, or null.
    /// </summary>
    public static InboxPendingMark? Current => CatInboxHandling.Current?.Mark as InboxPendingMark;

    /// <summary>
    /// What the mark is doing right now. A transaction that ended without a commit puts a carried mark back to pending.
    /// </summary>
    public InboxMarkState State
    {
        get
        {
            lock (this)
            {
                return Resolve();
            }
        }
    }

    /// <summary>
    /// Claims the right to carry the mark in this save. Only one save at a time can hold it.
    /// </summary>
    public bool TryStartCarry(DbContext context, Guid? transactionId)
    {
        lock (this)
        {
            if (Resolve() != InboxMarkState.Pending)
            {
                return false;
            }

            _state = InboxMarkState.InFlight;
            _carrier = context;
            _transactionId = transactionId;
            return true;
        }
    }

    /// <summary>
    /// True when this context carries the mark in the save that runs right now.
    /// </summary>
    public bool IsCarriedBy(DbContext context)
    {
        lock (this)
        {
            return _state == InboxMarkState.InFlight && ReferenceEquals(_carrier, context);
        }
    }

    /// <summary>
    /// The save of the carrier succeeded. Inside a transaction the mark only counts as saved after the commit.
    /// </summary>
    public void CarrySucceeded(DbContext context)
    {
        lock (this)
        {
            if (_state != InboxMarkState.InFlight || !ReferenceEquals(_carrier, context))
            {
                return;
            }

            if (_transactionId == null)
            {
                _carrier = null;
                _state = InboxMarkState.Saved;
            }
            else
            {
                // The context stays, so a later look can see whether its transaction is still the one that holds the mark.
                _state = InboxMarkState.AwaitingCommit;
            }
        }
    }

    /// <summary>
    /// The save of the carrier failed or was cancelled, so the database rolled the mark back.
    /// </summary>
    public void CarryFailed(DbContext context)
    {
        lock (this)
        {
            if (_state != InboxMarkState.InFlight || !ReferenceEquals(_carrier, context))
            {
                return;
            }

            BackToPending();
        }
    }

    /// <summary>
    /// A transaction committed. When it holds the mark, the mark is saved.
    /// </summary>
    public void Committed(Guid transactionId)
    {
        lock (this)
        {
            if (_state == InboxMarkState.AwaitingCommit && _transactionId == transactionId)
            {
                _carrier = null;
                _transactionId = null;
                _state = InboxMarkState.Saved;
            }
        }
    }

    /// <summary>
    /// A transaction rolled back. When it holds the mark, or would hold it, the mark goes back to pending.
    /// </summary>
    public void RolledBack(Guid transactionId)
    {
        lock (this)
        {
            if (_transactionId == transactionId && _state is InboxMarkState.AwaitingCommit or InboxMarkState.InFlight)
            {
                BackToPending();
            }
        }
    }

    /// <summary>
    /// True when the mark waits for the commit of this transaction.
    /// </summary>
    public bool AwaitsCommitOf(Guid? transactionId)
    {
        lock (this)
        {
            return transactionId != null && Resolve() == InboxMarkState.AwaitingCommit && _transactionId == transactionId;
        }
    }

    /// <summary>
    /// Ends the mark, so no later save carries it. The caller saves the mark itself when it was not saved.
    /// </summary>
    /// <returns>The state before the close.</returns>
    public InboxMarkState Close()
    {
        lock (this)
        {
            var state = Resolve();
            _state = InboxMarkState.Closed;
            _carrier = null;
            _transactionId = null;
            return state;
        }
    }

    private void BackToPending()
    {
        _carrier = null;
        _transactionId = null;
        _state = InboxMarkState.Pending;
    }

    private InboxMarkState Resolve()
    {
        if (_slot.IsClosed && _state != InboxMarkState.Closed)
        {
            _state = InboxMarkState.Closed;
        }

        // A dispose ends a transaction without a commit and raises no event. The transaction then is no longer the current one of its context.
        if (_state == InboxMarkState.AwaitingCommit && !IsStillOpen())
        {
            BackToPending();
        }

        return _state;
    }

    private bool IsStillOpen()
    {
        try
        {
            return _carrier?.Database.CurrentTransaction?.TransactionId == _transactionId;
        }
        catch (ObjectDisposedException)
        {
            // The scope of the carrier ended, and its transaction with it.
            return false;
        }
    }
}

/// <summary>
/// What a pending mark is doing.
/// </summary>
internal enum InboxMarkState
{
    /// <summary>No save carried it yet.</summary>
    Pending,

    /// <summary>A save carries it right now.</summary>
    InFlight,

    /// <summary>A save inside a transaction carried it, and the transaction didn't commit yet.</summary>
    AwaitingCommit,

    /// <summary>The mark is in the database.</summary>
    Saved,

    /// <summary>The handling ended, or the receiver took the mark back.</summary>
    Closed
}

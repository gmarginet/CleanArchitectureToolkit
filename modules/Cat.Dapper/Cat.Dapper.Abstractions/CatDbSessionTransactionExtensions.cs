using System;
using System.Data.Common;

namespace Cat.Dapper.Abstractions;

/// <summary>
/// Runs a <see cref="ICatDbSession"/> on a transaction that someone else started.
/// </summary>
public static class CatDbSessionTransactionExtensions
{
    /// <summary>
    /// Runs the session on the given transaction until the returned object is disposed.
    /// A write that the session did before this call is not part of the transaction.
    /// </summary>
    /// <param name="session">The session. It has to implement <see cref="ICatDbTransactionReceiver"/>.</param>
    /// <param name="transaction">A running transaction on an open connection. The caller commits or rolls it back.</param>
    /// <returns>Dispose it to release the transaction, before the transaction itself is disposed.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="session"/> or <paramref name="transaction"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the session does not implement <see cref="ICatDbTransactionReceiver"/>, or when a transaction is already running on it.
    /// </exception>
    public static IDisposable UseTransaction(this ICatDbSession session, DbTransaction transaction)
    {
        if (session is null) throw new ArgumentNullException(nameof(session));
        if (session is not ICatDbTransactionReceiver receiver)
        {
            throw new InvalidOperationException(
                $"The session {session.GetType().Name} cannot take over a transaction, because it does not implement {nameof(ICatDbTransactionReceiver)}.");
        }

        receiver.UseTransaction(transaction);
        return new Handover(receiver);
    }

    /// <summary>
    /// Releases the transaction of the session on dispose.
    /// </summary>
    private sealed class Handover : IDisposable
    {
        private ICatDbTransactionReceiver? _receiver;

        internal Handover(ICatDbTransactionReceiver receiver) => _receiver = receiver;

        // Once, so a second dispose never releases a later transaction.
        public void Dispose()
        {
            _receiver?.ReleaseTransaction();
            _receiver = null;
        }
    }
}

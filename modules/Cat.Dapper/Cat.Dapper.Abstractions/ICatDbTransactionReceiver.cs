using System.Data.Common;

namespace Cat.Dapper.Abstractions;

/// <summary>
/// A session that can run on a transaction that someone else started, such as the one of Entity Framework Core.
/// The session of <c>Cat.Dapper</c> implements it. Implement it on a session of your own to use it with the same helpers.
/// </summary>
public interface ICatDbTransactionReceiver
{
    /// <summary>
    /// Runs the session on the given transaction and its connection, until <see cref="ReleaseTransaction"/>.
    /// The session never commits, rolls back or disposes them, because they belong to the caller.
    /// </summary>
    /// <param name="transaction">A running transaction on an open connection.</param>
    /// <exception cref="System.ArgumentNullException">Thrown when <paramref name="transaction"/> is <c>null</c>.</exception>
    /// <exception cref="System.ArgumentException">Thrown when the transaction has no connection any more.</exception>
    /// <exception cref="System.InvalidOperationException">Thrown when a transaction is already running on the session.</exception>
    void UseTransaction(DbTransaction transaction);

    /// <summary>
    /// Lets go of the transaction of <see cref="UseTransaction"/>, so the session uses its own connection again.
    /// Does nothing when the session holds no such transaction.
    /// </summary>
    void ReleaseTransaction();
}

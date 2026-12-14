using System;
using System.Data;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Cat.Dapper.Abstractions;

namespace Cat.Dapper;

/// <summary>
/// The default <see cref="ICatDbSession"/>. It takes one connection from the factory, opens it on first use
/// and disposes it, and a transaction that was not committed, with the scope.
/// It can also run on the transaction of someone else, which it never disposes.
/// </summary>
public sealed class CatDbSession : ICatDbSession, ICatDbTransactionReceiver
{
    private readonly ICatDbConnectionFactory _connectionFactory;
    private DbConnection? _connection;
    private DbTransaction? _transaction;
    private DbTransaction? _borrowedTransaction;
    private DbConnection? _borrowedConnection;
    private bool _disposed;

    /// <summary>
    /// Creates the session.
    /// </summary>
    /// <param name="connectionFactory">Creates the connection of the session.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="connectionFactory"/> is <c>null</c>.</exception>
    public CatDbSession(ICatDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    /// <inheritdoc />
    public DbTransaction? Transaction => Running(_borrowedTransaction ?? _transaction);

    private static DbTransaction? Running(DbTransaction? transaction)
    {
        // A transaction that was committed or rolled back gives up its connection.
        if (transaction?.Connection == null) return null;

        // Npgsql keeps the connection of a transaction that is completed, and throws when it is asked for its isolation level.
        try
        {
            _ = transaction.IsolationLevel;
        }
        catch (InvalidOperationException)
        {
            return null;
        }

        return transaction;
    }

    /// <inheritdoc />
    public async Task<DbConnection> GetConnectionAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (_borrowedConnection != null)
        {
            return _borrowedConnection;
        }

        _connection ??= _connectionFactory.CreateConnection();
        if (_connection.State == ConnectionState.Closed)
        {
            await _connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        }

        return _connection;
    }

    /// <inheritdoc />
    public async Task<DbTransaction> BeginTransactionAsync(IsolationLevel isolationLevel = IsolationLevel.Unspecified, CancellationToken cancellationToken = default)
    {
        // A borrowed transaction blocks a new one also after its commit, because the connection is still the one of the caller.
        if (_borrowedTransaction != null || Transaction != null)
        {
            throw new InvalidOperationException("A transaction is already running on this session. Commit or roll it back first.");
        }

        var connection = await GetConnectionAsync(cancellationToken).ConfigureAwait(false);
        _transaction?.Dispose();
        _transaction = connection.BeginTransaction(isolationLevel);
        return _transaction;
    }

    // Explicit, so a call on this type reaches the extension, which returns the object that releases the transaction.
    /// <inheritdoc />
    void ICatDbTransactionReceiver.UseTransaction(DbTransaction transaction)
    {
        ThrowIfDisposed();
        if (transaction is null) throw new ArgumentNullException(nameof(transaction));

        if (_borrowedTransaction != null || Transaction != null)
        {
            throw new InvalidOperationException("A transaction is already running on this session. Commit or roll it back first.");
        }

        var connection = transaction.Connection
            ?? throw new ArgumentException("The transaction has no connection. It is committed, rolled back or disposed.", nameof(transaction));

        _transaction?.Dispose();
        _transaction = null;

        // The own connection goes back to the pool while the session runs on the other one. It opens again on the next use.
        if (!ReferenceEquals(_connection, connection))
        {
            _connection?.Close();
        }

        _borrowedTransaction = transaction;
        _borrowedConnection = connection;
    }

    /// <inheritdoc />
    void ICatDbTransactionReceiver.ReleaseTransaction() => ReleaseBorrowed();

    private void ReleaseBorrowed()
    {
        _borrowedTransaction = null;
        _borrowedConnection = null;
    }

    /// <summary>
    /// Disposes the transaction, which rolls it back when it is not committed, and then the connection.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        ReleaseBorrowed();
        _transaction?.Dispose();
        _transaction = null;
        _connection?.Dispose();
        _connection = null;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(CatDbSession));
        }
    }
}

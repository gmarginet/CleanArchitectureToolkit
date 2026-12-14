using System.Data;
using Cat.Dapper.Abstractions;
using Cat.Responses.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Cat.Dapper.EFCore;

/// <summary>
/// Runs the work of a Dapper handler and the rows of a <see cref="DbContext"/> in one transaction.
/// </summary>
public static class CatDbContextSessionExtensions
{
    /// <summary>
    /// Starts a transaction on the context, runs the work on the session inside it, saves the context and commits,
    /// when the response of the work succeeded. A failed response and an exception roll everything back.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Pass the context that holds the outbox and the inbox tables, so a sent message and the mark of the inbox commit with the work.
    /// </para>
    /// <para>
    /// The whole call runs inside the execution strategy of the context, so it works with and without retries. A retry runs
    /// the work again, so the work has to be safe to run twice. A connection that drops during a commit can also run it twice.
    /// </para>
    /// <para>
    /// The context may not track anything yet, because a retry clears it. Load entities inside the work, or without tracking.
    /// </para>
    /// </remarks>
    /// <typeparam name="TResponse">The response of the work.</typeparam>
    /// <param name="context">The context to save and to start the transaction on.</param>
    /// <param name="session">The session that the work runs on. It has to implement <see cref="ICatDbTransactionReceiver"/>.</param>
    /// <param name="work">The work. It gets the token to pass on.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <param name="isolationLevel">The isolation level of the transaction. The default is the default of the database.</param>
    /// <returns>The response of the work.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="context"/>, <paramref name="session"/> or <paramref name="work"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the session cannot take over a transaction, when a transaction is already running on the context or the session,
    /// or when the context already tracks something.
    /// </exception>
    public static Task<TResponse> ExecuteWithSessionAsync<TResponse>(
        this DbContext context,
        ICatDbSession session,
        Func<CancellationToken, Task<TResponse>> work,
        CancellationToken cancellationToken = default,
        IsolationLevel isolationLevel = IsolationLevel.Unspecified)
        where TResponse : ICatResponse
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(work);
        ThrowWhenNotReady(context, session);

        var strategy = context.Database.CreateExecutionStrategy();
        return strategy.ExecuteAsync(token => RunOnceAsync(context, session, work, isolationLevel, token), cancellationToken);
    }

    // Checked before the first try, so a mistake of the developer is not retried.
    private static void ThrowWhenNotReady(DbContext context, ICatDbSession session)
    {
        if (session is not ICatDbTransactionReceiver)
        {
            throw new InvalidOperationException(
                $"The session {session.GetType().Name} cannot take over a transaction, because it does not implement {nameof(ICatDbTransactionReceiver)}.");
        }

        if (context.Database.CurrentTransaction != null || session.Transaction != null)
        {
            throw new InvalidOperationException(
                "A transaction is already running on the context or on the session. ExecuteWithSessionAsync starts its own.");
        }

        var tracked = context.ChangeTracker.Entries().Select(entry => entry.Metadata.DisplayName()).Distinct().ToList();
        if (tracked.Count > 0)
        {
            throw new InvalidOperationException(
                $"The context already tracks {string.Join(", ", tracked)}. A retry clears the context, so load entities inside the work, " +
                "or without tracking. Behind the inbox filter, send a command, which gets a context of its own.");
        }
    }

    private static async Task<TResponse> RunOnceAsync<TResponse>(
        DbContext context,
        ICatDbSession session,
        Func<CancellationToken, Task<TResponse>> work,
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken)
        where TResponse : ICatResponse
    {
        // A try before this one can have left rows behind that never reached the database.
        context.ChangeTracker.Clear();
        var committed = false;
        try
        {
            // A dispose without a commit rolls the transaction back.
            await using var transaction = await context.Database.BeginTransactionAsync(isolationLevel, cancellationToken).ConfigureAwait(false);
            TResponse response;
            using (session.UseTransaction(transaction.GetDbTransaction()))
            {
                response = await work(cancellationToken).ConfigureAwait(false);
                if (response.IsSucceeded)
                {
                    await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                }
            }

            if (response.IsSucceeded)
            {
                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
                committed = true;
            }
            else
            {
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            }

            return response;
        }
        finally
        {
            // Nothing of work that rolled back may reach the database with a later save.
            if (!committed)
            {
                context.ChangeTracker.Clear();
            }
        }
    }
}

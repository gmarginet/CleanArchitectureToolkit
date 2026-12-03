using System.Threading;
using System.Threading.Tasks;

namespace Cat.Sql.Cdc.Abstractions;

/// <summary>
/// Receives the changes the reader found. Implement it to send a change anywhere. <c>Cat.Sql.Cdc.Messaging</c> has one that sends through <c>Cat.Messaging</c>.
/// The module delivers at least once. After a crash the same change can arrive again, so the sink or the receiver must cope with a repeat.
/// </summary>
/// <remarks>
/// The module registers one sink and calls it from one loop per table. <see cref="SendAsync"/> runs at the same time for different tables,
/// and one call at a time, in order, within one table. So the sink must be thread safe, for example when it keeps a list or a connection.
/// </remarks>
public interface ICatChangeSink
{
    /// <summary>
    /// Sends one change. When it throws, the module does not move its position and tries the same change again, after a wait that grows.
    /// </summary>
    /// <param name="change">The row change.</param>
    /// <param name="message">What the registration of the table made of the change. It is the change itself when the table has no mapping.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>A task that ends when the change is handed over.</returns>
    Task SendAsync(CatChange change, object message, CancellationToken cancellationToken = default);
}

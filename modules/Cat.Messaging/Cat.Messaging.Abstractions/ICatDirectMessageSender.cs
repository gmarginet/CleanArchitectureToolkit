using System.Threading;
using System.Threading.Tasks;

namespace Cat.Messaging.Abstractions;

/// <summary>
/// Sends a message straight to the <see cref="ICatMessageTransport"/>. It never goes through the <see cref="ICatOutgoingMessageSink"/>,
/// so the outbox never stores it, also when the outbox is on.
/// </summary>
/// <remarks>
/// Use it only for work that has its own way to repeat a failed send, such as a reader with a saved position.
/// The message is sent when the call returns, or the call throws. Nothing saves it for later.
/// A handler that changes data uses <see cref="ICatMessageSender"/>, so the message is stored together with the change when the outbox is on.
/// </remarks>
public interface ICatDirectMessageSender
{
    /// <summary>
    /// Publishes an event to its topic, now.
    /// </summary>
    /// <param name="message">The event to publish.</param>
    /// <param name="tokenSubject">
    /// Whose token the message carries. Null sends it without a token and does not ask the <see cref="ICatTokenProvider"/>.
    /// <see cref="CatTokenSubject.System"/> needs a provider that gives a token for the system, or the call throws.
    /// </param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>A task that completes when the broker accepted the event.</returns>
    public Task PublishAsync(ICatEventMessage message, CatTokenSubject? tokenSubject = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a command message to its queue, now.
    /// </summary>
    /// <param name="message">The command message to send.</param>
    /// <param name="tokenSubject">
    /// Whose token the message carries. Null sends it without a token and does not ask the <see cref="ICatTokenProvider"/>.
    /// <see cref="CatTokenSubject.System"/> needs a provider that gives a token for the system, or the call throws.
    /// </param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>A task that completes when the broker accepted the message.</returns>
    public Task SendAsync(ICatCommandMessage message, CatTokenSubject? tokenSubject = null, CancellationToken cancellationToken = default);
}

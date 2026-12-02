using System;
using System.Threading;
using System.Threading.Tasks;
using Cat.Responses.Abstractions;

namespace Cat.Sagas.Abstractions;

/// <summary>
/// Gives an answer to a waiting saga. It finds the instance, resumes the workflow at the wait step and saves the result.
/// The handler that <c>AddCatSagaAnswer</c> registers calls it for you.
/// </summary>
public interface ICatSagaDispatcher
{
    /// <summary>
    /// Resumes the instance with the answer, at the wait that the correlation id names.
    /// </summary>
    /// <param name="correlationId">
    /// The id of the wait, which the request carried and the answer copied. An id of an instance still works, for an answer
    /// to a request that was sent before the waits had their own id. The answer then finds its wait by its type.
    /// </param>
    /// <param name="answer">The answer for the wait step.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>
    /// A succeeded response when the answer was used. Also a succeeded response, with a warning in the log, when its wait is closed or the instance
    /// is not waiting any more, which makes a repeated or late answer harmless.
    /// A NotFound response when no wait or instance has that id, and a Conflict response when the answer does not fit the wait step or the workflow changed.
    /// </returns>
    /// <exception cref="CatSagaConcurrencyException">Another message changed the instance at the same time.</exception>
    Task<ICatResponse> ResumeAsync(Guid correlationId, object answer, CancellationToken cancellationToken = default);

    /// <summary>
    /// Times out one wait of the instance. The workflow resumes at the wait step with <c>TimedOut</c> set and no answer.
    /// The handler for <c>CatSagaTimeout</c> calls it for you.
    /// </summary>
    /// <param name="correlationId">The id of the instance.</param>
    /// <param name="waitId">The id of the wait that timed out, see <see cref="CatSagaWait.WaitId"/>.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>
    /// A succeeded response when the wait timed out, and also when it no longer applies, such as an answer that came first.
    /// A NotFound response when there is no such instance.
    /// </returns>
    /// <exception cref="CatSagaConcurrencyException">Another message changed the instance at the same time.</exception>
    Task<ICatResponse> TimeoutAsync(Guid correlationId, Guid waitId, CancellationToken cancellationToken = default);
}

using System;
using System.Threading;
using System.Threading.Tasks;

namespace Cat.Sagas.Abstractions;

/// <summary>
/// Keeps the saga instances and the ids of their waits. A store must refuse an update when the instance changed since it was loaded.
/// <see cref="ICatSagaMaintenanceStore"/> holds the calls for the cleanup and for the support team.
/// </summary>
public interface ICatSagaStore
{
    /// <summary>
    /// Finds an instance.
    /// </summary>
    /// <param name="id">The id of the instance. The timeout message carries it as its correlation id.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The instance, or null when there is none.</returns>
    Task<CatSagaInstance?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds the instance that opened a wait. It also finds it when the wait is closed, as long as the instance exists,
    /// so the dispatcher can tell a repeated or late answer from an unknown one.
    /// </summary>
    /// <param name="waitId">The id of the wait, see <see cref="CatSagaWait.WaitId"/>. A request carries it as its correlation id, and the answer copies it.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The instance, or null when no instance opened that wait.</returns>
    Task<CatSagaInstance?> FindByWaitAsync(Guid waitId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves a new instance with <see cref="CatSagaInstance.Version"/> 1, and the ids of <see cref="CatSagaInstance.NewWaitIds"/> with it.
    /// </summary>
    /// <param name="instance">The instance to save.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>A task that completes when the instance is saved.</returns>
    Task AddAsync(CatSagaInstance instance, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the changes of an instance and raises <see cref="CatSagaInstance.Version"/> by one. It saves the ids of
    /// <see cref="CatSagaInstance.NewWaitIds"/> in the same save, and keeps the ids it saved before.
    /// </summary>
    /// <param name="instance">The instance to save. Its version is the version it had when it was loaded.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>A task that completes when the instance is saved.</returns>
    /// <exception cref="CatSagaConcurrencyException">The saved version is not the version of <paramref name="instance"/>.</exception>
    Task UpdateAsync(CatSagaInstance instance, CancellationToken cancellationToken = default);
}

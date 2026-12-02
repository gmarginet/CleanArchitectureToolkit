using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Cat.Sagas.Abstractions;

/// <summary>
/// The calls on the saga instances for a cleanup job and for the support team. It sits next to <see cref="ICatSagaStore"/>,
/// so a store of your own keeps working without it. Both stores of the module implement it.
/// </summary>
public interface ICatSagaMaintenanceStore
{
    /// <summary>
    /// Deletes the completed and failed instances that were last saved before the given time, the oldest first, in batches.
    /// The wait ids of a deleted instance go with it. An instance that waits is never deleted.
    /// It runs at once and does not wait for a <c>SaveChanges</c>. Call it from your own job.
    /// </summary>
    /// <param name="finishedBefore">The time limit. A time with any offset works, the store turns it into UTC.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The number of deleted instances.</returns>
    Task<int> DeleteFinishedOlderThanAsync(DateTimeOffset finishedBefore, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the instances that wait and were last saved before the given time, the oldest first. Use it to find a stuck saga,
    /// such as one whose request or answer got lost. Instances with the same time come in the order of their id, so the pages do not overlap.
    /// </summary>
    /// <param name="olderThan">The time limit. An instance that waits since before this time comes back. A time with any offset works.</param>
    /// <param name="maxCount">The maximum number of instances to get.</param>
    /// <param name="skip">The number of instances to skip, for the next page.</param>
    /// <param name="cancellationToken">Token to cancel the work.</param>
    /// <returns>The instances that wait, without their state.</returns>
    Task<IReadOnlyList<CatSagaWaitingItem>> GetWaitingAsync(DateTimeOffset olderThan, int maxCount, int skip = 0,
        CancellationToken cancellationToken = default);
}

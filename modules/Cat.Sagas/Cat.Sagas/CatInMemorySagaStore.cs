using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cat.Sagas.Abstractions;

namespace Cat.Sagas;

/// <summary>
/// An <see cref="ICatSagaStore"/> that keeps the instances in memory. Use it for tests and for trying a saga.
/// The instances are gone when the process stops, so it is no store for a real service. Register it as a singleton.
/// </summary>
public sealed class CatInMemorySagaStore : ICatSagaStore, ICatSagaMaintenanceStore
{
    private readonly ConcurrentDictionary<Guid, CatSagaInstance> _instances = new ConcurrentDictionary<Guid, CatSagaInstance>();
    private readonly ConcurrentDictionary<Guid, Guid> _waits = new ConcurrentDictionary<Guid, Guid>();

    /// <inheritdoc />
    public Task<CatSagaInstance?> FindAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_instances.TryGetValue(id, out var saved) ? Copy(saved) : null);
    }

    /// <inheritdoc />
    public Task<CatSagaInstance?> FindByWaitAsync(Guid waitId, CancellationToken cancellationToken = default)
    {
        return _waits.TryGetValue(waitId, out var instanceId) ? FindAsync(instanceId, cancellationToken) : Task.FromResult<CatSagaInstance?>(null);
    }

    /// <inheritdoc />
    public Task AddAsync(CatSagaInstance instance, CancellationToken cancellationToken = default)
    {
        var copy = Copy(instance);
        copy.Version = 1;

        if (!_instances.TryAdd(copy.Id, copy))
        {
            throw new CatSagaConcurrencyException(instance.Id);
        }

        AddWaits(instance);
        instance.Version = 1;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task UpdateAsync(CatSagaInstance instance, CancellationToken cancellationToken = default)
    {
        while (true)
        {
            if (!_instances.TryGetValue(instance.Id, out var saved) || saved.Version != instance.Version)
            {
                throw new CatSagaConcurrencyException(instance.Id);
            }

            var copy = Copy(instance);
            copy.Version = saved.Version + 1;

            if (_instances.TryUpdate(instance.Id, copy, saved))
            {
                AddWaits(instance);
                instance.Version = copy.Version;
                return Task.CompletedTask;
            }
        }
    }

    /// <inheritdoc />
    public Task<int> DeleteFinishedOlderThanAsync(DateTimeOffset finishedBefore, CancellationToken cancellationToken = default)
    {
        var deleted = 0;
        foreach (var saved in _instances.Values.Where(row => row.Status != CatSagaStatus.Waiting && row.UpdatedAt < finishedBefore).ToList())
        {
            if (!((ICollection<KeyValuePair<Guid, CatSagaInstance>>)_instances).Remove(new KeyValuePair<Guid, CatSagaInstance>(saved.Id, saved)))
            {
                continue;
            }

            deleted++;
            foreach (var wait in _waits.Where(pair => pair.Value == saved.Id).ToList())
            {
                _waits.TryRemove(wait.Key, out _);
            }
        }

        return Task.FromResult(deleted);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<CatSagaWaitingItem>> GetWaitingAsync(DateTimeOffset olderThan, int maxCount, int skip = 0,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CatSagaWaitingItem> items = _instances.Values
            .Where(row => row.Status == CatSagaStatus.Waiting && row.UpdatedAt < olderThan)
            .OrderBy(row => row.UpdatedAt)
            .ThenBy(row => row.Id)
            .Skip(skip)
            .Take(maxCount)
            .Select(row => new CatSagaWaitingItem
            {
                Id = row.Id,
                WorkflowType = row.WorkflowType,
                WorkflowVersion = row.WorkflowVersion,
                Waits = row.Waits,
                CreatedAt = row.CreatedAt,
                UpdatedAt = row.UpdatedAt
            })
            .ToList();
        return Task.FromResult(items);
    }

    private void AddWaits(CatSagaInstance instance)
    {
        foreach (var waitId in instance.NewWaitIds)
        {
            _waits[waitId] = instance.Id;
        }
    }

    private static CatSagaInstance Copy(CatSagaInstance source)
    {
        return new CatSagaInstance
        {
            Id = source.Id,
            WorkflowType = source.WorkflowType,
            WorkflowVersion = source.WorkflowVersion,
            Status = source.Status,
            State = source.State,
            Checkpoint = source.Checkpoint,
            Waits = source.Waits,
            Errors = source.Errors,
            CreatedAt = source.CreatedAt,
            UpdatedAt = source.UpdatedAt,
            Version = source.Version
        };
    }
}

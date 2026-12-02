using System;
using System.Collections.Generic;
using System.Linq;
using Cat.Messaging.Abstractions;
using Cat.Sagas.Abstractions;

namespace Cat.Sagas;

/// <summary>
/// The saga that runs in this scope. The runner and the dispatcher set it before the workflow runs, and the wait step uses it
/// to hand over its request message and its wait, so the messages go out only after the state is saved.
/// </summary>
public sealed class CatSagaContext : ICatSagaContext
{
    /// <inheritdoc />
    public Guid InstanceId { get; private set; }

    internal List<CatPendingMessage> Pending { get; } = new List<CatPendingMessage>();

    internal List<CatSagaWait> Waits { get; } = new List<CatSagaWait>();

    internal void Begin(Guid instanceId)
    {
        InstanceId = instanceId;
        Pending.Clear();
        Waits.Clear();
    }

    /// <summary>
    /// Takes a copy of the running saga, so a saga that a step starts can use the context and the outer saga gets it back.
    /// </summary>
    internal Snapshot Save() => new Snapshot(InstanceId, Pending.ToList(), Waits.ToList());

    /// <summary>
    /// Puts back what <see cref="Save"/> took.
    /// </summary>
    internal void Restore(Snapshot snapshot)
    {
        InstanceId = snapshot.InstanceId;
        Pending.Clear();
        Pending.AddRange(snapshot.Pending);
        Waits.Clear();
        Waits.AddRange(snapshot.Waits);
    }

    internal sealed class Snapshot
    {
        public Snapshot(Guid instanceId, List<CatPendingMessage> pending, List<CatSagaWait> waits)
        {
            InstanceId = instanceId;
            Pending = pending;
            Waits = waits;
        }

        public Guid InstanceId { get; }

        public List<CatPendingMessage> Pending { get; }

        public List<CatSagaWait> Waits { get; }
    }
}

/// <summary>
/// A message a step wants to send, with the moment the bus must deliver it.
/// </summary>
internal sealed class CatPendingMessage
{
    public CatPendingMessage(ICatMessage message, DateTimeOffset? scheduledAt)
    {
        Message = message;
        ScheduledAt = scheduledAt;
    }

    public ICatMessage Message { get; }

    public DateTimeOffset? ScheduledAt { get; }
}

using System;

namespace Cat.Sagas.Abstractions;

/// <summary>
/// The saga that is running right now. A step reads it to know its instance. It is empty outside a saga run.
/// A saga that a step starts gets its own context, and the context of the outer saga comes back when it is done.
/// </summary>
public interface ICatSagaContext
{
    /// <summary>
    /// The id of the running instance. The timeout message carries it as its correlation id. A request carries the id of its wait instead.
    /// </summary>
    Guid InstanceId { get; }
}

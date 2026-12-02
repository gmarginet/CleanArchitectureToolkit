using System;
using Cat.Messaging.Abstractions;

namespace Cat.Sagas;

/// <summary>
/// Wraps the name resolver of the service, so <see cref="CatSagaTimeout"/> gets the queue name that <c>AddCatSagasModule</c> was given.
/// Every other message type keeps the name of the resolver it wraps.
/// </summary>
internal sealed class CatSagaTimeoutNameResolver : ICatMessageNameResolver
{
    private readonly ICatMessageNameResolver? _inner;
    private readonly string _timeoutName;

    public CatSagaTimeoutNameResolver(ICatMessageNameResolver? inner, string timeoutName)
    {
        _inner = inner;
        _timeoutName = timeoutName;
    }

    /// <inheritdoc />
    public string GetName(Type messageType)
    {
        return messageType == typeof(CatSagaTimeout) ? _timeoutName : Inner.GetName(messageType);
    }

    /// <inheritdoc />
    public bool RequiresSession(Type messageType)
    {
        return messageType != typeof(CatSagaTimeout) && Inner.RequiresSession(messageType);
    }

    /// <inheritdoc />
    public CatMessageKind GetKind(Type messageType)
    {
        return messageType == typeof(CatSagaTimeout) ? CatMessageKind.Command : Inner.GetKind(messageType);
    }

    private ICatMessageNameResolver Inner => _inner ?? throw new InvalidOperationException(
        "The sagas module found no message name resolver to wrap. Call AddCatMessagingModule before AddCatSagasModule.");
}

using Cat.Messaging.Abstractions;
using Cat.ServiceRequests.Abstractions;

namespace Cat.EventProcessor.Tests.Other;

/// <summary>
/// A message with the same class name as <see cref="Tests.OrderPlaced"/> in another namespace, as two services can declare.
/// </summary>
public class OrderPlaced : CatEventMessage, ICatServiceRequest
{
    public string OrderNumber { get; set; } = string.Empty;
}

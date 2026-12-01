using Cat.Messaging.Abstractions;

namespace Cat.Messaging.Tests.Other;

/// <summary>
/// A message with the same class name as <see cref="Tests.OrderPlaced"/>, as a second service would declare it.
/// </summary>
public class OrderPlaced : CatEventMessage;

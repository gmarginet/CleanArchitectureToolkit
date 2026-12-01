namespace Cat.Outbox.Abstractions;

/// <summary>
/// Which messages a failing message holds back, so the order of the messages behind it is kept.
/// </summary>
public enum CatOutboxOrderScope
{
    /// <summary>
    /// A failing message only holds back the messages with the same entity and the same session.
    /// A message with no session is held back by the messages of its entity with no session.
    /// Service Bus keeps the order inside a session, so this is the order a receiver can count on. This is the default.
    /// </summary>
    PerEntitySession = 0,

    /// <summary>
    /// A failing message holds back every message of the outbox, for every queue and topic.
    /// Use it only when the order over different queues and topics matters to you.
    /// </summary>
    Global = 1,

    /// <summary>
    /// A failing message holds back nothing. Every message goes on its own, so even messages of one session can pass each other.
    /// </summary>
    None = 2
}

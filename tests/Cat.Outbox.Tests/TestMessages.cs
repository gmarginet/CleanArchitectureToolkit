using Cat.Messaging.Abstractions;

namespace Cat.Outbox.Tests;

public class OrderPlaced : CatEventMessage
{
    public string OrderNumber { get; set; } = string.Empty;
}

public class FakeTransport : ICatMessageTransport
{
    private readonly HashSet<string> _failingEntities = [];
    private readonly HashSet<string> _failingSubjects = [];

    /// <summary>
    /// The messages the transport accepted.
    /// </summary>
    public List<CatOutgoingMessage> Sent { get; } = [];

    /// <summary>
    /// Every message the sender offered, accepted or not.
    /// </summary>
    public List<CatOutgoingMessage> Tried { get; } = [];

    /// <summary>
    /// Runs after a message is accepted.
    /// </summary>
    public Action<CatOutgoingMessage>? AfterSend { get; set; }

    public void FailFor(string entityName) => _failingEntities.Add(entityName);

    public void FailForSubject(string subject) => _failingSubjects.Add(subject);

    /// <summary>
    /// Accepts every message from now on, as a bus that is back.
    /// </summary>
    public void StopFailing()
    {
        _failingEntities.Clear();
        _failingSubjects.Clear();
    }

    public Task SendAsync(CatOutgoingMessage message, CancellationToken cancellationToken = default)
    {
        Tried.Add(message);
        if (_failingEntities.Contains(message.EntityName) || _failingSubjects.Contains(message.Subject))
        {
            throw new InvalidOperationException($"The entity {message.EntityName} is missing.");
        }

        Sent.Add(message);
        AfterSend?.Invoke(message);
        return Task.CompletedTask;
    }
}

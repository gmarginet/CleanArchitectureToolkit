using Cat.Responses;
using Cat.Responses.Abstractions;
using Cat.ServiceRequests.Abstractions;
using ServiceName.CoreService.Messages;

namespace ServiceName.CoreService.ServiceRequestHandlers;

/// <summary>
/// Handles <see cref="ExampleReceived"/>. It does nothing yet. Replace it with the work for your message.
/// The inbox skips a message that arrives twice, so the handler runs once for each message.
/// The inbox row is committed by the first <c>SaveChanges</c> of the work the handler does, also when a command
/// of <c>ICatCommandProcessor</c> saves it, so save the work once or in one transaction. After a handler that
/// succeeds and saves nothing, the receiver saves the row itself.
/// </summary>
public class ExampleReceivedHandler : ICatServiceRequestHandler<ExampleReceived>
{
    public Task<ICatResponse> HandleAsync(ExampleReceived serviceRequest, CancellationToken cancellationToken = default)
        => Task.FromResult(CatResponse.NoContent());
}

using System;
using System.Threading;
using System.Threading.Tasks;
using Cat.Commands.Abstractions;
using Cat.Demo.InventoryService.Contracts.ServiceRequests;
using Cat.Demo.InventoryService.CoreService.Commands;
using Cat.Responses;
using Cat.Responses.Abstractions;
using Cat.ServiceRequests.Abstractions;

namespace Cat.Demo.InventoryService.CoreService.ServiceRequestHandlers;

public class CleanUpJobRunsRequestHandler : ICatServiceRequestHandler<CleanUpJobRunsRequest>
{
    /// <summary>
    /// How long a run of the scheduler stays. The demo uses 30 days.
    /// </summary>
    public static readonly TimeSpan Retention = TimeSpan.FromDays(30);

    private readonly ICatCommandProcessor _commandProcessor;
    private readonly TimeProvider _timeProvider;

    public CleanUpJobRunsRequestHandler(ICatCommandProcessor commandProcessor, TimeProvider timeProvider)
    {
        _commandProcessor = commandProcessor;
        _timeProvider = timeProvider;
    }

    public async Task<ICatResponse> HandleAsync(CleanUpJobRunsRequest serviceRequest, CancellationToken cancellationToken = default)
    {
        var response = await _commandProcessor.ProcessAsync(new JobRunCleanUpCommand(_timeProvider.GetUtcNow() - Retention), cancellationToken);
        return response.IsSucceeded ? CatResponse.NoContent() : response;
    }
}

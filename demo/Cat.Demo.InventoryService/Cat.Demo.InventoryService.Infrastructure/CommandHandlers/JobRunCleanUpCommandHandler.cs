using System.Threading;
using System.Threading.Tasks;
using Cat.Demo.InventoryService.CoreService.Commands;
using Cat.Demo.InventoryService.Infrastructure.DataAccess;
using Cat.EFCore.Commands;
using Cat.Responses;
using Cat.Responses.Abstractions;
using Cat.Scheduling.Abstractions;

namespace Cat.Demo.InventoryService.Infrastructure.CommandHandlers;

/// <summary>
/// Deletes the runs of the scheduler with a due time before the time limit. The last run of every job stays. The store deletes
/// at once, so the handler does not save. Running it again changes nothing.
/// </summary>
public class JobRunCleanUpCommandHandler(InventoryDbContext dbContext, ICatJobRunStore jobRunStore)
    : CatEfCommandHandlerBase<InventoryDbContext, JobRunCleanUpCommand>(dbContext)
{
    public override async Task<ICatResponse> HandleAsync(JobRunCleanUpCommand command, CancellationToken cancellationToken = default)
    {
        await jobRunStore.DeleteOlderThanAsync(command.DueBefore, cancellationToken);

        return CatResponse.Ok();
    }
}

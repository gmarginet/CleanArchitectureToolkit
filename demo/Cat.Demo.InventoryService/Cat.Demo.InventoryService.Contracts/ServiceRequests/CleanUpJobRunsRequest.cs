using Cat.ServiceRequests.Abstractions;

namespace Cat.Demo.InventoryService.Contracts.ServiceRequests;

/// <summary>
/// Deletes the runs of the scheduler that are older than 30 days, so the table <c>CatJobRun</c> does not grow forever.
/// The last run of every job stays. The scheduler runs it every night. You can run it at any time, and more than once.
/// </summary>
public record CleanUpJobRunsRequest : ICatServiceRequest;

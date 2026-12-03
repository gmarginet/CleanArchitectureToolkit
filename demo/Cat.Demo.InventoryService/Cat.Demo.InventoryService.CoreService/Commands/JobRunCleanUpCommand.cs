using System;
using Cat.Commands.Abstractions;

namespace Cat.Demo.InventoryService.CoreService.Commands;

/// <summary>Deletes the runs of the scheduler with a due time before the given time. The last run of every job stays.</summary>
/// <param name="DueBefore">The time limit. A run whose due time is before this time is deleted.</param>
public record JobRunCleanUpCommand(DateTimeOffset DueBefore) : ICatCommand;

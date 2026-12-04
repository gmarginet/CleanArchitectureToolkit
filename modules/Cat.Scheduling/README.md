<!-- region start: Header-->
<!-- Header template: @.claude\skills\cat-internal-create-header\header.template.md, RootPath: ../.. -->
<link href="../../resources/styles/style.css" rel="stylesheet" />
<table>
    <tr>
        <td colspan='6' style='text-align: center; font-weight: bold; border: none; border-top: 1px dashed #494949; border-bottom: 1px dashed #494949;'>
             Clean Architecture Toolkit for .NET
        </td>
    </tr>
    <tr>
        <td colspan='5' style='padding: 0; vertical-align: middle; border: none;'>
            Clean Architecture Toolkit is a clean, modular architecture foundation for .NET applications.<br>
            It embraces SOLID principles and focuses on maintainability, testability, and scalability through clear boundaries and pluggable design.</td>
        <td style='padding: 0; border: none;' width='220'>
            <img src='../../resources/logo/CatLogo.svg' alt='' width='200' style='padding: 15px; float: right; background: #121314; border-radius: 10px'/>
        </td>
    </tr>
    <tr>
        <td colspan='6' markdown='1' style='padding-left: 0; padding-right: 0; padding-top: 15px; padding-bottom: 0; border: none; border-top: 1px dashed #494949; border-bottom: 1px dashed #494949;'>

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>
<!-- region end: Header-->

<!-- region start: TemplateSkill-->
<!-- Use the cat-internal-create-module-readme skill to update this readme.-->
<!-- region end: TemplateSkill-->

# Cat.Scheduling <!-- omit in toc -->  

<!-- region start: Intro-->
Cat.Scheduling runs recurring jobs inside your API. A job has a name and a cron expression. Every run becomes one service request that your core handles, so the worker holds no business logic.

Work that starts because time passed, such as a nightly cleanup or a periodic import, fits here. A one-off moment, such as "cancel after 24 hours", does not. Use a scheduled message of the bus for that.

A service can run several instances. Before a run, an instance claims the due time, and only the instance that wins runs the job.  
<!-- region end: Intro-->

## Table of contents <!-- omit in toc -->  
- [NuGet packages](#nuget-packages)
- [Namespaces](#namespaces)
- [Dependencies](#dependencies)
- [Usage](#usage)
  - [Switch the scheduler on](#switch-the-scheduler-on)
  - [Declare a job](#declare-a-job)
  - [Change a job in the configuration](#change-a-job-in-the-configuration)
  - [The system user](#the-system-user)
  - [Run on more than one instance](#run-on-more-than-one-instance)
  - [Retry a failed run](#retry-a-failed-run)
  - [Overlap](#overlap)
  - [Missed runs](#missed-runs)
  - [Time zones](#time-zones)
  - [Trigger a job by hand](#trigger-a-job-by-hand)
  - [Clean up the run history](#clean-up-the-run-history)
  - [Tracing and metrics](#tracing-and-metrics)
  - [Health check](#health-check)
  - [Test your jobs](#test-your-jobs)

## NuGet packages
<!-- region start: NuGet-->
[![NuGet Version](https://img.shields.io/nuget/vpre/gmarginet.Cat.Scheduling)](#nuget-packages)

| Package | Role | Targets | Install | Downloads |
|---------|------|---------|---------|-----------|
| [Cat.Scheduling.Abstractions](https://www.nuget.org/packages/gmarginet.Cat.Scheduling.Abstractions/) | Contracts | netstandard2.0 | `dotnet add package gmarginet.Cat.Scheduling.Abstractions` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Scheduling.Abstractions)](https://www.nuget.org/packages/gmarginet.Cat.Scheduling.Abstractions/) |
| [Cat.Scheduling](https://www.nuget.org/packages/gmarginet.Cat.Scheduling/) | Implementation | netstandard2.0 | `dotnet add package gmarginet.Cat.Scheduling` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Scheduling)](https://www.nuget.org/packages/gmarginet.Cat.Scheduling/) |
| [Cat.Scheduling.EFCore](https://www.nuget.org/packages/gmarginet.Cat.Scheduling.EFCore/) | Claim store and run history in the database | net10.0, net11.0 | `dotnet add package gmarginet.Cat.Scheduling.EFCore` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Scheduling.EFCore)](https://www.nuget.org/packages/gmarginet.Cat.Scheduling.EFCore/) |
| [Cat.Scheduling.Resilience](https://www.nuget.org/packages/gmarginet.Cat.Scheduling.Resilience/) | Optional retry through a resilience profile | netstandard2.0 | `dotnet add package gmarginet.Cat.Scheduling.Resilience` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Scheduling.Resilience)](https://www.nuget.org/packages/gmarginet.Cat.Scheduling.Resilience/) |

<!-- region end: NuGet-->

## Namespaces
<!-- region start: Namespaces-->

| Namespace | What it holds |
|-----------|---------------|
| [Cat.Scheduling.Abstractions](namespaces/Cat.Scheduling.Abstractions/index.md) | The job settings, the job runner and the claim store contracts. |
| [Cat.Scheduling](namespaces/Cat.Scheduling/index.md) | The scheduler loop, the cron parsing, the in-memory claim store, the health check and the telemetry. |
| [Cat.Scheduling.EFCore](namespaces/Cat.Scheduling.EFCore/index.md) | The claim store and the run history in a database, with Entity Framework Core. |
| [Cat.Scheduling.Resilience](namespaces/Cat.Scheduling.Resilience/index.md) | The retry of a failed run through a resilience profile. |

<!-- region end: Namespaces-->

## Dependencies
<!-- region start: Dependencies-->

| Module | Why Cat.Scheduling needs it |
|--------|-----------------------------|
| [Cat.Resilience](../Cat.Resilience/README.md) | Only `Cat.Scheduling.Resilience` needs it, to run the tries of a job in a resilience profile. |
| [Cat.Responses](../Cat.Responses/README.md) | The result of a run is the `ICatResponse` of the service request. |
| [Cat.ServiceRequests](../Cat.ServiceRequests/README.md) | Every run becomes a service request that the processor handles. |
| [Cat.Users](../Cat.Users/README.md) | Every run uses a named system user, so `ICatUser` always has a value. |

<!-- region end: Dependencies-->

## Usage
<!-- region start: Usage-->
### Switch the scheduler on
Register the scheduler in the API project. Cat.Scheduling.EFCore is optional. Without it, the claims live in memory. That store forgets every run at a restart, so it only fits a service with one instance whose jobs need no [missed runs](#missed-runs) at startup.

```csharp
services.AddCatScheduling(configuration, scheduler => scheduler
    .RunAs("orders")
    .Job<CleanUpOrderCountersRequest>("clean-up-order-counters", "5 0 * * *"));
```

The scheduler is a hosted service. It needs `ICatServiceRequestProcessor`, so register the service requests module as well. A cron expression with 5 fields runs at the minute. One with 6 fields starts with the seconds. A wrong expression or time zone throws at registration, with the name of the job in the message.

You can call `AddCatScheduling` more than once, for example to declare a job next to its feature. Every call adds its jobs to the same scheduler.

- A job name that two calls declare throws at startup.
- The system user is one setting for the service. A call without `RunAs` takes the name of the other call. Two calls that set a different name throw.

### Declare a job
There are two ways.

```csharp
// The request has a parameterless constructor.
scheduler.Job<CleanUpOrderCountersRequest>("clean-up-order-counters", "5 0 * * *");

// The request needs data. The factory runs on every run.
scheduler.Job("low-stock-report", "0 6 * * 1-5", () => new LowStockReportRequest(threshold: 5));
```

Both take an optional action to set the options of the job.

```csharp
scheduler.Job<ImportPricesRequest>("import-prices", "*/15 * * * *", options =>
{
    options.AllowOverlap = false;
});
```

A job name is unique and has at most 200 characters, the size of its column in the table `CatJobRun`. A duplicate, an empty or a longer name throws at registration.

| Option | Default | Meaning |
|--------|---------|---------|
| `Cron` | the expression of the job | The schedule. |
| `TimeZoneId` | `UTC` | Any time zone id of `TimeZoneInfo`. |
| `Enabled` | `true` | `false` switches the job off. |
| `MissedRuns` | `RunOnce` | What to do with due times that passed, at startup or after a pause. `RunOnce` or `Skip`. |
| `AllowOverlap` | `false` | Allows a new run while the last one is still busy. |
| `DeadAfter` | 2 minutes | The time without a renewal of its lease after which a run counts as dead. It must be more than zero, or the registration throws with the name of the job. See [Overlap](#overlap). |

### Change a job in the configuration
The section `CatScheduling:Jobs:<job name>` overrides the options of the code. It wins over the code. Use it to change the time per environment, or to switch a job off.

```json
{
  "CatScheduling": {
    "Jobs": {
      "clean-up-order-counters": {
        "Cron": "30 1 * * *",
        "Enabled": true
      }
    }
  }
}
```

### The system user
A run has no person behind it. The scheduler runs every service request as a named system user, so `ICatUser` always has a value. `RunAs("orders")` sets the name. Without it the name is `scheduler`. The user is authenticated, has the role `system`, and its `UserId` is the name.

The user also reaches the handler, because `CatUserAccessor` of Cat.Users flows the user along the async call chain. A token for calls to other services is not part of this module.

### Run on more than one instance
Add `Cat.Scheduling.EFCore` and tell the scheduler to use your `DbContext`.

```csharp
services.AddCatSchedulingEFCore<OrderDbContext>();
services.AddCatScheduling(configuration, scheduler => ...);
```

Add the model to your `DbContext`, then create a migration.

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.AddCatScheduling();
}
```

A database first service gets the table file from `dotnet new cat-jobrun-table --Database <SqlServer|PostgreSQL>`, run in the folder of the solution. On SQL Server the file goes in the SQL project, and on PostgreSQL in the scripts folder. Nothing compares the table with the model of `AddCatScheduling()`, so keep them in step by hand.

Before a run, an instance inserts a row `CatJobRun` with the job name and the due time. The two form the key. The instance whose insert succeeds runs the job. The others skip that due time. The row also keeps the status, the start and end time, the lease and the error code, so it is the run history. The module has no screen for it. An error code longer than 200 characters is cut, so the end of the run is still saved.

The in-memory store is the default. It is only right for a service with one instance, and it forgets every run at a restart. A service whose jobs must catch up a [missed run](#missed-runs) at startup needs this table, also with one instance.

To use another store, such as a blob lease, implement `ICatJobClaimStore` of the abstractions project and register it before `AddCatScheduling`. Implement `ICatJobRunStore` as well to give every run a lease and a cleanup, as its XML doc describes. A store without it counts a run as dead `DeadAfter` after its start, so give such a job a `DeadAfter` longer than its longest run.

#### Upgrade the table
The table got the column `LeaseUntil` and an index on `DueTime`. A code first service adds a migration. A database first service gets the new file with `--force`:

```shell
dotnet new cat-jobrun-table --Database SqlServer --force
dotnet new cat-jobrun-table --Database PostgreSQL --force
```

- On SQL Server, deploy the SQL project. It adds the column and the index.
- On PostgreSQL, the script does not change an existing table. Run this on it, then the script again for the index.

```sql
ALTER TABLE "CatJobRun" ADD COLUMN IF NOT EXISTS "LeaseUntil" timestamp with time zone NULL;
```

A row from before the upgrade has no lease. A running one counts as dead and gets marked as abandoned at the next claim of its job.

### Retry a failed run
A failed `ICatResponse` is logged with its error codes and counted in a metric. A job runs once. When it fails, it waits for the next due time, and that run is its second chance. The span and the meter `Cat.Scheduling` still show a failed run.

To retry inside one due time, add `Cat.Scheduling.Resilience` and the resilience module. Every try of a job then runs in a resilience profile of [Cat.Resilience](../Cat.Resilience/README.md).

```csharp
services.AddCatResilienceModule();
services.AddCatSchedulingResilience(options =>
{
    options.DefaultProfile = CatSchedulingResilienceOptions.JobProfile;
    options.JobProfiles["import-prices"] = "FastFail";
});
```

- Every try gets its own scope and its own system user.
- A response `InternalServerError` and an exception are tried again. `BadRequest`, `NotFound`, `Conflict`, `Forbidden` and `Unauthorized` are never tried again.
- The profile sets the number of tries, the delay, the timeouts and the circuit breaker. A job without its own profile uses `DefaultProfile`. A circuit that is open, or a try that runs out of time, ends the run as failed.
- The default profile is `Job`. `AddCatSchedulingResilience` adds it, because a job is not a call to another service and the profiles `Internal` and `External` would cut it off after 10 or 15 seconds.

| Setting of `Job` | Value |
|------------------|-------|
| Retries | 2, with an exponential delay that starts at 2 seconds |
| Timeout per try | 25 minutes |
| Total timeout | 50 minutes |
| Circuit breaker and rate limiter | The defaults of `Cat.Resilience`, in a pipeline of its own, so failing calls on `Internal` never block a job |

- A profile `Job` that your code defined before `AddCatSchedulingResilience` stays as it is. Configuration under `Cat:Resilience:Profiles:Job` changes the profile.
- A job that sets `DefaultProfile` to `Internal` keeps it, with its short timeouts.
- The total timeout does not have to stay under `DeadAfter`, because a running job renews its lease, see [Overlap](#overlap).
- The retries use the same claim, so two instances never retry the same job together. The run stays failed after the last try, until the next due time.
- `Cat.Scheduling` never references `Cat.Resilience`. To use another retry, implement `ICatJobAttemptExecutor` of the abstractions project and register it. It gets one try as a callback and decides how often to call it.
- The retry of the processors of `Cat.Resilience` does not reach a job, because the runner uses `ICatServiceRequestProcessor`.

### Overlap
When a run is still busy at the next due time, the new run is skipped, a warning is logged and the counter `cat.scheduling.runs` counts it with the status `Skipped`. Set `AllowOverlap` to let them run together.

A run holds a lease in the column `LeaseUntil`, like the lease of the outbox sender.

- The running instance renews the lease every half of `DeadAfter`, so every minute with the default of 2 minutes. A long job needs no long `DeadAfter`.
- A run is busy while its lease has not run out. When the process is killed, or the host stops before the run ends, the lease runs out and the job is free again after about `DeadAfter`.
- Every claim of a job first marks its running runs whose lease ran out as `Failed`, with the error code `Abandoned`. It does so also when the job allows overlap. Such a run keeps no `FinishedAt`.
- A dead run is not done again. The next due time is its second chance, as for a failed run.
- The scheduler records the end of a run, also at shutdown, and tries again three times, after 1, 2 and 4 seconds. A short outage of the database then does not leave the run busy.
- A `DeadAfter` that you raised for a long job before still works. It only frees the job later after a crash.

The store in memory has no lease. A run and that store always stop together, so a run is busy until it ends.

### Missed runs
When an instance starts and a due time passed, the job runs once, not once for every missed time. Set `MissedRuns` to `Skip` to wait for the next due time instead. Write service requests that are safe to run more than once.

The same goes after a pause. When the process was suspended, such as a VM that slept, or the clock jumped forward, the loop wakes up after more than one due time. It logs the skipped due times in one warning and goes on from now. `RunOnce` runs the latest due time that passed, and `Skip` runs none.

At startup the scheduler reads the last due time of the job from the store. The store in memory forgets every run at a restart, so `RunOnce` only finds a missed run at startup with `Cat.Scheduling.EFCore` or a store of your own that survives a restart. With the store in memory, a restart during the due time of a nightly job skips it without a log.

### Time zones
Set `TimeZoneId` per job. The cron library Cronos handles daylight saving time. Read its documentation for what a job does when a local time happens twice or not at all.

### Trigger a job by hand
`ICatJobRunner.RunAsync(jobName)` runs a job at once, with its retry and the system user. Use it in a development endpoint to try a job without waiting for the schedule.

```csharp
if (app.Environment.IsDevelopment())
{
    app.MapPost("/development/jobs/{name}", async (string name, ICatJobRunner runner, CancellationToken token) =>
        (await runner.RunAsync(name, token)).Status.ToString());
}
```

`RunAsync` does not claim a due time, so it skips the overlap guard. A click while the scheduled run is busy, or on two instances, runs the job twice at the same time. The endpoint is a tool to try a job, not to run it in production, so map it in development only. It runs any job as the system user.

If the service request already has its own endpoint, as in the demo, that is enough. The result holds the `Status`, the `ErrorCode` and the number of `Attempts`.

### Clean up the run history
Every due time adds a row to `CatJobRun`. A job that runs every minute adds about 525,000 rows a year. Clean the table from a job of your own with `ICatJobRunStore`, which `AddCatSchedulingEFCore` registers.

```csharp
var deleted = await jobRunStore.DeleteOlderThanAsync(DateTimeOffset.UtcNow.AddDays(-30), cancellationToken);
```

- It deletes the rows with a `DueTime` before the time limit, whatever their status. With the lease, such a row is finished or dead.
- The last row of every job stays, because the scheduler reads it to find a missed run.
- It deletes in batches of 1000 until a batch is not full, and returns the total. An index on `DueTime` serves it.
- It runs at once and does not wait for a `SaveChanges`.
- Put it in a command handler that takes the time limit, and declare a job for it, such as `clean-up-job-runs` every night. The demo does so in Inventory and Orders.

### Tracing and metrics
- Every run starts an activity `Cat.Scheduling.Run <job name>` under the source `Cat.Scheduling`.
- The meter `Cat.Scheduling` has the counter `cat.scheduling.runs`, with the tags `job` and `status`. The status is `Succeeded` or `Failed` for a finished run, and `Skipped` for a due time that was skipped because the previous run was still busy.
- The gauge `cat.scheduling.last_run` holds the time of the last finished run per job, in seconds since 1970. It lives in the process, so it is empty after every restart until the job runs. An alert on a last run that is too old cannot see a job that has not run since a deploy. Use the [health check](#health-check) for that.
- A run that fails after its last try is logged as an error, with the job, the due time and the error code. Every failed try is a warning.
- Alert on the error log or on a failed count that grows.

### Health check
`AddCatSchedulingHealthCheck` reports a job that stopped running, like the health checks of `Cat.EventProcessor` and `Cat.Sql.Cdc`.

```csharp
builder.Services.AddHealthChecks().AddCatSchedulingHealthCheck();
```

- It reads the last due time of every enabled job from the claim store. A job that is more than two due times behind its schedule makes the check report a late job, with the names of the late jobs.
- A late job is `Degraded` by default. `Degraded` still answers `200` and shows in the health report.
- A store that cannot answer is always `Degraded`.
- It sees a job that stopped, not a job that fails. The error log and the counter cover a failure.
- With the store in memory it knows nothing after a restart, until a job runs.
- It takes a name, `cat-scheduling` by default, a failure status for a late job and tags. To keep it out of `/health`, or to put it on an endpoint of its own, filter on its name or on a tag.

```csharp
builder.Services.AddHealthChecks().AddCatSchedulingHealthCheck(tags: ["jobs"]);

app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = check => !check.Tags.Contains("jobs") });
app.MapHealthChecks("/health/jobs", new HealthCheckOptions { Predicate = check => check.Tags.Contains("jobs") });
```

Be careful with `Unhealthy`:

```csharp
builder.Services.AddHealthChecks().AddCatSchedulingHealthCheck(failureStatus: HealthStatus.Unhealthy);
```

- The last due time comes from a store that every instance shares, so every instance reports a late job at once. A gateway that leaves out an instance that answers `503`, such as the one of `Cat.Api.Gateway` on `/health`, then takes the whole service out.
- A restart may not fix a late job.
- Use it for an alert or a host that only runs workers, and not for liveness.

**Upgrading.** The default stays the same: before `v1.0.0` this check was never `Unhealthy`, and it still is not unless you ask for it. The check now also takes a failure status and tags.

### Test your jobs
The module reads time from `TimeProvider`. Register a `FakeTimeProvider` of `Microsoft.Extensions.TimeProvider.Testing` before `AddCatScheduling` and move the clock. Test the request handler itself like any other handler.
<!-- region end: Usage-->

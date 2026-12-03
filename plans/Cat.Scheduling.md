<!-- region start: Header-->
<!-- Header template: @.claude\skills\cat-internal-create-header\header.template.md, RootPath: .. -->
<link href="../resources/styles/style.css" rel="stylesheet" />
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
            <img src='../resources/logo/CatLogo.svg' alt='' width='200' style='padding: 15px; float: right; background: #121314; border-radius: 10px'/>
        </td>
    </tr>
    <tr>
        <td colspan='6' markdown='1' style='padding-left: 0; padding-right: 0; padding-top: 15px; padding-bottom: 0; border: none; border-top: 1px dashed #494949; border-bottom: 1px dashed #494949;'>

&#124;&nbsp;&nbsp;&nbsp;[HOME](../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>
<!-- region end: Header-->

<!-- region start: TemplateSkill-->
<!-- Use the cat-internal-create-plan skill to update this plan.-->
<!-- region end: TemplateSkill-->

# Plans for `Cat.Scheduling` <!-- omit in toc -->  

<!-- region start: FirstStableVersion-->
**First stable version:** reached
<!-- region end: FirstStableVersion-->

## Table of contents <!-- omit in toc -->  
<!-- region start: Phases-->
<!-- no toc -->
- [Phase 1](#phase-1)
- [Phase 2](#phase-2)
<!-- region end: Phases-->

<!-- region start: Phase 1-->
## Phase 1

**Kind:** fix

### Description
<!-- region start: PhaseDescription-->
Review of 2026-12-02 by the cat-internal-review-module skill.

#### Findings
- **The retry cuts every job off after 10 seconds.** `Cat.Scheduling.Resilience` runs each try in the shared pipeline of a profile of `Cat.Resilience`. The module readme uses `Internal`, which has an attempt timeout of 10 seconds and a total timeout of 30 seconds, made for a call to another service. A nightly cleanup that takes two minutes is canceled after 10 seconds, tried again, canceled again, and ends as `TimeoutRejectedException` at every due time. Part of the work runs up to three times. The circuit breaker and the concurrency limiter are shared with every other user of the profile, such as the retry processors of `Cat.Resilience.Commands`. `CatResilienceJobAttemptExecutor.cs:22`, `CatResiliencePipelines.cs:42` and `CatResilienceProfileOptions.cs:19` and `:34` of `Cat.Resilience`, module readme lines 186 to 199. Confirmed in the code.
- **A run that never records its end blocks the job and is never redone.** The row stays `Running` when the process is killed, when the host shutdown timeout runs out, or when `CompleteAsync` fails, such as a short database outage or a stop just after the run. Every next due time is then skipped as `Busy` until `DeadAfter`, one hour by default, so a job that runs every minute skips up to 60 runs. The missed run check does not redo it either, because its due time counts as claimed. A run canceled by a deploy is also lost until the next due time. The row stays `Running` in the history forever. `CatSchedulerService.cs:136` and `:184` to `:189`, `EfCoreJobClaimStore.cs:44`. Confirmed in the code.
- **The store in memory grows forever.** `InMemoryJobClaimStore` keeps one entry per due time and never removes one. Every claim and `GetLastDueTimeAsync` walk all entries under one lock. A job every second adds about 86,000 entries a day, so memory and the time of each claim grow until a restart. It is the default store. `InMemoryJobClaimStore.cs:31` and `:40`. Confirmed in the code.
- **A pause or a clock jump fires every due time it skipped at once.** The loop moves its cursor to the due time it waited for, not to now. After a pause of the process, such as a suspended VM, or a clock that jumps forward, every skipped due time fires right after another. With `AllowOverlap` they all run together. Without it they log one warning each. This is not the "runs once" that the module readme promises for missed runs. `CatSchedulerService.cs:92` to `:103`. Confirmed in the code, the trigger in production is suspected.
- **Missed runs need a store in the database, and the module readme does not say so.** The default store is empty after a restart, so `RunOnce` never finds a missed run. A service with one instance and the default store that restarts during the due time of its nightly job skips it without a log. The XML doc of the internal store says it, the module readme and the XML doc of `MissedRuns` do not. `CatSchedulerService.cs:137`, `CatJobOptions.cs:30`, module readme line 208. Confirmed in the code.
- **The example endpoint runs any job for anyone.** The module readme maps `/development/jobs/{name}` with no check of the environment and no authorization. A developer who copies it gets an endpoint in production that runs any job as the system user. Module readme lines 214 to 219. Confirmed in the readme, the harm is suspected.
- **A second `AddCatScheduling` call drops the jobs of the first.** Each call registers its own `ICatJobRegistry` with `AddSingleton`, so the last one wins, while `AddHostedService` adds the scheduler once. A service that declares jobs in two extension methods runs only the jobs of the last call, with no error and no log. `ServiceCollectionExtensions.cs:44` and `:50`. Confirmed in the code.
- **Some settings break a job without an error at startup.** A job name longer than 200 characters fits the store in memory, but every insert into `CatJobRun` fails, so the job never runs and logs an error at every due time. A `DeadAfter` of zero or less turns off the overlap guard without a word. `CatSchedulerBuilder.cs:66`, `ModelBuilderExtensions.cs:22`, `ServiceCollectionExtensions.cs:40`. Confirmed in the code.
- **The module readme does not name the table item for database first.** The `cat-add-entity` skill says the table of the scheduler comes from the module readme, but the module readme only shows the code first migration. The template item `cat-jobrun-table` is named in the `cat-add-job` skill and `templates/README.md`, not in the module readme. Module readme lines 162 to 181, `claudeskills/skills/cat-add-entity/SKILL.md:27`. Confirmed in the docs.

#### Decided
- **A job profile of its own (question 1).** `Cat.Scheduling.Resilience` adds a profile `Job` and makes it the `DefaultProfile` of `CatSchedulingResilienceOptions`.
  - The profile lives in the bridge, not in `Cat.Resilience`. Only the scheduler needs it.
  - The bridge adds it only when the developer has not defined a profile `Job`. It never changes a profile of the developer.
  - Defaults: 2 retries with an exponential delay, a timeout of 25 minutes per try and a total timeout of 50 minutes.
  - It has its own circuit breaker, so failing commands on `Internal` no longer block a job.
  - A developer who sets `Internal` in code keeps it.
  - The example in the module readme uses `Job` instead of `Internal`.
  - Unit tests run a job that takes longer than 10 seconds.
  - With the lease of question 2, the total timeout no longer has to stay under `DeadAfter`, because a running job renews its claim.
- **A lease on the run, like the outbox (question 2).** A run that dies no longer blocks its job for an hour.
  - The row of a run gets a column `LeaseUntil`. The running instance renews it while the job works, like `LeaseDuration` of `Cat.Outbox` and `ClaimLease` of `Cat.Sql.Cdc`.
  - The `Busy` check uses `LeaseUntil` instead of `StartedAt` plus `DeadAfter`. A killed run frees the job once `DeadAfter` passes without a renewal. Question 12 decides its default.
  - `DeadAfter` now means the time without a renewal, not the length of a run. Its XML doc and the module readme say so.
  - The scheduler tries to record the end of a run again a few times, also at shutdown, so a short database outage does not leave the row `Running`.
  - A dead run is not done again. The next due time is its second chance, as for a failed run.
  - The renewal is a new optional interface next to `ICatJobClaimStore`, so a store of the developer does not break. A store without it keeps the check on `StartedAt` plus `DeadAfter`.
  - The column goes into the `CREATE` statements of both `cat-jobrun-table` templates and into the migration of the demo. Until `v1.0.0` no `ALTER` is needed, see CLAUDE.md.
  - Integration tests on SQL Server and PostgreSQL cover the renewal and a dead run, and unit tests cover the retry of the end.
- **The store in memory keeps only what the scheduler reads (question 3).** `InMemoryJobClaimStore` no longer grows.
  - Per job it keeps the last due time and the runs that are still busy, and drops a run when it ends.
  - A due time at or before the last one counts as taken. Due times of one job only go forward, so the scheduler sees the same answers as now.
  - It ignores the lease renewal of question 2, because a run and the store in memory always stop together.
  - Unit tests cover the claim, the busy check and the last due time after many runs.
- **A pause follows `MissedRuns` (question 4).** When the loop wakes up and more than one due time passed, it treats them as missed runs.
  - `RunOnce` runs the latest due time that passed. `Skip` runs none and waits for the next due time.
  - The skipped due times are logged in one warning, and the loop goes on from now.
  - The XML doc of `MissedRuns` and the chapter "Missed runs" of the module readme say "at startup or after a pause", such as a suspended VM or a clock that jumps forward.
  - Unit tests move the fake clock over several due times at once, for `RunOnce` and for `Skip`.
- **The docs say that missed runs need a store that survives a restart (question 5).** The module readme now says the opposite twice: line 100 calls the store in memory right for a service with one instance, and line 181 says such a service needs none of the database setup.
  - Both lines say that the store in memory forgets every run at a restart, so `RunOnce` only works with `Cat.Scheduling.EFCore` or a store of the developer.
  - The chapter "Missed runs" and the XML doc of `MissedRuns` say the same.
  - The `cat-add-job` skill needs no change, because it already reads the chapters "Switch the scheduler on" and "Run on more than one instance".
  - No warning at startup. `RunOnce` is the default, so every service on the store in memory would log it.
- **The endpoint that runs a job by hand exists only in development (question 6).** The example in the chapter "Trigger a job by hand" maps the endpoint inside `if (app.Environment.IsDevelopment())`.
  - A line says that `RunAsync` does not claim a due time, so it skips the overlap guard. A click while the scheduled run is busy, or on two instances, runs the job twice at the same time.
  - So the endpoint is a tool to try a job, not to run it in production.
  - Only the module readme changes. The demo, the templates and the skills do not use the example.
- **A second `AddCatScheduling` call adds its jobs, like `AddCatEventProcessor` (question 7).** A developer can declare a job next to its feature.
  - Every call adds its jobs to the same registry, found in the service collection, as `Cat.EventProcessor` does.
  - A job name that two calls declare throws at startup.
  - The system user is one setting for the service. A call without `RunAs` takes the name of the other call. Two calls that set a different name throw.
  - The XML doc of `AddCatScheduling` and the module readme say so. Unit tests cover two calls, a duplicate name and two different system users.
- **`DeadAfter` defaults to 2 minutes, like `LeaseDuration` of `Cat.Outbox` (question 12).** With the lease of question 2, a killed run frees the job in about 2 minutes.
  - The run renews its lease every half of `DeadAfter`, so every minute with the default.
  - A long job needs no long `DeadAfter` anymore, because it renews its lease while it runs. The module readme drops the advice to raise it for a long job.
  - A developer who raised it keeps a slower recovery, and nothing breaks.
  - The XML doc of `DeadAfter` and the table of options in the module readme show the new default.
- **`AddCatScheduling` checks the name and `DeadAfter`, and the store cuts the error code (question 8).** A wrong value fails at startup, like a wrong cron expression.
  - A job name longer than 200 characters throws at registration, with the name of the job. `JobName` is 200 characters in the EF Core model and in both `cat-jobrun-table` templates.
  - A `DeadAfter` of zero or less throws at registration, with the name of the job. With the lease of question 2, zero would renew without a pause. `Cat.Outbox` checks `LeaseDuration` the same way.
  - The EF Core store cuts `ErrorCode` to 200 characters before it saves the end of a run. A longer code would make every save fail and leave the row `Running`.
  - Unit tests cover both checks and the cut. The table of options in the module readme names the limits.
- **The module readme names the table item and the upgrade, like `Cat.Inbox` and `Cat.Outbox` (question 9).**
  - The chapter "Run on more than one instance" says that a database first service gets the table from `dotnet new cat-jobrun-table --Database <SqlServer|PostgreSQL>`, run in the folder of the solution.
  - It has the upgrade lines for the lease column of question 2: on SQL Server, `--force` and a deploy of the SQL project; on PostgreSQL, `--force` and the `ALTER` statement on the existing table.
  - The `cat-add-job` skill runs `dotnet new list cat-` first, as `cat-add-inbox` does, and offers `dotnet new install gmarginet.Cat.Templates` only when the developer says yes. The plugin version goes up.
  - The `cat-add-entity` skill keeps pointing to the module readme, which now holds the item.
- **A claim marks the dead runs of its job `Failed` with the code `Abandoned` (question 13).** The history no longer shows a killed run as busy until the cleanup.
  - Every claim of a job first sets the rows of that job that are `Running` with a `LeaseUntil` in the past to `Failed`, with the code `Abandoned`.
  - It runs in every claim, also when the job allows overlap, because then the claim skips the busy check.
  - It costs one `UPDATE` per claim in the EF Core store. A store of the developer gets it through the optional interface of question 2.
  - Integration tests on SQL Server and PostgreSQL cover a dead run that the next claim marks, with and without overlap.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

<!-- region start: Phase 2-->
## Phase 2

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
Review of 2026-12-02 by the cat-internal-review-module skill.

#### Findings
- **The table `CatJobRun` grows forever.** Every due time adds a row, and the module has no cleanup. The job of the demo that runs every minute adds about 525,000 rows a year. The module readme and the `cat-add-job` skill say nothing about it, while `Cat.Inbox` and `Cat.Outbox` have a cleanup. `EfCoreJobClaimStore.cs:56`, module readme line 179. Confirmed in the code.
- **A failing or stuck job is hard to alert on.** A run that fails after its last try is only logged as a warning, not as an error. A due time skipped as `Busy` is not counted in a metric. The gauge `cat.scheduling.last_run` lives in the process and is empty after every restart until the job runs, so an alert on "last run too old" cannot see a job that has not run since a deploy. `CatSchedulerService.cs:171` and `:189`, `CatJobRunner.cs:117`, `CatSchedulingTelemetry.cs:23`, module readme lines 223 to 226. Confirmed in the code.

#### Decided
- **`DeleteOlderThanAsync`, like `ICatInboxStore` and `ICatOutboxStore` (question 10).** The developer cleans up `CatJobRun` from a job of their own.
  - The call lives on the optional interface of phase 1, question 2, so a store of the developer does not break.
  - It deletes the rows with a `DueTime` older than the given time, whatever their status. With the lease, such a row is always finished or dead. A dead run has no `FinishedAt`, so that column would miss it.
  - It always keeps the last row of each job, because `GetLastDueTimeAsync` needs it for the missed run check.
  - It deletes in batches of 1000 until a batch is not full, and returns the total, like the inbox and the outbox.
  - An index on `DueTime` goes into the EF Core model and into the `CREATE` statements of both `cat-jobrun-table` templates.
  - Integration tests on SQL Server and PostgreSQL cover the batches and the last row per job.
  - The module readme gets a chapter about the cleanup. The `cat-add-job` skill gets a step for it.
  - The demo gets a job `clean-up-job-runs` in Inventory and in Orders, built like `clean-up-inbox`: a service request, a command and a handler in the infrastructure project.
- **An error log, a count of skipped runs and an opt-in health check (question 11).**
  - A run that fails after its last try is logged as an error, with the job and the due time. The warning per try stays.
  - A due time that is skipped as `Busy` is counted in `cat.scheduling.runs` with the tag `status=Skipped`. `CatJobRunStatus` gets no new value, because the store saves it and never saves a skipped run.
  - `AddCatSchedulingHealthCheck` reports a job whose last due time from `GetLastDueTimeAsync` is more than two due times behind its schedule, like `AddCatEventProcessorHealthCheck` and `AddCatSqlCdcHealthCheck`. It needs no new store call.
  - The health check sees a job that stopped running, not a job that fails. The error log and the counter cover a failure.
  - With the store in memory the health check knows nothing after a restart, as for the missed runs of phase 1, question 5.
  - `Cat.Scheduling` stays on `netstandard2.0`. The health check package comes from `Directory.Packages.props`.
  - The module readme says that the gauge `cat.scheduling.last_run` lives per process and is empty after a restart, and gets a chapter about the health check. Unit tests cover the log, the count and the health check.
- **The health check reports a late job as `Degraded`, never `Unhealthy` (question 14).**
  - `AddCatSchedulingHealthCheck(name = "cat-scheduling")` takes only a name, like `AddCatSqlCdcHealthCheck` and `AddCatEventProcessorHealthCheck`. It has no `failureStatus` and no `tags`.
  - The reason: the gateway calls `/health` (`HealthCheckPath` of `Cat.Api.Gateway`) and leaves out an instance that answers 503. The late job is read from a shared store, so every instance would report it at once, and an `Unhealthy` check would take the whole service out of the gateway. `Degraded` still answers 200 and shows in the health report.
  - The module readme says why the check is never `Unhealthy`, and shows how to keep it out of `/health` or put it on an endpoint of its own with a filter on its name, such as `Predicate = check => check.Name != "cat-scheduling"`.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

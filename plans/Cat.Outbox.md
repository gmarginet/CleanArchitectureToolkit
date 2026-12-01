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

# Plans for `Cat.Outbox` <!-- omit in toc -->  

<!-- region start: FirstStableVersion-->
**First stable version:** not reached
<!-- region end: FirstStableVersion-->

## Table of contents <!-- omit in toc -->  
<!-- region start: Phases-->
<!-- no toc -->
- [Phase 1](#phase-1)
<!-- region end: Phases-->

<!-- region start: Phase 1-->
## Phase 1

### Description
<!-- region start: PhaseDescription-->
One message that can never be sent no longer blocks the outbox. This fixes [issue #3](https://github.com/gmarginet/CleanArchitectureToolkit/issues/3).

#### The problem
- `OutboxSender.SendPendingAsync` stops at the first message that throws. `GetPendingAsync` hands the same oldest row back on every poll, so that row fails again and again.
- It blocks every message of the service, for every queue and topic, not only the related ones.
- The table has no attempt count, no last error and no failed state.
- `EfCoreOutboxStore.GetPendingAsync` reads `PropertiesJson` while it builds the batch. A row with broken JSON fails the whole batch before anything is sent.
- The error log names no row, so an operator cannot tell which row is stuck.
- The sender only knows `ICatMessageTransport`. `Cat.Messaging.AzureServiceBus` is the one transport of the toolkit, and a developer can write another one. The fix must not count on Service Bus.
- The Service Bus transport uses the retries of the SDK for short network errors. A transport of a developer may have none, so the outbox cannot assume that an error is never a short one.

#### Decided
The owner decided on 2026-12-01 to build these four parts:
1. **Log the row.** The error log names the `Id`, `MessageId` and `EntityName` of the row that failed.
2. **Block per entity and session.** A failing message only holds back the messages with the same `EntityName` and `SessionId`. A message with no session is held back by the messages of its entity with no session. Service Bus only keeps order inside a session, so with that transport this matches what a receiver can rely on.
3. **Failed state in the same table.** The outbox table gets `AttemptCount`, `LastError` and `FailedAt`, and the options get `MaxAttempts`. A row that reaches the limit gets a `FailedAt` and the sender skips it. To send it again, set `FailedAt` back to null.
   - The dead letter queue of Service Bus is not used. A sender cannot put a message there, and a message that cannot be formed never reaches the bus.
   - A failed row stops holding back the rows after it, so those rows go out and the failed message loses its place in the order.
4. **A setting for the order.** The options get the scope of the order: `Global` (the behavior of today), `PerEntitySession` (part 2) or `None` (every message on its own).

How the store picks a batch (question 1):
- `GetPendingAsync` gets the order scope and leaves out a row when an older pending row of the same key has already failed at least once. So a blocked key takes one place in the batch, and a key that works still sends a full batch.
- The key is the entity and session for `PerEntitySession`, the whole outbox for `Global`, and there is no key for `None`.
- A pending row has no `SentAt` and no `FailedAt`. A failed row is not pending, so it holds back nothing (part 3).
- The filter is one `NOT EXISTS` in LINQ. It gets an index on `EntityName`, `SessionId` and `CreatedAt`, in the EF Core model and in the `cat-outbox-table` template.

How a failing row waits (question 2):
- The table gets a column `NextAttemptAt`. After a failed try, the wait before the next try doubles, starting from `PollInterval`: 5, 10, 20, 40 seconds and so on.
- The options get `MaxRetryDelay`, which caps the wait.
- A row with a `NextAttemptAt` in the future is left out of the batch. By the rule above, its key waits with it.
- The outbox cannot tell an outage from a message that will never go, so both wait the same way. A poison message holds back its own key until it reaches `MaxAttempts`, and the other keys keep going.
- The column also goes into the `cat-outbox-table` template, see question 12.

Defaults (question 3):
- `MaxAttempts` is 15 and `MaxRetryDelay` is 5 minutes. With the poll interval of 5 seconds, a row is marked failed after about 45 minutes.
- Giving up too early hurts every key after an outage and needs work by hand. Giving up late only holds back the one broken key. A developer can change both settings.
- `MaxAttempts` is an `int?`. Null means never give up: the row keeps trying with the back off and holds back its key until it goes. A developer whose receivers break when one message is skipped, such as a projection that needs every event in order, sets null. The module readme says when to choose it (question 14).

Default order scope (question 4):
- The default is `PerEntitySession`. A broken queue or topic only holds back itself.
- Service Bus only keeps the order inside a session, so a receiver can never count on an order over queues and topics. `Global` only adds blocking.
- The module readme says when a developer sets `Global`, and that the default changed for a developer who upgrades.

Finding and sending failed rows again (question 5):
- `ICatOutboxStore` gets `GetFailedAsync(int maxCount)`, which lists the failed rows with their `LastError`.
- `RetryFailedAsync(Guid id)` sends one failed row again, and `RetryAllFailedAsync()` sends every failed row again. Both clear `FailedAt`, `AttemptCount` and `NextAttemptAt`.
- A developer can build an admin endpoint on them without knowing the table, and the clean up after an outage is one call.
- The module readme also shows the SQL for an operator, for SQL Server and PostgreSQL.

How the changes reach `ICatOutboxStore` (question 6):
- The interface itself changes: `GetPendingAsync` gets the order scope, and the new methods for a failure and for question 5 are added to it. There is no second, optional interface.
- A store that a developer wrote no longer compiles after the upgrade. The compiler shows what is missing, and the module readme says what to add and why.
- A silent fallback would keep the blocking of the issue for such a store, so a compile error is the safer choice. The break is allowed because the module is still a release candidate.

A row that cannot be read (question 7):
- A row that the store cannot turn into a message, such as one with broken `PropertiesJson`, fails at once. Waiting cannot fix it.
- The store does not throw and does not mark the row itself. It hands the row to the sender with its read error instead of a message, through a new field of `CatOutboxItem`. A store that a developer wrote fills it too.
- The sender marks the row as failed, logs it and counts it like any other failed row, so every failure is reported in one place.

What `LastError` holds (question 8):
- The type and the message of the exception, cut at 2000 characters. It is overwritten on every try.
- The stack trace stays in the log, next to the `Id` of the row. A developer who shows `LastError` on an admin screen does not show the internals of their code.
- The column is `nvarchar(2000)` on SQL Server and `varchar(2000)` on PostgreSQL, in the EF Core model and in the `cat-outbox-table` template.

Failed rows and the cleanup (question 9):
- `DeleteOlderThanAsync` keeps deleting only sent rows.
- `ICatOutboxStore` gets `DeleteFailedOlderThanAsync(DateTimeOffset failedBefore)`. It deletes the rows that failed before the limit, at once, like `DeleteOlderThanAsync`.
- Nothing deletes a failed row by itself. A developer calls the method from their own job, after the time they give their support team to look.
- A failed row holds the body and the token of the message, so a developer who must not keep them forever has a clean way to remove them. The module readme says so.

Several instances of a service (question 10):
- Only one instance sends at a time. It holds a lease in a small table `CatOutboxLease`, with one row that says who holds the lease and until when.
- Each round, an instance takes or renews the lease with one conditional `UPDATE`, which works the same on SQL Server and PostgreSQL. Only the holder sends. When the holder dies, another instance takes over after the lease runs out.
- The order holds in every scope, and the attempt count stays right.
- `ICatOutboxStore` gets the lease methods, so a store that a developer wrote has them too. The table goes into the EF Core model and the `cat-outbox-table` template, see question 12.
- `Cat.Scheduling` has the same idea in `ICatJobClaimStore`, but the outbox must not need that module, so it has its own lease.
- One sender limits how many messages a service sends per second. Claiming rows over several instances can come in a later phase without changing this table.

How a developer learns that a row failed (question 11):
- Every failure is logged with the `Id`, `MessageId` and `EntityName` of the row (part 1).
- The sender also counts the sent, retried and failed messages on a meter `Cat.Outbox`, tagged with the entity. A class `CatOutboxTelemetry` holds the name in `SourceName`, as `CatSchedulingTelemetry` does for `Cat.Scheduling`. The exact names of the counter and the tags follow that module.
- A developer adds the meter by name to `Cat.Telemetry` or any OpenTelemetry setup, and alerts on the failed count. The module needs no telemetry module and no extra package.
- A hook for a failed row is not part of this phase.

An existing table in a database first service (question 12):
- On SQL Server the table lives in a SQL project with the `Microsoft.Build.Sql` SDK, which writes the `ALTER` statements at deploy. The developer gets the new file with `dotnet new cat-outbox-table --Database SqlServer --force` and deploys. A new column that is not nullable, such as `AttemptCount`, gets a default, so the deploy works on a table with rows.
- On PostgreSQL the way to go is a script that upgrades itself: `CREATE TABLE IF NOT EXISTS`, then `ALTER TABLE ... ADD COLUMN IF NOT EXISTS` for each new column, and `IF NOT EXISTS` for the index and the lease table.
- In this phase the PostgreSQL script only gets the new columns in its `CREATE TABLE`, with no `ALTER` lines. The module is still a release candidate and only the demo uses the script. The owner decided this on 2026-12-01.
- The rule for later changes counts for every PostgreSQL script in `templates/`. It is recorded in `.claude/CLAUDE.md`, so it outlives this plan.
- The module readme lists the steps for both databases, so the `cat-upgrade` skill finds them.

Length and renewal of the lease (question 13):
- The options get `LeaseDuration`, 2 minutes by default.
- The sender renews the lease before each message and stops the round when it lost the lease. A slow round never goes on next to a second sender.
- One send that hangs longer than the lease can still go out twice, which the outbox allows already: a message goes at least once.
- When the holder dies, its messages wait at most `LeaseDuration` before another instance takes over.
- To check while building: whether the lease uses the clock of the database or of the instance, so instances with a clock that drifts cannot both hold it.

Work is done on `development`. The commits mention `#3`, and the issue gets a reply and is closed when the phase is built.

#### What a developer meets
The fix is for every developer who uses the module, not for the demo. These are the places where a developer sees it:
- **Their own store.** `ICatOutboxStore` in `Cat.Outbox.Abstractions` targets `netstandard2.0`, so the interface has no default methods. A new or changed method breaks a store that a developer wrote. See question 6.
- **A code first service.** `Cat.Outbox.EFCore` maps the table with `AddCatOutbox()`. The developer adds a migration for the new columns and the index.
- **A database first service.** The template item `cat-outbox-table` of `gmarginet.Cat.Templates` creates the table for SQL Server and PostgreSQL. Its two files get the new columns, the index and the lease table, see question 12. A change in `templates/` publishes the template pack.
- **The behavior after an upgrade.** The defaults of the order scope and of `MaxAttempts` decide what changes for a developer who only bumps the version. See questions 3 and 4.
- **Knowing a row failed.** A developer needs to see a failed row before a user misses the message. See question 11.
- **Sagas.** `Cat.Sagas` sends its requests and its timeout messages through the outbox when `AddCatSagasOutbox` is on. A failed request leaves the instance waiting until its timeout, if it has one. To check while building: what a saga does when its timeout message fails too.
- **The developer skills.** `cat-add-outbox` in `claudeskills/skills/` and its evals in `claudeskills/evals/cat-add-outbox/` describe the setup and the table. They get the new options, the failed state and the upgrade.
- **The module readme.** It gets the order scope, the failed state, how to send a failed row again, the new options and what to do when upgrading. The `cat-upgrade` skill reads the module readmes of two versions to find what changed, so the readme must name every change a developer must act on.

#### What it touches in the code
- `Cat.Outbox.Abstractions`: `ICatOutboxStore` and `CatOutboxItem`.
- `Cat.Outbox`: `OutboxSender` and `CatOutboxOptions`.
- `Cat.Outbox.EFCore`: `CatOutboxMessage`, the index in `ModelBuilderExtensions` and `EfCoreOutboxStore`. The store is EF Core, so the same code serves SQL Server and PostgreSQL. No separate PostgreSQL counterpart is needed.
- `templates/Cat.Templates/content/items/outbox-table/`: the SQL Server and PostgreSQL table files.
- The demo is a showcase only. Its OrderService uses the outbox and gets a migration, so it keeps working.

#### Tests
- `tests/Cat.Outbox.Tests`: the sender loop with a fake store and a fake transport, for each order scope, for the attempt count and for the failed state.
- `integrationtests/Shared/EfCoreStoreIntegrationTests.cs`: the new columns, the pending query per scope and the failed state. Both `Cat.EFCore.SqlServer.IntegrationTests` and `Cat.EFCore.PostgreSQL.IntegrationTests` compile this file, so both databases are covered.
- To check while building: whether a test can run the store on the table of the `cat-outbox-table` template, so the template and the model cannot drift apart. The header of the template files says that nothing compares them today.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

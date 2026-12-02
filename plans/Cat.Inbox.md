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

# Plans for `Cat.Inbox` <!-- omit in toc -->  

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
Review of 2026-12-01 by the cat-internal-review-module skill.

#### Findings
- The inbox row is added to the context before the handler runs, so the first `SaveChanges` of the handler commits it. A handler that saves more than once, such as a service request that runs two commands that each save, and fails after the first save, leaves a saved row. The retry is skipped, and the rest of the work is lost without an error. The readme only says "in the same `SaveChanges` as the work". `CatInboxEndpointFilter.cs:48`, `CatMessageReceiver.cs:151` of `Cat.EventProcessor`, `ICatInboxStore.cs:23`, module readme chapter "Skip a repeated webhook" and line 35. Confirmed in the code.
- The endpoint filter never calls `SavePendingAsync`. A webhook endpoint that saves nothing, such as one that only calls a payment API or sends a mail, never saves its row, so every repeat runs the work again. The filter only logs an error. The receiver of `Cat.EventProcessor` got this save in the review of that module, the filter did not. `CatInboxEndpointFilter.cs:49`, module readme line 103. Confirmed in the code.
- The key of the table is the id alone, for every endpoint and every message type of the service. A provider that sends one event with one id to two webhook endpoints of the same service runs the first endpoint and answers the second with the repeat status, so its work never runs. `ModelBuilderExtensions.cs:21`, `EfCoreInboxStore.cs:27`, both `CatInbox.sql` files in `templates/`. Confirmed in the code.
- `DeleteOlderThanAsync` filters on `HandledAt`, which has no index, and deletes every matching row in one statement. On a big table the first cleanup scans the whole table, can run past the command timeout every night, and on SQL Server can take a lock on the table that blocks the inbox inserts of every handler. `EfCoreInboxStore.cs:57`, `ModelBuilderExtensions.cs:18`, both `CatInbox.sql` files in `templates/`. Suspected, a run on a big table would confirm it.
- `DeleteOlderThanAsync` passes the time on as it is. Npgsql only writes a `DateTimeOffset` with offset 0 to a `timestamp with time zone`, so a call with a local time, such as `DateTimeOffset.Now.AddDays(-30)`, throws on PostgreSQL every time. The XML doc and the module readme do not say that the time must be UTC. `EfCoreInboxStore.cs:57`, `ICatInboxStore.cs:42`. Suspected, an integration test on PostgreSQL would confirm it.
- The filter takes the id from the header or the argument without a check of its length. The column holds 128 characters, so an id that is longer makes the save fail on SQL Server and PostgreSQL. The endpoint answers an error to every delivery of that call, and the work never succeeds. SQLite has no limit, so the tests of a developer pass. `CatInboxEndpointFilter.cs:32`, `ModelBuilderExtensions.cs:22`. Confirmed in the code, suspected for the exact error.
- The module readme says that the second of two copies at the same moment fails on the key and answers an error. It does not say that the work of the second copy ran before that save, so a call to another service or a mail happens twice, and that the error is an unhandled exception with an error log. Module readme line 124, `CatInboxEndpointFilter.cs:49`. Confirmed in the code.
- The filter sees a failure only in an `IStatusCodeHttpResult` with a status of 400 or more. An endpoint that returns a typed union such as `Results<Ok, BadRequest>` hides the status, so a failed call logs the error "did not save its inbox row" by mistake. `CatInboxEndpointFilter.cs:61`. Suspected, a unit test with a typed union would confirm it.

#### Decided
- **A handler that saves more than once.** The module documents it. The owner chose this on 2026-12-01.
  - The XML docs of `ICatInboxStore` and the module readmes of `Cat.Inbox` and `Cat.EventProcessor` say that a handler saves once or in one transaction.
  - The claim of question 7 releases the row after a failed handling, so the retry runs. A handler that saved part of its work before it failed runs that part again on the retry. The readmes say this, with an example.
  - No transaction is opened for the handler, because the handler decides when to start one.
  - The owner first chose a log after a failure, for a row the first `SaveChanges` of the handler had committed. The claim of question 7 replaced it on 2026-12-01 (question 7.1), because the row is no longer saved by the handler.
- **A webhook endpoint that saves nothing.** The claim of question 7 saves the row before the work, so an endpoint that saves nothing, such as one that only calls a payment API, keeps its protection. After a success the filter calls `SavePendingAsync`, which saves the mark of the claim, as the receiver does. The owner chose this on 2026-12-01 (questions 2, 7.1 and 7.5).
  - The fix of question 8 is built in the same phase. Without it, a typed union such as `Results<Ok, BadRequest>` that returns a failure looks like a success, the filter marks the claim as handled, and the retry of the provider is skipped.
- **One id for two webhook endpoints.** The endpoint filter puts the route in front of the id, such as `POST /webhooks/refund|evt_123`, so two endpoints never share a row. The owner chose this on 2026-12-01.
  - The key of the table stays the id alone, so the route needs no change of the key.
  - The receiver of `Cat.EventProcessor` keeps the bare id of the bus. The `MessageId` of a bus message is unique per message, so the bus never had the bug, and a type in the key would make a renamed message class run its repeats again.
  - A long route and a long id together can pass 128 characters. The filter then hashes the key, see below.
  - After the upgrade, the rows of the old form no longer match, so a repeat of a call handled just before the deploy runs again. A renamed route does the same. The module readme says both.
  - A unit test with two endpoints and one id, and a line in the module readme.
- **The cleanup on a big table.** An index on `HandledAt` and a delete in batches, as the cleanup of `Cat.Outbox` does. The owner chose this on 2026-12-01.
  - `AddCatInbox` and both `CatInbox.sql` files in `templates/` get an index on `HandledAt`. A developer adds a migration, with the index only.
  - `DeleteOlderThanAsync` deletes the oldest rows first, in batches of 1000 like `DeleteChunkSize` of `EfCoreOutboxStore`, until a batch is not full, and returns the total. A batch stays far under the 5000 locks where SQL Server takes a lock on the whole table, so the inserts of the handlers keep running.
  - Each batch commits on its own, so a cleanup that stops halfway keeps its progress.
  - The signature of `DeleteOlderThanAsync` does not change.
  - Integration tests on SQL Server and PostgreSQL in `integrationtests/`, with more rows than one batch.
- **A time with an offset in the cleanup.** `DeleteOlderThanAsync` calls `ToUniversalTime()` on the time before the query, as the cleanup of `EfCoreOutboxStore` does. A local time then works on PostgreSQL too. The owner chose this on 2026-12-01.
  - An integration test on PostgreSQL in `integrationtests/` with a time that has an offset.
- **A webhook key longer than 128 characters.** When the key of the filter, the route and the id together, is longer than 128 characters, the filter stores `sha256:` followed by the SHA-256 of the key in hex, 71 characters. A key that fits stays as it is. The owner chose this on 2026-12-01.
  - With the route in front of the id, a key passes the limit far more often, because the route alone can hold 260 characters. Without the hash the save fails on SQL Server and PostgreSQL on every delivery, while the tests on SQLite pass.
  - The receiver of `Cat.EventProcessor` needs no hash, because a `MessageId` of Service Bus holds at most 128 characters.
  - A hashed row can no longer be read, but its `MessageType` still shows the route.
  - A unit test, and a line in the module readme.
- **Two copies at the same moment, and several instances.** The inbox claims the row before the work, as a lease per message, like the lease of `Cat.Outbox` for its sender. The owner chose this on 2026-12-01 (question 7 and its sub questions).
  - The filter and the receiver of `Cat.EventProcessor` save the row in a save of their own before the work, marked as running with an expiry time. A second copy fails on the insert, so the work never runs twice at the same moment.
  - After a success, the filter and the receiver change the tracked row to handled, so the next `SaveChanges` of the handler commits the mark with the work. A handler that saves nothing gets the mark from `SavePendingAsync` after a success. A store of a developer keeps the row tracked after the claim.
  - After a failed handling, also a cancelled one, the filter and the receiver release the row, so the retry runs. See the handler that saves more than once above.
  - While a claim runs, the filter answers `409 Conflict` to a copy, so the provider sends it again later.
  - While a claim runs, the receiver completes a copy with a `DeliveryCount` of 1, a duplicate send whose first delivery settles itself, and logs a warning with the id. A copy with a `DeliveryCount` of 2 or more is a redelivery after a crash or a lock that ran out, so the receiver takes over the claim and runs the work. A handler that runs longer than the SDK renews its lock, 5 minutes by default, runs twice at the same time, as it does without the inbox. The module readme says this.
  - A claim of the filter runs out after `claimDuration`, a new parameter of both overloads of `WithCatInbox`, 5 minutes by default. After a crash the repeats get `409 Conflict` until the claim runs out, and the next repeat takes over. An endpoint with slow work sets a longer claim, or a repeat runs the work at the same time. The receiver needs no expiry, because the bus tells it when to take over.
  - The table gets the columns of the claim, and `ICatInboxStore` and `ICatHandledMessages` get the methods to claim, take over and release. This breaks a store of a developer, and every developer adds a migration. Both `CatInbox.sql` files in `templates/`, the demo Order service and an upgrade chapter in the module readme follow.
  - The store works like the lease of `EfCoreOutboxStore`. A take over is one `ExecuteUpdateAsync`, so only one copy gets an affected row. The take over of the filter after the claim ran out checks the expiry inside that update, with `DateTimeOffset.UtcNow` in the query, so the clock of the database decides and instances whose clocks drift apart cannot both take it. The take over of the receiver on a redelivery has no condition on the time. The row that a claim inserts is detached when its save fails. The owner chose this on 2026-12-02.
  - A failed insert of a claim counts as lost only when the row exists afterwards. The store catches the `DbUpdateException` and reads the row. When it is there, a copy holds the claim. Otherwise the store throws the original exception, so the handling fails and is retried. Unlike the lease of the outbox, where every `DbUpdateException` counts as taken, a short database error then never answers `409` or completes a bus message. It works the same on every database, without `Cat.Db.Errors`. The owner chose this on 2026-12-02 (question 11).
  - Before a claim, the store checks the change tracker of the context. When other changes are pending, it throws an `InvalidOperationException` that names them and tells the developer to save them first or to put the inbox filter earlier. The save of the claim then never writes another change before the work runs. Only the filter can meet this, because the receiver starts a new scope for each message. A unit test, and a line in the module readme. The owner chose this on 2026-12-02 (question 12).
  - A release keeps the row and sets its expiry to one fixed time long gone, like `ReleasedAt` of `EfCoreOutboxStore`. A row that the save of the handler already marked as handled goes back to running, so the retry is not skipped. The retry fails on the insert, reads the row and takes it over. A released row stays until the cleanup. The owner chose this on 2026-12-02 (question 13).
  - Each claim carries a holder token. A release and a mark only touch a row that still carries their own token, as `ReleaseLeaseAsync` of the outbox only releases its own lease. A copy whose lock ran out and that fails later then cannot release the claim of the redelivery that took over. The owner chose this on 2026-12-02 (question 13).
  - The take over reports whether it took a released row or a claim that ran out or was held by another delivery. The fixed release time tells them apart. Phase 2 counts the first as `retried` and the second as `taken_over`. The owner chose this on 2026-12-02 (question 13.1).
  - A handler that the receiver runs in a new scope, through `ICatServiceRequestProcessor`, saves its work in another context. The mark then cannot ride on the save of the handler, and `SavePendingAsync` saves it after the success. A crash between the two saves runs the work again. The module readme of `Cat.EventProcessor` says this, and that `ICatCurrentScopeCommandProcessor` keeps the work and the mark in one save. The owner chose this on 2026-12-02.
  - The module readme replaces "the second one fails on the key and answers an error" with the claim, and shows a crash with the `409` answers.
  - Unit tests for each case, and integration tests on SQL Server and PostgreSQL in `integrationtests/` for the claim, the take over, the release and the mark in the save of the handler.
- **A failure inside a typed union.** `IsFailure` of the filter also reads the result inside an `INestedHttpResult`, which every `Results<...>` type implements. The owner chose this on 2026-12-01.
  - With the claim of question 7 the filter uses `IsFailure` to choose between the mark and the release. A failure hidden in a union would mark the claim as handled, so the retry of the provider gets the repeat status and the work is lost.
  - A unit test with a typed union for a success and for a failure.
- **An integration test on the tables of the templates.** `InboxTemplateTableIntegrationTests` in `integrationtests/Shared/`, with a class for SQL Server and one for PostgreSQL, like `OutboxTemplateTableIntegrationTests`. The owner chose this on 2026-12-01, and moved it from phase 2 to this phase.
  - It creates the table from each `CatInbox.sql` in `templates/` and runs the store on it: the claim, the take over, the release, the mark and the cleanup.
  - It checks that the copy in `cat-service` equals the one in `cat-inbox-table`.
  - This phase changes the tables, with the columns of the claim and the index on `HandledAt`, so the test guards that change. Until now nothing compared the files with the model of `AddCatInbox`.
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
Review of 2026-12-01 by the cat-internal-review-module skill.

#### Findings
- A skipped repeat leaves no trace. The filter answers the repeat status with no log, and the receiver of `Cat.EventProcessor` completes the message with no log and no own tag on its meter. A developer cannot see how often a provider or the bus delivers twice, or that a wrong id makes the inbox skip real work. `CatInboxEndpointFilter.cs:45`, `CatMessageReceiver.cs:148` of `Cat.EventProcessor`. Confirmed.

#### Decided
- **A repeat gets a log and a counter, with the outcome as a tag.** The owner chose this on 2026-12-01.
  - The outcomes come from the claim of phase 1: `skipped` for a handled row, `busy` while a claim runs, `retried` for a take over of a released row after a failure, and `taken_over` for a claim that ran out or was held by another delivery, after a crash or a lock that ran out.
  - Logs: a skip and a retry at debug level, a busy answer at information level, a take over as a warning, because a handling crashed. The completed duplicate keeps the warning of phase 1.
  - The filter gets a meter `Cat.Inbox` with a counter `cat.inbox.repeats`, with the route and the outcome (`skipped`, `busy`, `retried`, `taken_over`) as tags. The name `Inbox` goes in `CatTelemetryNames` of `Cat.Telemetry`.
  - The receiver of `Cat.EventProcessor` adds the tag `cat.event_processor.inbox` (`skipped`, `busy`, `retried`, `taken_over`) to its counter `cat.event_processor.messages`, so the bus needs no new instrument.
  - The owner added `retried` on 2026-12-02 (question 13.1 of phase 1).
  - Unit tests, and a chapter in the module readmes of `Cat.Inbox` and `Cat.EventProcessor`.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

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

# Plans for `Cat.Sql.Cdc` <!-- omit in toc -->  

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
Review of 2026-12-03 by the cat-internal-review-module skill.

#### Findings
- **With `Cat.Outbox` in the same service, every change is lost.** `CatMessagingChangeSink` publishes with `ICatMessageSender` in a new scope. `AddCatOutbox` swaps the sink of the sender for the outbox, so the message only becomes a row in the context, and nothing in that scope calls `SaveChanges`. The store logs a warning that the message was never saved, the reader takes the change as sent and saves its position. The change never reaches the bus and is never read again. The module readme says the sink "does not use an outbox", and the `cat-add-cdc` skill does not warn. `CatMessagingChangeSink.cs:50` to `:52`, `ServiceCollectionExtensions.cs:27` and `:28` and `EfCoreOutboxStore.cs:64` of `Cat.Outbox`, module readme line 172. Confirmed in the code.
- **One change that always fails blocks its table forever, and the changes before it are sent again every second.** The reader sends a batch one change at a time and saves the position only at the end. A mapping that throws, such as `(Guid)change.Keys["Id"]!` on a table without key columns, a message that is too big for the bus, or a typed message with another id stops the batch at that change. Every round then sends the changes in front of it again, up to 999 with the defaults, once per `PollInterval`. The changes behind it never go out. The health check stays `Degraded`, never `Unhealthy`, and the log names the table but not the change. `CatCdcTableReader.cs:91` to `:99`, `CatCdcService.cs:89` to `:95`, `CatCdcHealthCheck.cs:23`, module readme line 194. Confirmed in the code.
- **Two instances can take turns on one batch and never save it.** The claim is renewed only at the start of a round. A round that takes longer than `ClaimLease` lets the second instance claim the table and read the same batch. The first then fails to save, waits, and claims again when the lease of the second runs out, so the second fails too. Both send the same changes over and over, mixed in time, and the position may never move. 1000 sends of 30 ms each already take the 30 seconds of the default lease, and a backlog after an outage gives full batches. The module readme promises order per table and that only the owner reads. `CatCdcTableReader.cs:48` and `:106`, `SqlServerCdcDatabase.cs:96` and `:128`, module readme lines 193 and 199 to 200. Confirmed in the code, the timing in production is suspected.
- **The messages of the sink carry no token.** The sink uses `ICatMessageSender`, which asks for the token of the current user. A background loop has no user, so the message goes out without a token. A receiver with a policy on the message type dead letters every change as `Unauthorized`. `CatMessagingChangeSink.cs:51`, `Cat.Messaging` readme line 219, `Cat.EventProcessor` readme lines 464 to 466. Confirmed in the code and the docs.
- **A second `AddCatSqlCdc` call drops the tables of the first.** Each call registers its own settings and table list with `AddSingleton`, so the last one wins, while `AddHostedService` adds the reader once. A service that adds its tables in two extension methods reads only the tables of the last call, with no error and no log. `ServiceCollectionExtensions.cs:36` to `:40`. Confirmed in the code.
- **Every table without a mapping, in every service, sends to one topic.** `CatCdcChangeMessage` has the fixed name `cat-sql-cdc-change`. Its `Table` holds only the capture instance, such as `dbo_Item`, which two databases can both have. A subscriber gets the changes of every service that uses the default message and cannot tell them apart. `CatCdcChangeMessage.cs:12` and `:18`, module readme line 149. Confirmed in the code.
- **Settings that break the reader pass the startup check.** Only `BatchSize` below 1 is checked. A `PollInterval` of zero or less runs the loop without a pause, with about six database calls per round. A `ClaimLease` of zero or less lets every instance claim the table on every round, so they all read and send the same changes. A `BatchSize` above half of `int.MaxValue` throws an `OverflowException` on every round instead of at startup. `ServiceCollectionExtensions.cs:31`, `CatCdcService.cs:97`, `SqlServerCdcDatabase.cs:100` and `:202`. Confirmed in the code.
- **The sink is called in parallel, and the docs do not say so.** The service runs one loop per table on the thread pool, and all loops share one sink. The XML doc of `ICatChangeSink` and the chapter "Write your own sink" do not say that `SendAsync` runs at the same time for two tables. A sink of the developer with a plain list or a held connection breaks when the service captures a second table. `CatCdcService.cs:38` to `:40`, `ICatChangeSink.cs:6` to `:19`, module readme lines 174 to 188. Confirmed in the code, the harm depends on the sink.
- **A column type the client cannot read may block the table.** The reader reads every column with `reader[i]`. A column of type `geography`, `geometry` or `hierarchyid` needs `Microsoft.SqlServer.Types`, which the module does not reference, so the read may throw on every round. `SqlServerCdcDatabase.cs:236`. Suspected.

#### Decided
- **The sink sends past the outbox.** `Cat.Messaging` gets a public sender that builds the message like `ICatMessageSender` and gives it straight to `ICatMessageTransport`, never to `ICatOutgoingMessageSink`. `CatMessagingChangeSink` uses it, so a service with `Cat.Outbox` no longer loses its changes. The change table and the position of the reader already do the work of an outbox: a failed send is read again with the same message id. A unit test runs the sink with the outbox on, and both module readmes say the sink does not use the outbox, and why. The owner decided this on 2026-12-03.
- **A failing change no longer repeats the ones before it, and it is retried with a growing wait.** The reader saves its position after each change it sent. Saving every few changes instead is a detail for the build, if one save per change proves too slow. A change that fails is tried again with a growing wait, not on every `PollInterval`. After `MaxAttempts` the reader logs an error with the LSN and the message id of the change, and the table turns `Unhealthy`. It keeps trying, so the table goes on by itself when the bus is back or a fixed mapping is deployed. A setting such as `OnPoisonChange` picks `Stop`, the default, or `Skip`, which logs the change and moves past it. A bus that is down never skips a change by default. Unit tests cover both cases, and a chapter in the module readme explains the settings. The owner decided this on 2026-12-03.
- **The claim is renewed during the round.** The reader renews its claim after each saved change, and at least every half of `ClaimLease`, also while it waits to retry a change. When a renewal fails, the reader stops the round at once, so another instance takes over from the last saved change. With the save per change, at most one change is sent twice, with the same message id. This keeps the order per table that the module readme promises, also with the default values. A unit test covers it, an integration test runs two instances with a slow sink, and the module readme says when the claim is renewed. The owner decided this on 2026-12-03.
- **A setting picks the token of the sink.** `AddCatSqlCdcMessaging` gets an option, such as `Token`, with `None` as the default and `System` as the choice. With `System`, the sender of the sink asks `ICatTokenProvider` for the system token at the moment of the send, so it is fresh. Startup fails when `System` is chosen and no `ICatTokenProvider` is registered. A developer without authorization on the receiver keeps today's behavior after an upgrade. Unit tests cover both values, and the module readme and the `cat-add-cdc` skill say when to choose `System`. The owner decided this on 2026-12-03.
- **A second `AddCatSqlCdc` call adds its tables.** Every call adds to one shared list, and the settings and the reader are registered once, like `AddCatEventProcessor` and `AddCatScheduling`. A capture instance that two calls add throws at startup and names the table. Unit tests cover it, and the XML doc and the module readme say a developer can add tables next to each feature. The owner decided this on 2026-12-03.
- **The default message names its source, and the readme says it shares one topic.** `CatCdcChangeMessage` gets a property `Source` next to `Table`. It holds the name of the database by default, and a setting lets the developer choose it, so two databases with the same name can still be told apart. The module readme says that every default message of every service goes to the one topic `cat-sql-cdc-change`, and that a mapping to a message type of its own gives a topic of its own. A test covers `Source`. The owner decided this on 2026-12-03.
- **Every setting is checked at startup.** `PollInterval` and `ClaimLease` must be longer than zero, and `ClaimLease` at least twice `PollInterval`, so the owner of a table never loses its claim between two rounds. `BatchSize` must be between 1 and a sane maximum, such as 100,000. The new settings of the retry get the same checks: `MaxAttempts` at least 1 and a retry wait longer than zero. A wrong value stops the host with a message that names the setting. The rules only stop values that break the reader, not a setup that works. Unit tests cover each rule, and the settings table of the module readme lists them. The owner decided this on 2026-12-03.
- **The docs say the sink is called in parallel.** The XML doc of `ICatChangeSink` and the chapter "Write your own sink" of the module readme say that `SendAsync` runs at the same time for different tables, and one call at a time, in order, within one table. A sink must be thread safe. The service takes no lock, so a table that waits on a failing change does not hold up the others. The owner decided this on 2026-12-03.
- **A column the client cannot read is read as its bytes.** An integration test captures a table with a `geography` and a `hierarchyid` column. When it shows that the read fails without `Microsoft.SqlServer.Types`, the reader reads `geography`, `geometry` and `hierarchyid` as their raw bytes, which the message carries as base64. A receiver turns them back with `Microsoft.SqlServer.Types`. The module readme names the types and their format, and says a developer can leave such a column out with `@captured_column_list`. The owner decided this on 2026-12-03.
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
Review of 2026-12-03 by the cat-internal-review-module skill.

#### Findings
- **The module readme gives no way out of a gap, and says nothing about a schema change.** `Fail` stops the table and the readme says "you decide what to do", without the steps. The only ways on are to restart with `SkipToOldest`, or to change the row in `catcdc.Position` by hand. A schema change of a captured table is not covered: new columns are not captured, and disabling and enabling capture gives a gap. Module readme lines 202 to 205. Confirmed in the docs.
- **A table that falls behind is hard to alert on.** The module has a counter of changes and one of errors, but no metric for the lag, such as the age of the last change sent. A table stuck behind a failing change stays `Degraded` for good. The module readme names the meter but not its instruments, and the `cat-add-cdc` skill sets up no health check or alert. `CatCdcTelemetry.cs:19` and `:22`, `CatCdcHealthCheck.cs:23`, module readme line 217. Confirmed in the code.
- **There is no script for the position table.** The reader creates the schema `catcdc` and its table at startup, so the connection of the service needs the right to create a schema. A database first developer gets no script in `templates/` to create it up front. A SQL project that removes objects it does not know may drop the table at the next deploy. `SqlServerCdcDatabase.cs:48` to `:60`, module readme line 124. Confirmed in the code, the drop is suspected.
- **The claim is not released at shutdown.** A stopped instance keeps its claim until `ClaimLease` runs out, so every rolling deploy pauses each table for up to 30 seconds. `CatCdcService.cs:78` to `:81`. Confirmed in the code.
- **The connection string only comes from `CatSqlCdc:ConnectionString`.** A service that keeps its connection string in `ConnectionStrings` has to copy it. The demo builds a second configuration to do it. `ServiceCollectionExtensions.cs:25` and `:26`, `ChangeCaptureExtensions.cs:31` to `:35` of the demo. Confirmed in the code.
- **The first start always reads the whole change table.** A developer who adds a table that has had capture on for a while sends every change still in the change table, up to three days with the default retention. There is no setting to start at the newest change. `CatCdcTableReader.cs:62` to `:66`, module readme line 196. Confirmed in the code, the behavior is documented.

#### Decided
- **The module readme gets a chapter on a gap and a schema change.** After a gap, a developer restarts with `SkipToOldest` or sets the row of the table in `catcdc.Position`, and the chapter gives the SQL. For a schema change, the developer creates a second capture instance, such as `dbo_Order_v2`, switches `AddTable` to it, and removes the old instance when the reader has passed it. A change seen by both instances gets the same message id, because `CatChange.MessageId` is made from the LSN, the sequence value and the operation, not from the capture instance (`CatChange.cs:58`). So the bus or the receiver drops the overlap. The `cat-add-cdc` skill gets a step that points to the chapter. There is no reset call in the API. The owner decided this on 2026-12-03.
- **A lag gauge per table, the instruments in the readme and the health check in the skill.** A gauge per table shows how far the reader is behind: the age of the oldest change that is not sent yet, and zero when the reader has caught up. So a table without changes does not look late. A developer alerts on it for a table that is slow but does not fail. A table that fails is covered by the retry of phase 1, which makes it `Unhealthy` after `MaxAttempts`. The module readme lists every instrument with its unit and tags, and the `cat-add-cdc` skill adds `AddCatSqlCdcHealthCheck`. A unit test covers the gauge. The owner decided this on 2026-12-03.
- **A `cdcposition-table` template item.** It adds the schema `catcdc` and the table `catcdc.Position` to `ServiceName.Database`, in the same shape as `jobrun-table`: the table under `Tables/` and a script under `Scripts/`. It is for SQL Server only, because change data capture is a feature of SQL Server and the module has no PostgreSQL counterpart. The reader still creates the table when it is missing, so code first keeps working. A database first service then needs no right to create a schema, and its deploy knows the table. A template test covers it, `templates/README.md` gets a row, and the module readme and the `cat-add-cdc` skill name the item. The owner decided this on 2026-12-03.
- **The claim is released at shutdown.** When the host stops, the reader ends the send in progress and clears `ClaimedBy` of the tables it holds, so another instance takes over at its next poll. The release runs with its own short timeout, not with the cancelled stop token. When it fails, the lease runs out as before. A change that was sent but not saved is sent again by the next owner with the same message id. A unit test covers it, and an integration test with two instances shows the takeover. The owner decided this on 2026-12-03.
- **A setting `ConnectionStringName`.** When `CatSqlCdc:ConnectionString` is empty, the reader reads `ConnectionStrings:<name>`, which is where a service and Aspire keep their connection strings. Startup fails when neither gives a value, and the message names both keys. There is no overload with an `Action<CatCdcSettings>`, so the settings still come from one place when several calls add tables. A unit test covers it, and the settings table of the module readme lists it. The demo drops its second configuration in `ChangeCaptureExtensions.cs` of Inventory. The owner decided this on 2026-12-03.
- **A setting `StartAt`.** `Oldest` stays the default. `Newest` makes the reader save the latest LSN of that moment as the position of a table, so it sends only the changes made after that first start. It only counts for a table without a saved position, so a restart or a deploy never skips a change, and an upgrade behaves as before. A unit test and an integration test cover it, and the module readme lists it. The owner decided this on 2026-12-03.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

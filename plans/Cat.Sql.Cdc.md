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
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 1-->
#### Question 1
With `Cat.Outbox` in the same service, the sink of `Cat.Sql.Cdc.Messaging` loses every change. What do we do?
- **Send past the outbox.** The sink gives the message straight to the transport, through a sender of `Cat.Messaging` that never uses the outbox, such as a new `ICatDirectMessageSender`. Costs a new public type in `Cat.Messaging`, a unit test with the outbox on and a line in both module readmes.
- **Fail at startup.** The sink throws when the outbox is registered. Costs little, but a service with both modules cannot use the sink at all.
- **Save the outbox scope.** The sink calls the outbox store to save the row. Costs a reference from the sink to `Cat.Outbox`, which forces the module on a developer who does not use it, and the message is sent later by the outbox, after the position moved.

Recommendation: send past the outbox. The position of the reader is already the safety net, so the outbox adds nothing here, and a developer can keep both modules.
<!-- region end: Question 1-->

<!-- region start: Question 2-->
#### Question 2
One change that always fails blocks its table, and the changes in front of it are sent again every round. What do we do?
- **Save after each change, and park a change that keeps failing.** The reader saves the position after every change, or every few changes, so a failure no longer repeats the ones before it. After a set number of tries, such as `MaxAttempts`, the reader logs an error with the LSN and the message id, counts it in a metric, and either stops the table (the default) or skips the change, by a setting like `OnRetentionGap`. Costs a setting, a save per change or per small group, unit tests and a chapter in the module readme.
- **Only save more often and log the change.** The position moves up to the failing change and the log names it. The table still waits on that change forever. Costs a small change and a test.
- **Leave it.** A developer fixes the mapping or the sink and restarts. Costs nothing, but the bus gets the same changes again every second until then, and nothing tells the developer which change it is.

Recommendation: save after each change and park a change that keeps failing. The default still stops the table, so no change is lost without the developer knowing, and the log points to the change.
<!-- region end: Question 2-->

<!-- region start: Question 3-->
#### Question 3
A round that takes longer than `ClaimLease` lets two instances take turns on the same batch. What do we do?
- **Renew the claim during the round.** The reader renews the claim after each change, or every half of `ClaimLease`, and stops the round at once when the renewal fails. Costs a few more database calls, a unit test and a line in the module readme. An integration test with a slow sink and two instances shows it.
- **Check that a round fits the lease.** Stop the round when half of `ClaimLease` has passed and save what was sent. Costs little and goes well with question 2, but a single slow send can still pass the lease.
- **Only document it.** The module readme says to keep `ClaimLease` far above the time of a full batch. Costs a line, but the default values already come close.

Recommendation: renew the claim during the round. It is how `Cat.Outbox` and `Cat.Scheduling` keep their lease, and it keeps the promise of the module readme with the default values.
<!-- region end: Question 3-->

<!-- region start: Question 4-->
#### Question 4
The messages of the sink carry no token, so a receiver with a policy dead letters them. What do we do?
- **Send as the system.** The sink uses `ICatSystemMessageSender`. Costs a registered `ICatTokenProvider` that gives a system token, which the sender then requires, a line in the module readme and in the `cat-add-cdc` skill.
- **A setting for the subject.** `AddCatSqlCdcMessaging` takes an option, with no token as the default and the system as the choice. Costs a setting and a test, and a developer keeps today's behavior.
- **Only document it.** The module readme says the messages carry no token, so the receiver sets `AllowAnonymous` on the message type. Costs a line.

Recommendation: a setting for the subject. A developer without a token provider keeps working, and one with authorization on the receiver gets a token by choice.
<!-- region end: Question 4-->

<!-- region start: Question 5-->
#### Question 5
A second `AddCatSqlCdc` call drops the tables of the first without an error. What do we do?
- **A second call adds its tables, like `AddCatEventProcessor` and `AddCatScheduling`.** Every call adds to the same list, and a table that two calls add throws at startup. The settings are read once. Costs a change in the registration, unit tests and a line in the XML doc and the module readme.
- **A second call throws.** Costs little, but a developer cannot add a table next to its feature.

Recommendation: a second call adds its tables. It is how the other modules work since the review of `Cat.Scheduling`.
<!-- region end: Question 5-->

<!-- region start: Question 6-->
#### Question 6
Every table without a mapping, in every service, sends `CatCdcChangeMessage` to the one topic `cat-sql-cdc-change`. What do we do?
- **Document it and add the source.** The module readme says that all default messages share one topic and that a mapping gives a topic of its own. The message gets the name of the database next to `Table`. Costs a property, a test and a few lines.
- **A topic name per table.** `AddTable` takes a topic name for the default message. Costs a change in the sink and in `Cat.Messaging` to send a type to a name it does not resolve itself.
- **Only document it.** Costs a few lines.

Recommendation: document it and add the source. A receiver can then tell the changes apart, and the typed mapping stays the way to get a topic of its own.
<!-- region end: Question 6-->

<!-- region start: Question 7-->
#### Question 7
Some settings that break the reader pass the startup check. What do we do?
- **Check them at startup.** `PollInterval` and `ClaimLease` must be longer than zero, `ClaimLease` at least twice `PollInterval`, and `BatchSize` at most a sane limit, such as 100,000. Costs a few checks, unit tests and the rules in the table of settings in the module readme.
- **Only the values that are always wrong.** Zero or less for both times. Costs less, and leaves the relation between the two times to the developer.

Recommendation: check them at startup. `Cat.Outbox` checks its settings the same way, so a typo stops the host before it hammers the database.
<!-- region end: Question 7-->

<!-- region start: Question 8-->
#### Question 8
The sink is called in parallel for two tables, and the docs do not say so. What do we do?
- **Document it.** The XML doc of `ICatChangeSink` and the chapter "Write your own sink" say that `SendAsync` runs at the same time for different tables, and in order within one table. Costs two lines and a regenerated page.
- **Call the sink one table at a time.** The service takes a lock around each send. Costs throughput for every developer to protect a few.

Recommendation: document it. The sink of `Cat.Sql.Cdc.Messaging` is already safe, and a developer can lock in their own sink when they need to.
<!-- region end: Question 8-->

<!-- region start: Question 9-->
#### Question 9
A column of type `geography`, `geometry` or `hierarchyid` may make every read of its table fail. An integration test with such a column confirms it. What do we do?
- **Test it, and skip what cannot be read.** Add the integration test. When it fails, the reader reads such a column as its bytes, or leaves it out, and the module readme says so. Costs a test and a small change in the reader.
- **Test it and document it.** The module readme names the types and says to capture the table without those columns, with `@captured_column_list`. Costs a test and a line.
- **Leave it.**

Recommendation: test it, and skip what cannot be read. One spatial column should not stop a whole table.
<!-- region end: Question 9-->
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
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 10-->
#### Question 10
The module readme gives no way out of a gap and says nothing about a schema change. What do we add?
- **A chapter with the steps.** How to go on after a gap, with `SkipToOldest` or by setting the row in `catcdc.Position`, and how to change the schema of a captured table with a second capture instance and `AddTable` for the new name. The message id stays the same for a change seen by both instances, so a receiver drops the overlap. Costs a chapter and a line in the `cat-add-cdc` skill.
- **The chapter and a reset call.** A method that moves the position of a table to the oldest or the newest change. Costs a public API, a test and the chapter.
- **Leave it.**

Recommendation: a chapter with the steps. A gap and a schema change are rare, and the steps fit in a few lines.
<!-- region end: Question 10-->

<!-- region start: Question 11-->
#### Question 11
A table that falls behind is hard to alert on. What do we add?
- **A lag gauge and the names in the readme.** A gauge with the age of the last change sent per table, the instrument names in the module readme, and a step in the `cat-add-cdc` skill that adds the health check. Costs a gauge, a test and a few lines.
- **Also unhealthy after a while.** The health check turns `Unhealthy` when a table fails for longer than a setting. Costs a setting and a test on top of the first option.
- **Only the names in the readme.** Costs a few lines.

Recommendation: a lag gauge and the names in the readme. A developer can alert on the gauge, and with question 2 a change that keeps failing already stops the table and makes it unhealthy.
<!-- region end: Question 11-->

<!-- region start: Question 12-->
#### Question 12
There is no script for the position table, so the service needs the right to create a schema. What do we add?
- **A template item and a line in the readme.** A `cat-cdc-position-table` item in `templates/` with the `CREATE` of the schema and the table, for SQL Server only, and the module readme names it. The reader still creates the table when it is missing. Costs a template, a template test and a row in `templates/README.md`.
- **The SQL in the module readme.** Costs a code block, and a developer copies it.
- **Leave it.**

Recommendation: a template item and a line in the readme. It is how the outbox, the inbox and the scheduler give their tables to a database first service.
<!-- region end: Question 12-->

<!-- region start: Question 13-->
#### Question 13
A stopped instance keeps its claim until `ClaimLease` runs out. Do we release it at shutdown?
- **Release it.** At stop the reader clears `ClaimedBy` of the tables it holds, so another instance takes over at its next poll. Costs a database call at stop, a unit test and an integration test.
- **Leave it.** A pause of up to 30 seconds per deploy. Costs nothing.

Recommendation: release it. It is one call and it removes the pause from every rolling deploy.
<!-- region end: Question 13-->

<!-- region start: Question 14-->
#### Question 14
The connection string only comes from `CatSqlCdc:ConnectionString`. Do we add another way?
- **A connection string name.** A setting `ConnectionStringName` that reads from `ConnectionStrings` when `ConnectionString` is empty. Costs a setting and a test.
- **An overload with an `Action<CatCdcSettings>`.** The developer sets any value in code. Costs an overload and a test.
- **Leave it.**

Recommendation: a connection string name. It fits how a service and Aspire already store their connection strings, and the demo can drop its workaround.
<!-- region end: Question 14-->

<!-- region start: Question 15-->
#### Question 15
The first start always reads the whole change table. Do we add a setting to start at the newest change?
- **A setting `StartAt`.** `Oldest` is the default, `Newest` starts at the current position of the log. It only counts when the table has no position yet. Costs a setting, a test and a line in the module readme.
- **Leave it.** The behavior is documented.

Recommendation: a setting `StartAt`. A developer who adds capture to an existing table can choose not to replay three days of changes.
<!-- region end: Question 15-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

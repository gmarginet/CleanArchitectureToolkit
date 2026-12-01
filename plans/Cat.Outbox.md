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
- [Phase 2](#phase-2)
<!-- region end: Phases-->

<!-- region start: Phase 1-->
## Phase 1

**Kind:** fix

### Description
<!-- region start: PhaseDescription-->
Review of 2026-12-01 by the cat-internal-review-module skill.

#### Findings
1. **A message sent after the last save is dropped without a word.** With the outbox on, every send of the service only adds a row to the context, and nothing saves it unless a later `SaveChanges` runs. No error, no log. The readme of `Cat.Messaging` says an event subscriber may send when it does not need the guarantee, but with the outbox on that message is not sent at all. Confirmed for the code path, suspected for the event subscriber timing.
   - `modules/Cat.Outbox/Cat.Outbox/OutboxMessageSink.cs:25`, `modules/Cat.Outbox/Cat.Outbox.EFCore/EfCoreOutboxStore.cs:35`, `modules/Cat.Messaging/README.md:299`, `modules/Cat.Outbox/README.md:114`.
2. **A zero or negative `LeaseDuration` lets every instance send.** The options do not check `LeaseDuration` and `MaxRetryDelay`. A lease of zero runs out at once, so two instances take turns on the lease and both send the same rows. A `MaxRetryDelay` of zero tries a failing message every poll, so a short outage of the bus marks every message as failed after about 75 seconds. Confirmed.
   - `modules/Cat.Outbox/Cat.Outbox/Extensions/ServiceCollectionExtensions.cs:35`, `modules/Cat.Outbox/Cat.Outbox.EFCore/EfCoreOutboxStore.cs:240`, `modules/Cat.Outbox/Cat.Outbox/OutboxSender.cs:163`.
3. **The cleanup deletes every old row in one statement.** On a big table, such as the first run after months, the `DELETE` can run past the command timeout and roll back. Every next run does the same, so the table never shrinks. A long delete can also block the inserts of the command handlers. Suspected.
   - `modules/Cat.Outbox/Cat.Outbox.EFCore/EfCoreOutboxStore.cs:220` and `:227`.
4. **The XML docs promise that two instances never send the same row.** The lease does not stop a send that runs longer than `LeaseDuration`, and a crash between the send and `MarkSentAsync` sends a row twice. The module readme says so, the XML docs do not. Confirmed.
   - `modules/Cat.Outbox/Cat.Outbox.Abstractions/ICatOutboxStore.cs:115`, `modules/Cat.Outbox/Cat.Outbox/OutboxSender.cs:18`, `modules/Cat.Outbox/Cat.Outbox.EFCore/CatOutboxLease.cs:5`.
5. **No index on `FailedAt`.** `GetFailedAsync` and `DeleteFailedOlderThanAsync` filter on `FailedAt`, which no index covers, so they read the whole table with all the kept sent rows. Suspected, it depends on the size of the table.
   - `modules/Cat.Outbox/Cat.Outbox.EFCore/ModelBuilderExtensions.cs:29`, the two `CatOutbox.sql` files of `templates/Cat.Templates/content/items/outbox-table/`.
6. **The order of one key rests on the clock of the app.** `CreatedAt` comes from the clock of the instance that stored the row, and nothing breaks a tie. Two rows of one session with the same time can go in any order, and a failing one does not hold back its twin. Two instances whose clocks drift apart can swap the rows of one session. Suspected.
   - `modules/Cat.Outbox/Cat.Outbox.EFCore/EfCoreOutboxStore.cs:40`, `:70` and `:79`.
7. **The log of a row that cannot be read does not name the message.** The readme says that the log of a failed row names the `Id`, the `MessageId` and the `EntityName`. The log of a read error only names the `Id` and the error. Confirmed.
   - `modules/Cat.Outbox/Cat.Outbox/OutboxSender.cs:118`, `modules/Cat.Outbox/README.md:152`.

#### Decided
- **A message sent after the last save (finding 1).** The EF Core store checks, when its scope ends, for outbox rows that are added but not saved. It logs a warning with the `MessageId` and the `EntityName` of each row. The warning says that this is expected when the request failed, and otherwise a message that was sent after the last save. It is a warning and not an error, because a request that fails on purpose also leaves its message unsaved, and that is right. The store is disposed before the `DbContext` it depends on, so the check still sees the rows. Two tests cover a row that is saved and a row that is not.
  - The readme of `Cat.Outbox` gets a chapter on where to send from: before the last `SaveChanges` of the scope, and what a Dapper handler or a handler that only publishes must do.
  - The readme of `Cat.Messaging` stops saying that an event subscriber can send without the guarantee.
- **The check of the options (finding 2).** `AddCatOutbox` gets two `Validate` rules: `LeaseDuration` and `MaxRetryDelay` must both be longer than zero. No minimum and no comparison with `PollInterval`, so every setup that works still starts. A unit test covers both rules.
- **The cleanup of a big table (finding 3).** `DeleteOlderThanAsync` and `DeleteFailedOlderThanAsync` of the EF Core store delete in chunks of at most 1000 rows per statement, until no row is left, and return the total. The chunk size is a constant, not a setting, and a test can lower it. `ICatOutboxStore` does not change. An integration test on SQL Server and on PostgreSQL deletes more rows than one chunk. The module readme gets a line about it.
- **The promise of the XML docs (finding 4).** The XML docs of `ICatOutboxStore`, `OutboxSender` and `CatOutboxLease` say that the lease keeps the instances apart in normal work, and that a row can still go twice after a crash or a send longer than `LeaseDuration`. The receiver handles that with an inbox. The code does not change.
- **An index for the failed rows (finding 5).** A plain index on `FailedAt`, not a filtered one, so the model stays the same for SQL Server and PostgreSQL. It is needed because the chunked delete of finding 3 would scan the whole table for every chunk. It goes in `AddCatOutbox()` and in both `CatOutbox.sql` files of the template `cat-outbox-table`, only in the `CREATE` statements until `v1.0.0`. The demo gets a migration, and the upgrade chapter of the module readme gets a line about it.
- **The order of one key (finding 6).** The rows get a sequence column that the database fills at insert, an identity column, and the pending query orders the rows of one key by it instead of by `CreatedAt`. The owner prefers this to a counter in the process, because the order then comes from the database and not from a clock.
  - The first build step is an integration test on SQL Server and on PostgreSQL that adds several rows of one session in one `SaveChanges` and checks that the sequence follows the order in which they were added. EF Core inserts such rows in one batch, and SQL Server does not promise that the identity values of a `MERGE` follow the order of the rows.
  - When the test passes, the sequence column goes ahead. It touches the model, both `CatOutbox.sql` files of the template, the demo migration, the integration tests and the upgrade chapter. A non key identity column needs `UseIdentityColumn()` on SQL Server and `UseIdentityByDefaultColumn()` on PostgreSQL, so the model checks which database it runs on.
  - When the test fails, the fallback is decided: no sequence column. The EF Core store gives each row a `CreatedAt` of at least 1 microsecond after the last one it gave out in the process, with a unit test. No change to the schema.
  - Either way, the module readme says that the order holds for the rows of one request, and that two requests whose transactions overlap can go out in either order.
- **The log of a row that cannot be read (finding 7).** The log names the `Id`, the `MessageId` and the `EntityName`, as the module readme says for every failed row. The values come from `item.Message`, which the store fills before it reads the broken part. For a store of a developer the values can be empty, as the XML doc of `CatOutboxItem.Message` says. The unit test of a row that cannot be read checks the log.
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
1. **The sender has a fixed top speed.** It waits `PollInterval` after every round, also after a full batch. With the defaults that is 50 messages every 5 seconds, so at most about 10 messages a second for the whole service, because only one instance sends. A burst of 10,000 messages takes about 17 minutes, and a steady load above that speed grows the table forever. The readme does not name the limit. Confirmed.
   - `modules/Cat.Outbox/Cat.Outbox/OutboxSender.cs:52` and `:69`, `modules/Cat.Outbox/README.md:188`.
2. **No metric shows that the sender stopped.** The meter only counts the messages that the sender handled. When every round fails, such as after an upgrade without the new columns, or when the sender holds the lease but hangs in a send, nothing is counted, so an alert on `failed` never fires. Only an error log per round shows it. Confirmed.
   - `modules/Cat.Outbox/Cat.Outbox/CatOutboxTelemetry.cs:33`, `modules/Cat.Outbox/Cat.Outbox/OutboxSender.cs:64`, `modules/Cat.Outbox/README.md:192`.

#### Decided
- **The speed of the sender (finding 1).** The sender starts the next round at once after a full batch in which every message was sent. After a batch with a failure, or a batch that was not full, it waits `PollInterval` as before. That keeps it from hammering a bus that is down, where every message of a full batch fails. The messages of a batch still go one after the other, so the order of a key does not change. Two unit tests cover a full batch that was sent and a full batch with a failure. The module readme names the speed and how to raise it with `BatchSize` and `PollInterval`.
- **A sign that the sender stopped (finding 2).** The meter `Cat.Outbox` gets the observable gauge `cat.outbox.round.age`: the seconds since the last round of this instance that ended without an exception. A round in which the instance did not get the lease also counts as ended. A round that throws every time, or a send that hangs, makes the number grow on that instance. `ICatOutboxStore` does not change. Two unit tests cover a round that throws and a round that ends. The module readme names the gauge and says to alert when it passes a few times `PollInterval`, such as 1 minute with the defaults.

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

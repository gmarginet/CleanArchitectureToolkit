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

# Plans for `Cat.Sagas` <!-- omit in toc -->  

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
- **One timeout queue for every service.** `CatSagaTimeout` has no `CatMessage` name, so the name resolver gives it `Cat.Sagas.CatSagaTimeout` in every service. Two services with sagas send their timeouts to one queue and both receive from it. A timeout that the other service takes finds no instance, answers `NotFound` and is dead lettered, so the saga of the first service never times out. The module readme says "the own queue of the service". `CatSagaTimeout.cs:12`, `CatMessageNameResolver.cs:41` of `Cat.Messaging`, module readme line 282, demo readme line 731. Confirmed in the code.
- **A late answer goes to the wrong wait.** With one open wait the dispatcher takes it without a check, and an answer carries only the instance id, not the wait. An answer that comes after its wait timed out, or that the other service sends again with a new message id, resumes the next wait when that wait takes the same answer type, such as a retry of the payment after a timeout or a `SendAndWait` inside a `ForEach`. The inbox does not catch it, because the message id is new. `CatSagaDispatcher.cs:57`, module readme line 226. Confirmed in the code.
- **A failed send without the outbox leaves the saga waiting forever.** The engine saves the instance first and sends after that. When the send throws, such as when the bus is down, the instance already waits at the new step. The retry of the answer reaches that new wait and gets a `Conflict`, so it is dead lettered and the request is never sent. With the inbox on, the retry may be skipped instead. A failed send of the timeout after the request leaves a wait without a timeout. The module readme names only a stop of the process. `CatSagaEngine.cs:87`, module readme line 192. Confirmed in the code, suspected for the inbox part.
- **An outbox turned on later loses the messages of the saga.** Without `AddCatSagasOutbox` the engine hands the request to the outbox after the store saved, so nothing saves the row in the scope of an answer, and the outbox only logs a warning. The saga waits forever. The `cat-add-outbox` skill and the module readme of `Cat.Outbox` do not name `AddCatSagasOutbox`. `CatSagaEngine.cs:87`, `ServiceCollectionExtensions.cs:50`. Confirmed in the code for an answer without the inbox.
- **A saga started inside a saga takes over its context.** `CatSagaContext` is scoped, and `Begin` sets a new id and clears the lists. A step of saga A that starts saga B with `ICatSagaRunner` leaves the id of B in the context, so the next `SendAndWait` of A puts the id of B in its request. The answer then resumes B or gets a `Conflict`, and A waits forever. `CatSagaContext.cs:21`, `CatSagaRunner.cs:39`. Confirmed in the code.
- **Stored type names break after a rename.** The instance stores the full name of the workflow class, a wait stores the assembly qualified name of the answer type with the assembly version, and a checkpoint stores the type of a loop state. A rename or a move of the workflow class makes every answer an `InternalServerError`, so the bus abandons it until it is dead lettered. A moved answer type, or an older assembly version after a rollback, makes an answer to parallel waits a `Conflict`. The module readme only warns about step names. `ICatSagaDefinition.cs:27`, `CatSendAndWaitStep[TRequest,TAnswer].cs:81`, `CatSagaDispatcher.cs:124`, `SystemTextJsonSagaSerializer.cs:42`, module readme line 302. Confirmed for the workflow name, suspected for the assembly version.
- **A saga that fails on a resume leaves no trace of why.** The dispatcher saves the status `Failed`, drops the error list of the workflow and answers `Ok` with no log. `CatSagaDispatcher.cs:113`, `CatSagaEngine.cs:95`. Confirmed in the code.
- **The readme invites a start failure with two sagas.** The module readme suggests an extension file per saga for its `Receive` calls, with the timeout next to the answers. A second saga that does the same declares `CatSagaTimeout` twice, and the event processor stops the start. Module readme lines 284 and 290. Confirmed in the readme, the start failure comes from the readme of `Cat.EventProcessor`.

#### Decided
- **The timeout gets a name per service in the registration.** `AddCatSagasModule` takes the queue name of the timeout as a required argument, such as `Orders.SagaTimeout`, and wraps the name resolver so `CatSagaTimeout` resolves to it. The sender, `EnsureTopologyAsync` and the receiver all use the resolver, so they follow. The argument has no default, because a default could not move a timeout that still waits on the shared queue. It is a breaking change of the registration call, with an upgrade chapter in the module readme, a fix of the demo and of the `cat-add-saga` skill. The owner decided this on 2026-12-02.
- **Every wait has its own correlation id.** The request carries the wait id as its `CorrelationId`, so the other service still copies one value into its answer. The dispatcher finds the instance by an open wait id, and an answer for a wait that is gone is recognized and refused. The owner decided this on 2026-12-02.
- **The open waits get a table.** A table `CatSagaWaits` holds the wait id as its key and the instance id. The store fills and clears it with the instance in one save. `ICatSagaStore` gets a call that finds an instance by a wait id, which is a breaking change for a store of the developer, so the module readme gets an upgrade chapter. An answer whose id is no wait id falls back to the instance id, so a saga that waits during the upgrade still finishes. The table goes into both templates, with a migration, and gets integration tests on SQL Server and PostgreSQL. The owner decided this on 2026-12-02.
- **A failed send without the outbox is documented, not undone.** The module readme names a failed send next to a stop of the process, and says that the saga then waits for an answer to a request that was never sent. The `cat-add-saga` skill sets up the outbox for every saga with a store in the database. The engine gets no undo, because an undo can fail for the same reason as the send. The owner decided this on 2026-12-02.
- **The outbox documents name `AddCatSagasOutbox`.** The `cat-add-outbox` skill and the module readme of `Cat.Outbox` say that a service with sagas also calls `AddCatSagasOutbox`. `Cat.Outbox` keeps no saga type in its code, and `Cat.Sagas.EFCore` does not look for the outbox by itself. The change of the skill needs a raise of the plugin version before the push. The owner decided this on 2026-12-02.
- **A saga started inside a saga keeps the outer context.** `ICatSagaRunner` saves the id and the lists of `CatSagaContext` before `Begin`, and puts them back when the inner saga is done. A child saga started from a step then works. A unit test covers it. The owner decided this on 2026-12-02.
- **A saga name and short type names.** `AddCatSaga` takes an optional name, with the full name of the workflow class as the default, so a developer who gives a name can move the class. A wait stores the answer type without the assembly version. The module readme gets a rule that names every stored name: the saga name, the answer types and the loop state types. The dispatcher still reads the old form, so instances that wait during the upgrade keep working. Unit tests cover the new and the old form. The owner decided this on 2026-12-02.
- **A failed saga keeps its errors and logs them.** When a saga fails on a resume, the dispatcher logs a warning with the instance id and the errors, and the instance keeps the errors in a new column of `CatSagas`. The dispatcher still answers `Ok`, so the message is completed. The column goes into both templates, with a migration, and gets integration tests on SQL Server and PostgreSQL. The owner decided this on 2026-12-02.
- **The timeout is declared once per service.** The module readme says to declare the `Receive` of `CatSagaTimeout` once per service, apart from the answers of each saga. `Cat.Sagas` gets no link to the event processor. The owner decided this on 2026-12-02.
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
- **The table grows forever.** A completed or failed instance stays in `CatSagas`, and the module has no cleanup. The table has an index on `Status` only, so a cleanup by age scans the table. The module readme does not mention it. `ModelBuilderExtensions.cs:27`, both `CatSagas.sql` files in `templates/`. Confirmed in the code.
- **A stuck saga cannot be found.** An instance whose answer was dead lettered, whose request was lost or whose workflow version changed stays `Waiting` forever. The module has no metric, no trace and no store call to list instances that wait too long. `ICatSagaStore.cs:10`. Confirmed in the code.
- **A late answer to a finished saga is only an information log.** A payment that arrives after the timeout cancelled the order is completed with a log at the level `Information`. Nothing warns, and the developer has no place to compensate. `CatSagaDispatcher.cs:48`. Confirmed in the code.

#### Decided
- **A cleanup call for finished instances.** A new interface next to `ICatSagaStore`, so a store of the developer does not break, gets a call that deletes completed and failed instances older than a time, in batches like the cleanup of `Cat.Inbox`. A developer runs it from a job of `Cat.Scheduling`. The table gets an index on `Status` and `UpdatedAt` in both templates. Integration tests on SQL Server and PostgreSQL, and a chapter in the module readme. The owner decided this on 2026-12-02.
- **Stuck sagas are found the way `Cat.Outbox` finds failed rows.** The owner wants the same pattern over the modules. The owner decided this on 2026-12-02.
  - A meter `Cat.Sagas` with a counter for the instances, such as `cat.sagas.instances` with the tags `saga` and `status` (started, completed, failed), and a counter for the answers, such as `cat.sagas.answers` with the tag `outcome` (resumed, refused, late). The exact names follow the outbox and are set in the build.
  - The names are constants on a public class `CatSagasTelemetry` with `SourceName`, and `CatTelemetryNames.Sagas` joins `CatTelemetryNames.Modules`, so `AddCatTelemetry` of `Cat.Telemetry` adds the meter.
  - The interface of the cleanup gets a call that lists the instances that wait longer than a time, such as `GetWaitingAsync(olderThan, take, skip)`, the oldest first, with pages like `GetFailedAsync` of `ICatOutboxStore`. The index on `Status` and `UpdatedAt` serves it. Integration tests on SQL Server and PostgreSQL.
  - The module readme shows an admin endpoint on the call, and the same query in SQL for SQL Server and PostgreSQL for an operator.
- **An answer to a finished saga is a warning.** The dispatcher logs it as a warning with the instance id, the status and the answer type, and the counter of the answers counts it with the outcome `late`. The module readme says how to compensate in a handler of the developer. There is no hook, because a repeated answer lands here too. The owner decided this on 2026-12-02.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

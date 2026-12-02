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
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 1-->
#### Question 1
How does the timeout of a saga get a queue of its own service?
- **A name in the registration:** `AddCatSagasModule` takes the queue name of the timeout, such as `Orders.SagaTimeout`, and wraps the name resolver so `CatSagaTimeout` resolves to it. The sender, `EnsureTopologyAsync` and the receiver all use the resolver, so they follow. A breaking change of the registration call, an upgrade chapter in the module readme, a fix of the demo and the `cat-add-saga` skill.
- **A timeout type of the developer:** the developer derives a class from `CatSagaTimeout` in the namespace of the service, and the module takes it as `AddCatSagasModule<TTimeout>()`. No change of the resolver, but one more class per service and a breaking registration.
- **The readme only:** say that a developer gives `CatSagaTimeout` a name per service with an own name resolver. Costs one chapter, and the trap stays for everyone who misses it.

Recommendation: a name in the registration. It is one argument, every part of `Cat.Messaging` follows it, and a service can no longer forget it.
<!-- region end: Question 1-->

<!-- region start: Question 2-->
#### Question 2
What does the dispatcher do with an answer whose wait is gone?
- **Check the type and document the limit:** with one open wait the dispatcher also checks the answer type, as it does for several waits, and the module readme says that two waits in a row with the same answer type can take each other's late answer. The readme shows how to tell them apart, such as an item id in the answer that the step checks. Small, no change of the table.
- **A correlation id per wait:** the request carries the wait id as its `CorrelationId`, and the store finds the instance by an open wait id. Every late answer is then recognized. A breaking change of `ICatSagaStore`, a new column or table with an index, migrations, both template tables and integration tests.
- **Leave it:** the trap stays, and the readme says nothing about a late answer after a timeout.

Recommendation: check the type and document the limit. It catches most cases at once, and the correlation id per wait can follow as a feature when a developer needs it.
<!-- region end: Question 2-->

<!-- region start: Question 3-->
#### Question 3
How does a developer learn that a saga without the outbox can stall on a failed send?
- **The readme and the skill:** the module readme names a failed send next to a stop of the process, with the result, and the `cat-add-saga` skill sets up the outbox for every saga with a store in the database. Small.
- **Undo on a failed send:** the engine catches a failed send and writes the instance back to the version before the run. A second save that can fail too, and a concurrency check on the undo.
- **Leave it:** the readme keeps naming only a stop of the process.

Recommendation: the readme and the skill. The outbox exists for this gap, and an undo can fail for the same reason as the send.
<!-- region end: Question 3-->

<!-- region start: Question 4-->
#### Question 4
How does a service that turns the outbox on later keep the messages of its sagas?
- **The documents:** the `cat-add-outbox` skill and the module readme of `Cat.Outbox` say that a service with sagas also calls `AddCatSagasOutbox`. Small, and `Cat.Outbox` names no saga type in its code.
- **A check at the start:** `Cat.Sagas.EFCore` sees the outbox entity in the model of its context and turns `SendBeforeSave` on by itself. No step to forget, but the saga store then knows the outbox by name.
- **Leave it:** the outbox warning stays the only sign.

Recommendation: the documents. They reach the developer at the moment the outbox goes on, and a module does not learn about another module.
<!-- region end: Question 4-->

<!-- region start: Question 5-->
#### Question 5
What happens when a saga starts inside a running saga in the same scope?
- **Keep and restore the context:** the runner saves the id and the lists of the context before `Begin`, and puts them back when the inner saga is done. A child saga started from a step then works. A small change and a unit test.
- **Refuse it:** the runner throws an `InvalidOperationException` when a saga already runs in the scope, and the readme says to start a child saga with a message. Small, but a child saga needs a detour.
- **Leave it:** the outer saga keeps waiting for an answer that goes to the inner one.

Recommendation: keep and restore the context. It makes a natural use work for the same cost as the error.
<!-- region end: Question 5-->

<!-- region start: Question 6-->
#### Question 6
How does a stored type name survive a rename?
- **A saga name and short type names:** `AddCatSaga` takes an optional name, with the full name of the class as the default, and a wait stores the answer type without the assembly version. The module readme gets a rule that names the stored names. A fallback in the dispatcher reads the old form, so waiting instances keep working after the upgrade.
- **The readme only:** a rule that the workflow class, the answer types and the loop state types never move while instances wait. Small, and the names stay hidden in the table.
- **Leave it:** a rename shows only when the answers are dead lettered.

Recommendation: a saga name and short type names. A rename of a class is a normal refactoring that a developer does not connect with stored data.
<!-- region end: Question 6-->

<!-- region start: Question 7-->
#### Question 7
What does the dispatcher do with the errors of a saga that fails on a resume?
- **A warning log:** the dispatcher logs a warning with the instance id and the errors, and still answers `Ok`, so the message is completed. Small and a unit test.
- **A log and a stored error:** the instance also keeps the errors in a new column. A migration, both template tables and integration tests.
- **Leave it:** the reason stays lost.

Recommendation: a warning log. It shows the reason where a developer looks first, without a change of the table.
<!-- region end: Question 7-->

<!-- region start: Question 8-->
#### Question 8
Where does a developer declare `CatSagaTimeout` when a service has more than one saga?
- **Fix the readme:** the module readme says to declare the timeout once per service, apart from the answers of each saga. One paragraph.
- **Declare it in the module:** a call of the sagas module adds the `Receive` of the timeout, so the developer never declares it. Needs a link from `Cat.Sagas` to the event processor, which the module does not have today.
- **Leave it:** the start fails with a clear error, and the developer finds the fix.

Recommendation: fix the readme. The start failure is clear, so one paragraph is enough.
<!-- region end: Question 8-->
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
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 9-->
#### Question 9
How does a developer remove finished instances?
- **A cleanup call:** a new interface next to `ICatSagaStore`, so a store of a developer does not break, with a call that deletes finished instances older than a time, in batches like the cleanup of `Cat.Inbox`. An index on `Status` and `UpdatedAt`, both template tables, integration tests on SQL Server and PostgreSQL and a chapter in the module readme. A developer runs it from a job of `Cat.Scheduling`.
- **The readme only:** a SQL example for a job of the developer. Small, but each developer writes and tunes it.
- **Leave it:** the table grows with every order.

Recommendation: a cleanup call. The outbox and the inbox have one, and a saga table grows the same way.
<!-- region end: Question 9-->

<!-- region start: Question 10-->
#### Question 10
How does a developer see that sagas are stuck?
- **Metrics and a readme query:** a meter with counters for started, resumed, completed, failed and refused answers, with the names in a public class like `CatEventProcessorTelemetry`, and a SQL example in the module readme that lists instances that wait longer than a time. Medium, no change of the store.
- **Metrics and a store call:** the same meter, and a call on a new interface that lists the instances that wait longer than a time. More work, an index on `UpdatedAt`, integration tests.
- **Leave it:** a stuck saga shows only when a user asks.

Recommendation: metrics and a readme query. The counters give an alert, and the query finds the instances without a new API.
<!-- region end: Question 10-->

<!-- region start: Question 11-->
#### Question 11
What happens with an answer for a saga that already finished?
- **A warning:** the dispatcher logs it as a warning with the instance id, the status and the answer type, and the meter of question 10 counts it. The module readme says how to compensate in a handler of the developer. Small.
- **A hook:** an optional interface that the developer implements to handle a late answer, such as a refund. More API, a test and a chapter.
- **Leave it:** the log stays at `Information`.

Recommendation: a warning. A repeated answer also lands here, so a hook would need its own check, while a warning already shows the case.
<!-- region end: Question 11-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

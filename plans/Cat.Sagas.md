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
<!-- region end: Phases-->

<!-- region start: Phase 1-->
## Phase 1

**Kind:** fix

### Description
<!-- region start: PhaseDescription-->
The owner decided this phase on 2026-12-04, in a check of every registration that connects two modules.

#### Why
- With the outbox on, the saga engine has to hand the request to the sender before it saves the instance, so the instance, its waits and the request row commit in one `SaveChanges`. Today the developer tells the engine with `AddCatSagasOutbox` (`ServiceCollectionExtensions.cs:104`), which sets `CatSagaOptions.SendBeforeSave`.
- A forgotten call with the outbox on adds the request row after the instance save, and nothing saves it. The saga waits forever, and the outbox only logs a warning (`Cat.Sagas` readme line 237).
- The call without the outbox sends the request before the instance exists, so a fast answer finds no instance (`Cat.Sagas` readme line 249).

#### Decided
- **The engine detects the outbox by itself** (owner on 2026-12-04).
  - `Cat.Messaging.Abstractions` gets a marker interface for a sink that stores a message until the next `SaveChanges`. `OutboxMessageSink` of `Cat.Outbox` implements it.
  - The saga engine (`CatSagaEngine.cs:87` and `:101`) sends before the save when the registered `ICatOutgoingMessageSink` has the marker, and saves first when it hasn't. `Cat.Sagas` already references `Cat.Messaging.Abstractions`, so no package is added.
  - `AddCatSagasOutbox` and `CatSagaOptions.SendBeforeSave`, which only that call sets, go.
  - A sink of a developer's own that stores for later implements the marker. The `Cat.Messaging` readme says so.
  - Breaking change, with an upgrade note in the `Cat.Sagas` readme: remove the call to `AddCatSagasOutbox`.

#### Documents
- The `Cat.Sagas` readme: the chapter "Use the outbox" (lines 237 to 249).
- The `Cat.Outbox` readme (line 173) and the `Cat.Messaging` readme on the sink.
- The developer skills `cat-add-outbox` (line 30) and `cat-add-saga` (line 24).
- The demo: `OrderSagaExtensions.cs:55` and the demo readme (line 726).

#### Tests
- Unit tests of the engine with the direct sink and with a sink that has the marker. `OutboxAndInboxTests` and `ReceiverInboxTests` drop the call.
- An integration test on SQL Server and PostgreSQL: a saga with the outbox on and no extra call saves the instance and the request row in one `SaveChanges`.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

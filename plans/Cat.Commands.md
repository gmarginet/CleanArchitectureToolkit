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

# Plans for `Cat.Commands` <!-- omit in toc -->  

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

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
The owner decided this phase on 2026-12-04, while answering question 8 of the `Cat.EFCore` plan.

#### Needs
- [Cat.Inbox.md#phase-1](./Cat.Inbox.md#phase-1): the inbox mark follows the work into the fresh context of a command. Until then, a received message with the inbox needs the current scope processor to save the work and the mark together.

#### Decided
- **A command always gets a fresh scope and `DbContext`** (owner on 2026-12-04). The developer has no choice, so a command is always one transaction of its own.
- **Both current scope processors leave the public API** (owner on 2026-12-04).
  - `ICatCurrentScopeCommandProcessor` of `Cat.Commands.Abstractions` and `ICatCurrentScopeServiceRequestProcessor` of `Cat.ServiceRequests.Abstractions` are removed. `CatCommandProcessor` and `CatServiceRequestProcessor` drop the interface and its registration (`Cat.Commands` `ServiceCollectionExtensions.cs:39`, `Cat.ServiceRequests` `ServiceCollectionExtensions.cs:43`).
  - The receiver of `Cat.EventProcessor` runs the handler through `ICatServiceRequestProcessor` (`CatMessageReceiver.cs:148` to `:170`). A processor of your own, registered only as `ICatServiceRequestProcessor`, then works with the inbox as it is.
  - `FakeCommandProcessor` of `Cat.UnitTesting` drops the interface.
  - The 3 handlers of the demo OrderService, `PaymentRefundedHandler`, `RefundPaymentHandler` and `TakePaymentHandler`, inject `ICatCommandProcessor`.
  - Breaking change, with an upgrade note in the `Cat.Commands`, `Cat.ServiceRequests` and `Cat.UnitTesting` readmes: replace `ICatCurrentScopeCommandProcessor` with `ICatCommandProcessor`, and `ProcessInCurrentScopeAsync` with `ProcessAsync`.
- **The `Cat.EFCore` readme keeps its sentence** (owner on 2026-12-04, question 8 of the `Cat.EFCore` plan). "Every command runs in its own scope with its own `DbContext`, so two commands never share a transaction" (`Cat.EFCore` readme line 225) is true after this phase. Check it when the phase is built.

#### Documents
- The `Cat.Commands` readme: the chapter on the current scope (line 216 and its example) goes.
- The `Cat.ServiceRequests` readme: the chapter "Process a request in the current scope" (line 220) goes.
- The `Cat.Inbox` readme (line 133), the `Cat.EventProcessor` readme (line 372), the `Cat.Resilience` readme (line 191) and the XML doc of `AddCatCommandRetry` (`Cat.Resilience.Commands` `ServiceCollectionExtensions.cs:17`) drop the current scope processor.
- The `Cat.UnitTesting` readme (lines 146 to 151).
- The demo readme (lines 727 and 737).

#### Tests
- The tests of the current scope in `CommandProcessorTests`, `ServiceRequestProcessorTests`, `ProcessorRetryTests` and `FakeCommandProcessorTests` go.
- The integration tests of the `Cat.Inbox` plan run again with the receiver on `ICatServiceRequestProcessor`.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

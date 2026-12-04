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

# Plans for `Cat.EventProcessor` <!-- omit in toc -->  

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
- A receive registration with `UseInbox` needs an `ICatHandledMessages`. The bridge package `Cat.EventProcessor.Inbox` registers one with `AddCatEventProcessorInbox`, which adapts the `ICatInboxStore` of `Cat.Inbox` (`InboxHandledMessages.cs`).
- A developer who forgets the call gets an error at start, but only from the Service Bus listener (`ServiceBusListener.cs:138`). Another transport only fails on the first message, when the receiver resolves the inbox (`CatMessageReceiver.cs:157`).

#### Decided
- **The inbox bridge folds into `Cat.EventProcessor`** (owner on 2026-12-04).
  - `Cat.EventProcessor` references `Cat.Inbox.Abstractions`, which has no dependencies. `InboxHandledMessages` moves into it.
  - The receiver uses an `ICatHandledMessages` of your own when one is registered, and otherwise adapts the registered `ICatInboxStore`. `UseInbox` works as soon as `AddCatInboxEfCore` of `Cat.Inbox` is called.
  - The check for `UseInbox` without any inbox moves from the Service Bus listener into the core, so it runs at start for every transport. Its message names `AddCatInboxEfCore`.
  - The package `Cat.EventProcessor.Inbox` and `AddCatEventProcessorInbox` go. Breaking change, with an upgrade note in the `Cat.EventProcessor` readme: remove the package and the call.
  - Every developer who uses `Cat.EventProcessor` gets the package `Cat.Inbox.Abstractions` too.
- **The authorization check runs for every transport** (owner on 2026-12-04).
  - Today a receive registration with a policy but no `ICatMessageAuthorizer` only fails at start in the Service Bus listener (`ServiceBusListener.cs:142`). On the development endpoint of `Cat.EventProcessor.Minimal.Api`, the receiver finds no authorizer (`CatMessageReceiver.cs:135`) and runs the handler without the policy.
  - The check moves into the core, next to the inbox check, so every transport runs both at start. A new transport gets them without code of its own.

#### Documents
- The `Cat.EventProcessor` readme: the package and namespace tables (lines 77 and 91) and the inbox chapter (lines 338 to 378).
- The `Cat.Sagas` readme (line 279).
- The `cat-service` template: `MessageHandlerExtensions.cs` (lines 4 and 44), `ServiceName.Api.csproj` (line 24) and `Directory.Packages.Cat.props` (line 36). The template pack gets a release.
- The demo: `OrderSagaExtensions.cs` (lines 12 and 89).
- The solution file, and the project of the bridge.

#### Tests
- Unit tests of both start checks on a transport other than Service Bus.
- A unit test that the receiver prefers an `ICatHandledMessages` of your own over the adapter.
- `ReceiverInboxIntegrationTests`, the two `Cat.EFCore` integration test projects and `Cat.Sagas.Tests` drop the bridge and still pass on SQL Server and PostgreSQL.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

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
<!-- region end: Phases-->

<!-- region start: Phase 1-->
## Phase 1

**Kind:** fix

### Description
<!-- region start: PhaseDescription-->
The owner decided this phase on 2026-12-04, while answering question 8 of the `Cat.EFCore` plan.

#### Why
- Today the receiver of `Cat.EventProcessor` and the endpoint filter `WithCatInbox` mark the inbox row as handled in the `DbContext` of their own scope, without a save. The mark only goes out with the work when the work is saved through that same context.
- A command sent with `ICatCommandProcessor` gets a scope and a context of its own. Its save doesn't carry the mark, so the mark needs a second save, and a crash between the two saves runs the work again on a redelivery.
- To avoid that, the module readmes tell a developer to use `ICatCurrentScopeCommandProcessor`. That lets a developer pull a command into the scope of the caller, which the owner doesn't want. The `Cat.Commands` plan removes it.
- Suspected: an endpoint of `Cat.Minimal.Api` (`MapCat...`) runs its service request through `ICatServiceRequestProcessor`, which opens a new scope. With `WithCatInbox` on such an endpoint, the work and the mark land in two saves, and the `Cat.Inbox` readme (line 132) isn't true for it. The integration tests only cover a plain `MapPost` that saves the context of the request itself (`InboxEndpointIntegrationTests.cs:32`).

#### Decided
- **A command always gets a fresh scope and `DbContext`** (owner on 2026-12-04). The developer has no choice. The inbox follows the command, not the other way round.
- **The mark follows the work** (owner on 2026-12-04).
  - The inbox remembers the pending mark of the running handling in an `AsyncLocal`, so it flows into every scope that the handling opens.
  - An EF Core `SaveChanges` interceptor of `Cat.Inbox.EFCore` adds the mark to the first save of the `DbContext` type of `AddCatInboxEfCore<TContext>` during the handling, in any scope. The work and the mark then commit in one `SaveChanges`, in the fresh context of the command.
  - The mark is a stub of the inbox row with the original `ClaimedBy` of the claim, so the concurrency token (`ModelBuilderExtensions.cs:26`) still fails the save when another copy took the claim over.
  - The interceptor skips the save of the claim itself, a context that already tracks the row, and every other context type.
  - The pending mark counts as saved only after `SavedChanges`. After `SaveChangesFailed` it stays pending, because the failed save rolled the mark back.
  - The interceptor changes the state of a holder object that the receiver set before the handler. It never assigns the `AsyncLocal` again, so the receiver sees the result.
  - The receiver and the endpoint filter skip their own save of the mark when it went out with the work, and detach their tracked row. A handling that saved nothing still gets the second save of the mark, as today.
  - The receiver and the endpoint filter still save the pending changes of their own context, such as an outbox row of a service request handler that publishes directly (`Cat.Messaging` readme line 377). Without that save, the message would be lost.
  - Every try of `Cat.Resilience` keeps its fresh scope. A failed try rolls its mark back, and the next try carries it.
  - The interceptor reaches the context through `ConfigureDbContext`, which EF Core has since version 9 (checked on Microsoft Learn).
- **A hold for a handling that saves more than once** (owner on 2026-12-04).
  - While a hold is open, a save doesn't carry the mark.
  - The hold lives in `Cat.Inbox.Abstractions`. `Cat.FluentWorkflows` references that package and opens a hold around every run and every resume of a workflow (`CatWorkflowProcessor.cs:43` and `:81`). No bridge package and no registration are needed, so a developer can't forget it.
  - A saga runs on that workflow runner. The commands of its steps don't carry the mark, and the save of the instance does, as the `Cat.Sagas` readme says today (line 289). Example: the answer `PaymentProcessed` runs `PaymentSaveCommand` (`PlaceOrderWorkflow.cs:88`). A crash before the instance save runs the command again on the redelivery, instead of losing the answer.
  - A plain workflow gets its mark from the second save of the receiver after the run, as today.
  - A handling that saves the context a second time after the mark went out, outside a hold, logs a warning with the message type. A crash between the saves then loses the later work on a redelivery. The rule "a handler saves once" of the `Cat.Inbox` and `Cat.EventProcessor` readmes names this.
  - A developer who uses `Cat.FluentWorkflows` without the inbox gets the package `Cat.Inbox.Abstractions` too. It has no dependencies and holds no behavior, so the hold does nothing without an inbox.
- **A handling scope sets the pending mark** (owner on 2026-12-04).
  - A public `CatInboxHandling.Begin()` in `Cat.Inbox.Abstractions` opens the scope. The receiver and the endpoint filter open it in the method that runs the handler, before the claim, and close it after the handling.
  - The reason: a value that an `async` method sets in an `AsyncLocal` is gone when that method returns. The receiver calls `MarkHandled` inside its `async` helper `ClaimAsync` (`CatMessageReceiver.cs:251`).
  - `MarkHandled` of the EF store fills the open scope, and does nothing to it when none is open. After the scope closes, no save carries the mark, also not a task that the handler didn't await.
- **One line for a context outside the reach of `ConfigureDbContext`** (owner on 2026-12-04).
  - `ConfigureDbContext` reaches `AddDbContext`, `AddDbContextPool`, `AddDbContextFactory` and `AddPooledDbContextFactory` (checked on Microsoft Learn). It doesn't reach a context that only uses `OnConfiguring`. The templates and the demo all use `AddDbContext`.
  - A public `optionsBuilder.AddCatInboxInterceptor<TDbContext>()` in `Cat.Inbox.EFCore`, with an optional `ILoggerFactory` for the warning, adds both interceptors in `OnConfiguring`. The interceptors stay internal.
  - The line next to `AddCatInboxEfCore` does no harm. The interceptors skip a context and a save they already handled.
- **A save inside a transaction of the handling** (owner on 2026-12-04).
  - A second interceptor (`IDbTransactionInterceptor`) counts a mark that a save inside a transaction carried as saved only after the commit. A rollback puts it back to pending, so the next try of `Cat.Resilience` carries it again.
  - A second save inside the same transaction logs no warning, because it commits together with the mark. The warning waits for the commit.
  - A `TransactionScope` is out of reach of the interceptor. While one is open, a save doesn't carry the mark, and the receiver saves it after the handling, as today.
- **No bridge and no start check.** The owner first chose an opt-in bridge package with a check at start, then replaced both with the reference above.

#### To check during the build
- Whether EF Core runs its change detection after `SavingChangesAsync`, so a stub that the interceptor adds is part of the save. Microsoft Learn doesn't say. Probe it in the scratchpad.
- Unit tests on SQLite that the interceptors run under `AddDbContextPool` and `AddPooledDbContextFactory`, as Microsoft Learn says.
- Checked on 2026-12-04: the saga engine saves the instance in `FinishAsync` (`CatSagaEngine.cs:61` to `:120`), after the workflow run returns, so outside the hold. The integration test with a saga confirms it.

#### Documents
- The `Cat.Inbox` readme: the mark, the token, the endpoint chapter (lines 108 to 113 and 132 to 133), the hold, and an upgrade note.
- The `Cat.EventProcessor` readme: the inbox chapter (lines 366 to 370), and the XML docs of `ICatHandledMessages` and the receiver (`CatMessageReceiver.cs:147` and `:203`).
- The `Cat.FluentWorkflows` readme: the hold, and the new dependency in its table.
- The `Cat.Sagas` readme: the inbox chapter (line 289).
- The developer skills `cat-add-inbox` and `cat-add-message-handler`, which say how a handler saves.

#### Tests
- Unit tests of the interceptor: carry once, skip the claim save, skip a context that tracks the row, skip another context type, keep the mark after a failed save, no carry inside a hold, and the warning on a second save.
- Integration tests on SQL Server and PostgreSQL:
  - A received message that runs one command with `ICatCommandProcessor`. One save holds the work and the mark.
  - A crash after the save of the command. The redelivery is skipped.
  - A command with a retry of `Cat.Resilience` that fails the first try.
  - A lost claim. The save of the command fails on the token.
  - A command that saves inside its own transaction and rolls back. The retry carries the mark.
  - A saga with a command step. The instance save holds the mark.
  - A workflow with two command steps. The mark comes from the save after the run.
  - A `MapCat` endpoint with `WithCatInbox`. It fails before this phase, which confirms the suspected bug.
  - A service request handler that publishes directly. The outbox row is saved.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

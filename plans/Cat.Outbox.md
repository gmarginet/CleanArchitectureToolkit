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
Make `Cat.Outbox` behave and read like `Cat.Inbox`, where the two modules do the same thing for a developer. The findings come from a check of both modules side by side, on 2026-12-02. `Cat.Inbox.md` and `Cat.Telemetry.md` hold the findings for those modules.

What the check found for the outbox:
- **The cleanup chapter.** The EF Core store turns the time limit into UTC, deletes in chunks of 1000 that each commit on their own, and has an index on `SentAt` and on `FailedAt`. "Clean the outbox" in the module readme does not say that a time with any offset works, that a cleanup that stops halfway keeps its progress, or which index it uses. "Clean the inbox" says all three. The XML docs of `DeleteOlderThanAsync` and `DeleteFailedOlderThanAsync` of `ICatOutboxStore` also lack the sentence about the offset that `ICatInboxStore` has.
- **The upgrade rule in the skill.** `cat-add-inbox` has the rule "After an upgrade, add a migration or update the table file". `cat-add-outbox` has none, although "Upgrade from 1.0.0-rc.2" adds columns and a table.
- **The name of the counter.** `CatInboxTelemetry.RepeatsName` holds the name of its counter. `CatOutboxTelemetry` holds the names of its two gauges, but not the name `cat.outbox.messages` of its counter.
- **Code style.** The members of `ICatOutboxStore` carry `public`, those of `ICatInboxStore` do not. Most interfaces of the modules carry none. `EfCoreInboxStore` uses `ConfigureAwait(false)` on every await, `EfCoreOutboxStore` only in the chunked delete. The length of `ClaimedBy` of the inbox is the constant `CatInboxMessage.ClaimedByMaxLength`, 64. The length of `Holder` of `CatOutboxLease` is the number 200 in `ModelBuilderExtensions`.

#### Decided
- "Clean the outbox" and the XML docs of the delete methods state what "Clean the inbox" states. The owner decided this on 2026-12-02.
  - "Clean the outbox" gets a bullet that a time with any offset works, a bullet that each chunk commits on its own, so a cleanup that stops halfway keeps its progress, and a bullet about the indexes on `SentAt` and `FailedAt`.
  - The XML docs of `DeleteOlderThanAsync` and `DeleteFailedOlderThanAsync` of `ICatOutboxStore` get the sentence that a time with any offset works, because the store turns it into UTC.
  - No code changes. The namespaces pages are generated again.
- The skill `cat-add-outbox` gets the rule "After an upgrade of `Cat.Outbox`, add a migration or update the table files, as 'Upgrade from 1.0.0-rc.2' shows", as `cat-add-inbox` has. The owner decided this on 2026-12-02.
- `CatOutboxTelemetry` gets the constant `MessagesName` with the name `cat.outbox.messages` of its counter, and the counter is created with it, as `RepeatsName` of `CatInboxTelemetry`. The owner decided this on 2026-12-02.
- The members of `ICatOutboxStore` lose the `public` modifier, as in `ICatInboxStore`. The compiled API stays the same. The owner decided this on 2026-12-02.
- `EfCoreOutboxStore` uses `ConfigureAwait(false)` on every await, as `EfCoreInboxStore` does. The owner decided this on 2026-12-02.
- `CatOutboxLease` gets the public constants `HolderMaxLength`, 200, and `NameMaxLength`, 100, and `ModelBuilderExtensions` uses them, as `CatInboxMessage.ClaimedByMaxLength` of the inbox. The column lengths stay, so no migration. The owner decided this on 2026-12-02.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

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
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 1-->
#### Question 1
Do "Clean the outbox" and the XML docs of the two delete methods get the facts that the inbox already states?
- **Add them.** Bullets for any offset, for chunks that each commit on their own, and for the indexes on `SentAt` and `FailedAt`, plus the offset sentence in both XML docs. Costs a few lines, and the namespaces pages change.
- **Leave them.** The behavior is the same, but a developer of PostgreSQL may still convert the time by hand.

Recommendation: add them. The two cleanup chapters then answer the same questions.
<!-- region end: Question 1-->

<!-- region start: Question 2-->
#### Question 2
Does the skill `cat-add-outbox` get the rule to add a migration or update the table files after an upgrade, as `cat-add-inbox` has?
- **Add the rule.** It points to "Upgrade from 1.0.0-rc.2". Costs one line.
- **Leave it.** The skill only covers a first setup, and `cat-upgrade` covers upgrades.

Recommendation: add the rule. Both skills then say the same, and the outbox upgrade also has `ALTER` statements for PostgreSQL that a developer must not miss.
<!-- region end: Question 2-->

<!-- region start: Question 3-->
#### Question 3
Does `CatOutboxTelemetry` get a constant with the name `cat.outbox.messages` of its counter, such as `MessagesName`?
- **Add it.** It matches `RepeatsName` of the inbox and the gauge names of the outbox, and a developer can use it in an alert rule or a test. A new public member, not a breaking change.
- **Leave it.** No change to the API.

Recommendation: add it. The counter is the one the readme tells you to alert on.
<!-- region end: Question 3-->

<!-- region start: Question 4-->
#### Question 4
Do the members of `ICatOutboxStore` lose the `public` modifier?
- **Remove it.** Same as `ICatInboxStore` and most interfaces of the modules. The compiled API stays the same.
- **Keep it.** No change.

Recommendation: remove it. It is a style fix with no effect on a developer, and it ends one difference between the two stores.
<!-- region end: Question 4-->

<!-- region start: Question 5-->
#### Question 5
Does `EfCoreOutboxStore` use `ConfigureAwait(false)` on every await, as `EfCoreInboxStore` does?
- **Add it.** Library code that a developer may call from a context with a synchronization context, such as a test. Costs a small diff.
- **Leave it.** ASP.NET Core and a worker have no synchronization context, so nothing breaks today.

Recommendation: add it. The two stores then follow one rule.
<!-- region end: Question 5-->

<!-- region start: Question 6-->
#### Question 6
Does the length of `Holder` and `Name` of `CatOutboxLease` become a public constant, as `CatInboxMessage.ClaimedByMaxLength`?
- **Constants.** Such as `CatOutboxLease.HolderMaxLength` of 200 and `NameMaxLength` of 100, used in `ModelBuilderExtensions`. The column lengths stay, so no migration.
- **Leave the numbers.** No change.

Recommendation: constants. A store of your own and the table templates can refer to them, as they can for the inbox.
<!-- region end: Question 6-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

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
Make `Cat.Inbox` behave and read like `Cat.Outbox`, where the two modules do the same thing for a developer. The findings come from a check of both modules side by side, on 2026-12-02. `Cat.Outbox.md` and `Cat.Telemetry.md` hold the findings for those modules.

What the check found for the inbox:
- **Upgrade on PostgreSQL.** The chapter "Upgrade to the claim" of the module readme tells a database first service to add the columns and the index to its `CatInbox.sql`. The PostgreSQL script of `cat-inbox-table` starts with `CREATE TABLE IF NOT EXISTS`, so running it again on an existing table adds neither `ClaimedBy`, `ClaimExpiresAt` nor the index on `HandledAt`. The chapter "Upgrade from 1.0.0-rc.2" of the outbox readme gives the `dotnet new cat-outbox-table --force` command and the `ALTER TABLE ... ADD COLUMN IF NOT EXISTS` statements.
- **The upgrade chapter.** The inbox calls it "Upgrade to the claim" and puts it after "Tests". The outbox calls it "Upgrade from 1.0.0-rc.2" and puts it before "Tests". Both changes ship in the version after `1.0.0-rc.2`. The skill `cat-add-inbox` names the chapter "Upgrade to the claim".
- **Telemetry in the skill.** Step 6 of `cat-add-outbox` offers the meter of the outbox and an alert. `cat-add-inbox` does not mention `CatInboxTelemetry.SourceName`, although "See the repeats" tells the developer to watch `taken_over` and `busy`.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 1-->
#### Question 1
How does the module readme tell a database first service on PostgreSQL to upgrade the `CatInbox` table?
- **The outbox way.** The command `dotnet new cat-inbox-table --Database PostgreSQL --force`, then the `ALTER TABLE "CatInbox" ADD COLUMN IF NOT EXISTS` statements for `ClaimedBy` and `ClaimExpiresAt` and `CREATE INDEX IF NOT EXISTS` for `HandledAt`, and for SQL Server the command and a deploy of the SQL project. Costs a few lines in the readme.
- **Only the command.** Shorter, but the script alone changes nothing on an existing table, so the claim fails at run time.

Recommendation: the outbox way. It is the same steps for both modules, and the only way a PostgreSQL developer gets working columns.
<!-- region end: Question 1-->

<!-- region start: Question 2-->
#### Question 2
What is the name and the place of the upgrade chapter in the module readme?
- **Like the outbox.** Rename it to "Upgrade from 1.0.0-rc.2" and move it before "Tests". The anchor changes, so the rule in `cat-add-inbox` changes with it.
- **Keep it.** No change, but a developer who upgrades both modules looks for two different chapters.

Recommendation: like the outbox. A developer upgrades from a version, so the version in the title tells them which chapter applies.
<!-- region end: Question 2-->

<!-- region start: Question 3-->
#### Question 3
Does the skill `cat-add-inbox` offer the meter of the inbox?
- **Add a step.** For a webhook, offer to add `CatInboxTelemetry.SourceName` to the telemetry, or say that `AddCatTelemetry` already adds it, and name `taken_over` and `busy` as the outcomes to watch, as "See the repeats" shows. The bus case points to the counter of `Cat.EventProcessor`. Costs one step, and the eval of the skill may need a criterion.
- **Leave it out.** The skill stays shorter, and the developer only learns about the meter from the readme.

Recommendation: add a step. `cat-add-outbox` does the same for its meter, and a `taken_over` count is how a developer learns that the claim is too short.
<!-- region end: Question 3-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

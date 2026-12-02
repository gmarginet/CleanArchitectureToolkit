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

#### Decided
- The upgrade chapter of the module readme gives the steps for a database first service, as "Upgrade from 1.0.0-rc.2" of the outbox does. The owner decided this on 2026-12-02.
  - SQL Server: run `dotnet new cat-inbox-table --Database SqlServer --force` in the folder of the solution and deploy the SQL project. The SQL project writes the `ALTER` statements itself.
  - PostgreSQL: run `dotnet new cat-inbox-table --Database PostgreSQL --force`, and run these statements on the existing table:
    - `ALTER TABLE "CatInbox" ADD COLUMN IF NOT EXISTS "ClaimedBy" varchar(64) NULL;`
    - `ALTER TABLE "CatInbox" ADD COLUMN IF NOT EXISTS "ClaimExpiresAt" timestamp with time zone NULL;`
    - `CREATE INDEX IF NOT EXISTS "IX_CatInbox_HandledAt" ON "CatInbox" ("HandledAt");`
- The upgrade chapter of the module readme is named "Upgrade from 1.0.0-rc.2" and comes before "Tests", as in the module readme of `Cat.Outbox`. The owner decided this on 2026-12-02.
  - The table of contents of the module readme and the rule in `cat-add-inbox` that names the chapter change with it.
- The skill `cat-add-inbox` gets a step that offers the meter of the inbox, as step 6 of `cat-add-outbox` does for the outbox. The owner decided this on 2026-12-02.
  - For a webhook, Claude offers to add `CatInboxTelemetry.SourceName` to the telemetry, or says that `AddCatTelemetry` already adds it, and names `taken_over` and `busy` as the outcomes to watch, as "See the repeats" shows.
  - For a bus message, the step points to the counter of `Cat.EventProcessor`.
  - The row of the skill in `claudeskills/README.md` and the eval in `claudeskills/evals/cat-add-inbox/` follow the change when needed.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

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

# Plans for `Cat.Telemetry` <!-- omit in toc -->  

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
`AddCatTelemetry` turns on the meter of the inbox, but not the meter of the outbox. The finding comes from a check of `Cat.Inbox` and `Cat.Outbox` side by side, on 2026-12-02.

What the check found:
- `CatTelemetryNames` holds `Inbox`, `Cat.Inbox`, and lists it in `Modules`, so `AddCatTelemetry` adds the counter `cat.inbox.repeats`. The table of meters in the module readme has a row for it.
- `CatTelemetryNames` has no name for `Cat.Outbox`. The meter of the outbox holds the counter `cat.outbox.messages` and the gauges `cat.outbox.round.age` and `cat.outbox.pending.age`, which "Count failed messages" in the module readme of `Cat.Outbox` tells a developer to alert on.
- That chapter works around it: "With `Cat.Telemetry`, add the name to its callbacks as for any other meter." "See the repeats" in the module readme of `Cat.Inbox` says that `AddCatTelemetry` does it.

#### Decided
- `AddCatTelemetry` turns on the meter `Cat.Outbox`. The owner decided this on 2026-12-02.
  - `CatTelemetryNames` gets `Outbox`, `Cat.Outbox`, and lists it in `Modules`.
  - The table of meters in the module readme gets a row for `Cat.Outbox`, with the counter `cat.outbox.messages` and the gauges `cat.outbox.round.age` and `cat.outbox.pending.age`.
  - "Count failed messages" in the module readme of `Cat.Outbox` says that `AddCatTelemetry` adds the meter, as "See the repeats" in the module readme of `Cat.Inbox` does.
  - A service without the outbox only gets a name that no meter uses, which `Modules` already allows.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

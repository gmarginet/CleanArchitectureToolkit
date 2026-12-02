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
- [Phase 2](#phase-2)
<!-- region end: Phases-->

<!-- region start: Phase 2-->
## Phase 2

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
Review of 2026-12-01 by the cat-internal-review-module skill.

#### Findings
- A skipped repeat leaves no trace. The filter answers the repeat status with no log, and the receiver of `Cat.EventProcessor` completes the message with no log and no own tag on its meter. A developer cannot see how often a provider or the bus delivers twice, or that a wrong id makes the inbox skip real work. `CatInboxEndpointFilter.cs`, `CatMessageReceiver.cs` of `Cat.EventProcessor`. Confirmed.

#### Decided
- **A repeat gets a log and a counter, with the outcome as a tag.** The owner chose this on 2026-12-01.
  - The outcomes come from the claim of the inbox: `skipped` for a handled row, `busy` while a claim runs, `retried` for a take over of a released row after a failure, and `taken_over` for a claim that ran out or was held by another delivery, after a crash or a lock that ran out.
  - Logs: a skip and a retry at debug level, a busy answer at information level, a take over as a warning, because a handling crashed. The completed duplicate keeps the warning that the receiver logs for it today.
  - The filter gets a meter `Cat.Inbox` with a counter `cat.inbox.repeats`, with the route and the outcome (`skipped`, `busy`, `retried`, `taken_over`) as tags. The name `Inbox` goes in `CatTelemetryNames` of `Cat.Telemetry`.
  - The receiver of `Cat.EventProcessor` adds the tag `cat.event_processor.inbox` (`skipped`, `busy`, `retried`, `taken_over`) to its counter `cat.event_processor.messages`, so the bus needs no new instrument.
  - The owner added `retried` on 2026-12-02.
  - Unit tests, and a chapter in the module readmes of `Cat.Inbox` and `Cat.EventProcessor`.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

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
- [Phase 2](#phase-2)
<!-- region end: Phases-->

<!-- region start: Phase 2-->
## Phase 2

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
Review of 2026-12-01 by the cat-internal-review-module skill.

#### Findings
- An abandoned message comes back at once. A database that is down for a few seconds uses up all deliveries, 10 by default, and the message is dead lettered. The module readme says so. Module readme chapter "What happens to a message", `ServiceBusListener.cs:208`. Confirmed in the docs.
- A message that the outbox sends after the token of its user expired is dead lettered as `Unauthorized`. The module readmes of `Cat.Messaging` and `Cat.Outbox` say so, the module readme of this module does not. The review of `Cat.Messaging` left the fix in code to this module. `CatMessageTokenValidator.cs:57`. Confirmed in the code.
- There is no metric for handled, abandoned and dead lettered messages or for the time a handler takes, and the span of a failed message gets no error status. `CatEventProcessorTelemetry.cs`, `CatMessageReceiver.cs:111`. Confirmed.

#### Decided
- Question 12: the listener gets no wait between deliveries. The chapter "What happens to a message" of the module readme points to the two tools that exist: `Cat.Resilience`, which retries a command or query inside the handler with a wait and covers a short outage, and a higher `MaxDeliveryCount` on the queue or subscription. A copy with a growing wait is left out, because the copy needs the same `MessageId` for the inbox, and the duplicate detection that `Cat.Messaging` turns on drops such a copy within its window. The owner chose this on 2026-12-01.
- Question 13: `CatMessageAuthorizationOptions` gets `ExpiredTokenGrace`, 1 hour by default. A message that is not scheduled passes the lifetime check when its token expired less than `ExpiredTokenGrace` before the message arrived, so a row that the outbox sends after a short outage is handled. A person with the send right gains nothing from it, because question 1 already lets a scheduled copy pass for `MaxScheduleDelay`. The roles come from the token, so a removed role keeps working in a message for up to the grace. It gets unit tests and a line in the module readmes of `Cat.EventProcessor` and `Cat.Outbox`, whose chapter about an expired token then says that only an outage longer than the grace is dead lettered. The owner chose this on 2026-12-01.
- Question 14: the module gets a meter `Cat.EventProcessor`, with a counter `cat.event_processor.messages` tagged with the message type, its configuration name of question 10, and the settlement, and a histogram `cat.event_processor.duration` of the handling time in seconds. The reason of a settlement is no tag, because its error codes would make too many series. The span of the handling gets the error status and a tag with the settlement. A message that is handled inside a trace that already runs, such as from the development endpoint, has no span of its own to mark. `Cat.Telemetry` adds the meter by its name in `CatTelemetryNames`, without a reference to this module. The names follow `cat.messaging.dead_letters` and not the messaging metrics of the OpenTelemetry semantic conventions, which are still in development. It gets unit tests and a chapter in the module readmes of `Cat.EventProcessor` and `Cat.Telemetry`. The owner chose this on 2026-12-01.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

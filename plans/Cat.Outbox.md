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
- [Phase 2](#phase-2)
<!-- region end: Phases-->

<!-- region start: Phase 2-->
## Phase 2

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
Review of 2026-12-01 by the cat-internal-review-module skill.

#### Findings
1. **The sender has a fixed top speed.** It waits `PollInterval` after every round, also after a full batch. With the defaults that is 50 messages every 5 seconds, so at most about 10 messages a second for the whole service, because only one instance sends. A burst of 10,000 messages takes about 17 minutes, and a steady load above that speed grows the table forever. The readme does not name the limit. Confirmed.
   - `modules/Cat.Outbox/Cat.Outbox/OutboxSender.cs:52` and `:69`, `modules/Cat.Outbox/README.md:188`.
2. **No metric shows that the sender stopped.** The meter only counts the messages that the sender handled. When every round fails, such as after an upgrade without the new columns, or when the sender holds the lease but hangs in a send, nothing is counted, so an alert on `failed` never fires. Only an error log per round shows it. Confirmed.
   - `modules/Cat.Outbox/Cat.Outbox/CatOutboxTelemetry.cs:33`, `modules/Cat.Outbox/Cat.Outbox/OutboxSender.cs:64`, `modules/Cat.Outbox/README.md:192`.

#### Decided
- **The speed of the sender (finding 1).** The sender starts the next round at once after a full batch in which every message was sent. After a batch with a failure, or a batch that was not full, it waits `PollInterval` as before. That keeps it from hammering a bus that is down, where every message of a full batch fails. The messages of a batch still go one after the other, so the order of a key does not change. Two unit tests cover a full batch that was sent and a full batch with a failure. The module readme names the speed and how to raise it with `BatchSize` and `PollInterval`.
- **A sign that the sender stopped (finding 2).** The meter `Cat.Outbox` gets the observable gauge `cat.outbox.round.age`: the seconds since the last round of this instance that ended without an exception. A round in which the instance did not get the lease also counts as ended. A round that throws every time, or a send that hangs, makes the number grow on that instance. `ICatOutboxStore` does not change. Two unit tests cover a round that throws and a round that ends. The module readme names the gauge and says to alert when it passes a few times `PollInterval`, such as 1 minute with the defaults.

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

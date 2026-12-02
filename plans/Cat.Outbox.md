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
Review of 2026-12-02 by the cat-internal-review-module skill.

#### Findings
1. **No metric shows the backlog.** The meter counts the handled messages and the age of the last round. A key that is held back for good, with `MaxAttempts` set to `null`, or a stream that is faster than the sender, grows the table while the counter shows no failure and the round age stays low. The readme says to raise `BatchSize` when the table keeps growing, but nothing tells the developer that it grows. Confirmed. A blocked key does raise the counter with the status `retried` once per try, but the readme does not say to alert on it.
   - `modules/Cat.Outbox/Cat.Outbox/CatOutboxTelemetry.cs:41` and `:48`, `modules/Cat.Outbox/README.md:204` and `:214`.
2. **A message that can never go is tried like an outage.** A message that is too large, or a queue that does not exist, gets all its tries, about 45 minutes with the defaults, and holds back its key all that time. With `MaxAttempts` set to `null` it holds back its key for good. The transport has no way to say that a try cannot help. The readme names the limit. Confirmed.
   - `modules/Cat.Outbox/Cat.Outbox/OutboxSender.cs:217`, `modules/Cat.Outbox/README.md:136`.
3. **A support screen cannot see a message that keeps failing.** `GetFailedAsync` lists only the rows that gave up, the oldest first, with no paging. A row that is still trying, and every row with `MaxAttempts` set to `null`, never shows up. Neither do the rows after the first `maxCount`. A developer who builds the admin endpoint of the readme sees an empty list while a key is blocked. Confirmed.
   - `modules/Cat.Outbox/Cat.Outbox.Abstractions/ICatOutboxStore.cs:75`, `modules/Cat.Outbox/Cat.Outbox.EFCore/EfCoreOutboxStore.cs:217`, `modules/Cat.Outbox/README.md:163` and `:173`.
4. **Each message costs three round trips to the database or the bus, one after the other.** The sender renews the lease, sends and marks the row as sent for every message, and only one instance sends. That puts a top speed on the whole service that the readme does not name. The three round trips are confirmed in the code. The number is not measured.
   - `modules/Cat.Outbox/Cat.Outbox/OutboxSender.cs:167`, `:177` and `:190`, `modules/Cat.Outbox/README.md:204`.

#### Decided
- **A gauge for the oldest pending row (finding 1):** the meter `Cat.Outbox` gets a gauge with the age in seconds of the oldest pending row that the sender knows. That is the older of the oldest row it read in its last round and the oldest row it saw fail that still tries. The sender keeps a failed row in memory until the row is sent or marked as failed. `ICatOutboxStore` does not change. After a restart a blocked key shows again at its next try. The module readme names the gauge, says when to alert, and says to alert on the status `retried` too. The owner decided this on 2026-12-02.
- **A setting that marks an error as final (finding 2):** `CatOutboxOptions` gets an optional function that gets the exception and says whether another try can help. When it says no, `HandleFailureAsync` of the sender marks the row as failed at once, as after the last try, so the row no longer holds back its key. The developer decides which errors are final, such as a `ServiceBusException` with the reason `MessageSizeExceeded`. `Cat.Outbox` stays free of the Service Bus SDK, and nothing changes for a developer who does not set it. Unit tests cover a final error and a normal error, and a chapter of the module readme shows the Service Bus example. The owner decided this on 2026-12-02.
- **A list of the rows that still try, and paging (finding 3):** `ICatOutboxStore` gets a method that lists the pending rows with an `AttemptCount` above 0, with their last error and their next try, so a support screen sees a blocked key. `GetFailedAsync` gets a skip, so a screen can page. It is a breaking change for a store of a developer and for a caller of `GetFailedAsync`, and the upgrade chapter of the module readme says so. Integration tests on SQL Server and on PostgreSQL cover both methods, also on the table of the template, and a chapter of the module readme shows the support screen. The owner decided this on 2026-12-02.
- **The lease is renewed less often (finding 4):** the sender renews the lease only when less than half of `LeaseDuration` is left, not before every message. That saves one round trip per message. A send then starts with at least half of `LeaseDuration` left, so a second instance can only take over during a send that hangs longer than that, where today it is the whole `LeaseDuration`. The module readme says so. Unit tests cover a renew after half the time and none before it. The owner decided this on 2026-12-02.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

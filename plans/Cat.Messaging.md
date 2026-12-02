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

# Plans for `Cat.Messaging` <!-- omit in toc -->  

<!-- region start: FirstStableVersion-->
**First stable version:** reached
<!-- region end: FirstStableVersion-->

## Table of contents <!-- omit in toc -->  
<!-- region start: Phases-->
<!-- no toc -->
- [Phase 1](#phase-1)
- [Phase 2](#phase-2)
<!-- region end: Phases-->

<!-- region start: Phase 1-->
## Phase 1

**Kind:** fix

### Description
<!-- region start: PhaseDescription-->
A check of `Cat.Messaging` and `Cat.EventProcessor` side by side found a message type that the sender accepts and every other part refuses.

#### What the code does today
- A class can implement both `ICatEventMessage` and `ICatCommandMessage`. The name resolver (`CatMessageNameResolver.GetKind`), `EnsureTopologyAsync` and the listener of `Cat.EventProcessor` throw for such a type.
- The sender never asks the kind (`CatMessageSenderBase.cs`). `PublishAsync` sends the type to a topic and `SendAsync` sends it to a queue with the same name, without an error.
- `CatMessageChecks.Check` does not check the kind, so `FakeMessageSender` of `Cat.UnitTesting.Messaging` accepts the type too.
- `BadMessageTypes.EventAndCommand` in `tests/Cat.Messaging.Tests` is only tested against the topology.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 1-->
#### Question 1
Where does the sender refuse a type that is both an event and a command, or neither?
- **In `CatMessageChecks.Check`:** an `ArgumentException` that names the type, from the interfaces of the type. The senders and `FakeMessageSender` all fail, so a unit test fails for the same reason as production. A test for the sender and one for the fake.
- **In the sender only:** call `GetKind` of the name resolver in `CatMessageSenderBase`. Respects a name resolver of the developer, but the fake keeps accepting the type.

Recommendation: in `CatMessageChecks.Check`. The readme promises that a fake fails for the same reasons as the sender, and the kind comes from the interfaces, which a name resolver does not change.
<!-- region end: Question 1-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

<!-- region start: Phase 2-->
## Phase 2

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
Telemetry and culture, where the sending side does less than the receiving side. Found in the same check as phase 1.

#### What the code does today
- `Cat.EventProcessor` has the public class `CatEventProcessorTelemetry` with the source name and the names of its metrics and tags. The names of `Cat.Messaging`, the meter `Cat.Messaging`, `cat.messaging.dead_letters` and `cat.messaging.dead_letters.read_failures`, live in the internal `DeadLetterMetricsService` and in a string literal. `CatTelemetryNames.Messaging` of `Cat.Telemetry` repeats the meter name.
- The dead letter gauge tags the name on the bus as `entity`, such as `queue:Orders.Contracts.Messages.ReserveStock`. The metrics of `Cat.EventProcessor` tag the `ConfigurationName` as `type`, the class name by default.
- The sender writes `CultureInfo.CurrentUICulture` in the property `Culture`. With `ApplySenderCulture` the receiver sets both `CurrentCulture` and `CurrentUICulture` to it, so the formatting of numbers and dates follows the language of the sender, and not its formatting culture when the two differ.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 2-->
#### Question 2
Does `Cat.Messaging` get a public class with its telemetry names?
- **Yes:** a public `CatMessagingTelemetry` in `Cat.Messaging.AzureServiceBus` with the meter name and the metric names, like `CatEventProcessorTelemetry`. The tags stay as they are. Small change, no break.
- **No:** a developer keeps typing the names, or uses `CatTelemetryNames.Messaging` of `Cat.Telemetry`.

Recommendation: yes. A developer who builds an alert finds the names in the same way for both modules.
<!-- region end: Question 2-->

<!-- region start: Question 3-->
#### Question 3
Does the sender also send its formatting culture?
- **A second property:** the sender writes `CurrentCulture` in a new property, and the receiver sets each culture from its own property. A message without the new property keeps today's behavior. Changes both modules and the outbox keeps the property by itself.
- **Docs only:** the module readmes say that the receiver uses the culture of the language for the formatting too.

Recommendation: docs only. The two cultures are the same in most services, and a second property is one more contract between the services.
<!-- region end: Question 3-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

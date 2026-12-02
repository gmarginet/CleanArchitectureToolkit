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

#### Decided
- `CatMessageChecks.Check` refuses a type that is both an event and a command, or neither, with an `ArgumentException` that names the type. It reads the interfaces of the type. The owner decided this on 2026-12-02.
- So the senders and `FakeMessageSender` fail for the same reason. A test covers the sender and one covers the fake.
- A name resolver of the developer is not involved: `PublishAsync` or `SendAsync` already sets the kind.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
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
- `Cat.Messaging.AzureServiceBus`, where the meter lives, references only `Cat.Messaging.Abstractions`.

#### Decided
- **A public `CatMessagingTelemetry` in `Cat.Messaging.AzureServiceBus`.** It holds the meter name, the gauge name and the counter name, next to the meter, like `CatEventProcessorTelemetry`. `DeadLetterMetricsService` uses it. The tags stay as they are. The owner decided this on 2026-12-02.
- **The sender sends both cultures, with the names of .NET.** The owner decided this on 2026-12-02.
  - `CatMessageProperties.Culture` holds `CurrentCulture`, the formatting of numbers and dates.
  - A new `CatMessageProperties.UICulture` holds `CurrentUICulture`, the language.
  - The sender writes neither for the invariant culture, as today.
  - With `ApplySenderCulture` the receiver of `Cat.EventProcessor` sets each culture from its own property.
  - A message without `UICulture` works as today: the receiver sets both cultures from `Culture`. So a message from a sender that is not upgraded yet, or a row in the outbox from before the upgrade, keeps its language.
  - The other way round changes: a receiver that is not upgraded yet reads `Culture` of an upgraded sender as both cultures, so it gets the formatting culture as its language. Both module readmes tell the developer to upgrade the receivers before the senders.
  - The XML docs of `CatMessageProperties` and the culture chapters of both module readmes change.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

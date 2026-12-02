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
- [Phase 1](#phase-1)
- [Phase 2](#phase-2)
<!-- region end: Phases-->

<!-- region start: Phase 1-->
## Phase 1

**Kind:** fix

### Description
<!-- region start: PhaseDescription-->
A check of `Cat.Messaging` and `Cat.EventProcessor` side by side found places where the receiving side behaves differently from the sending side. This phase fixes the ones that break a developer's service.

#### What the code does today
- **Sessions on an event.** `CatMessageAttribute.RequiresSession` says only a command message uses it. Still, the sender asks a `SessionId` for an event with it (`CatMessageSenderBase.cs`), and the listener opens a session processor on the subscription of such an event (`ServiceBusListener.cs`). `EnsureSubscriptionsAsync` creates that subscription without sessions (`EventProcessorTopology.cs`). The processor then fails on every retry, and the health check stays unhealthy. No test of the module covers sessions.
- **Bad message types.** `EnsureTopologyAsync` of `Cat.Messaging` checks every message type before its first call to the bus, and names every bad type in one error. The receiving side checks a type only when it gets to it. A generic type without a name, a name of more than 260 characters, or a type that is no event and no command fails in `StartAsync` after the earlier processors started, and in `EnsureSubscriptionsAsync` after some subscriptions were created. `Receive<TMessage>` only asks for a class that is an `ICatMessage` and an `ICatServiceRequest`.
- **Two deploys at once.** `EnsureTopologyAsync` counts an entity that another deploy made between the check and the create as skipped, by catching `MessagingEntityAlreadyExists`. `EnsureSubscriptionsAsync` does not catch it, so the second deploy fails.
- **The subscription name.** `EnsureSubscriptionsAsync` throws without a `SubscriptionName`, also when the service declares no event. The listener asks it only when there is an event.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 1-->
#### Question 1
What happens to an event type with `RequiresSession`?
- **Support it:** `EnsureSubscriptionsAsync` sets `RequiresSession` on the subscription after `ConfigureSubscription`, like `ConfigureQueue` does for a queue. The XML docs of `CatMessageAttribute`, the module readme of `Cat.Messaging` and this module readme change. Small change, plus a test of the subscription options.
- **Refuse it:** the sender, `EnsureTopologyAsync` and the start of the listener throw for an event with `RequiresSession`. Changes both modules and `FakeMessageSender`, and takes away a feature that the listener has today.

Recommendation: support it. The listener already handles it, and events in order per session are a normal feature of Azure Service Bus.
<!-- region end: Question 1-->

<!-- region start: Question 2-->
#### Question 2
When does the receiving side check the declared message types?
- **At the start, all at once:** `StartAsync` and `EnsureSubscriptionsAsync` first ask the name, the kind and the session of every declared type, and throw one error that names every bad type before the first processor or subscription. Same behavior as `EnsureTopologyAsync`.
- **In `AddCatEventProcessor`:** fails even earlier, but the name resolver comes from the container, and a developer can replace it, so the check would use the default rules and not theirs.
- **As today:** each type fails when the loop gets to it.

Recommendation: at the start, all at once. It matches the sending side and respects a name resolver of the developer.
<!-- region end: Question 2-->

<!-- region start: Question 3-->
#### Question 3
Does `EnsureSubscriptionsAsync` follow `EnsureTopologyAsync` for two deploys at once and for the subscription name?
- **Yes:** catch `MessagingEntityAlreadyExists` and count the subscription as skipped, and ask the `SubscriptionName` only when a declared type is an event. Small change with two unit tests.
- **No:** keep the current behavior and document it in the module readme.

Recommendation: yes. A developer expects the two topology helpers to act the same in one deployment step.
<!-- region end: Question 3-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

<!-- region start: Phase 2-->
## Phase 2

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
Names that differ between the sending and the receiving side, found in the same check as phase 1.

#### What the code does today
- The public mapper of the sending side is `CatServiceBusMessageMapper` in `Cat.Messaging.AzureServiceBus`. The public mapper of the receiving side is `ServiceBusIncomingMessageMapper` in `Cat.EventProcessor.AzureServiceBus`, without the `Cat` prefix.
- Both are in the released `rc` packages, so a rename breaks code that uses them.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 4-->
#### Question 4
Do the two mappers get matching names?
- **Rename the receiving mapper:** `ServiceBusIncomingMessageMapper` becomes `CatServiceBusIncomingMessageMapper`. Breaks code that calls it, so it belongs before `v1.0.0`.
- **Keep both names:** no break, the names stay different.

Recommendation: rename the receiving mapper before `v1.0.0`. Most types of the toolkit carry the `Cat` prefix, and few developers call the mapper themselves.
<!-- region end: Question 4-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

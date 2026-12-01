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
- [Phase 2](#phase-2)
<!-- region end: Phases-->

<!-- region start: Phase 2-->
## Phase 2

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
Review of 2026-12-01 by the cat-internal-review-module skill.

#### Findings
- The Azure Service Bus transport only takes a connection string. A developer on managed identity has no documented way. `Extensions/ServiceCollectionExtensions.cs:28` of `Cat.Messaging.AzureServiceBus`. Confirmed.
- An empty connection string is not caught at startup. The first send fails, or the outbox sender fails on every round. `Extensions/ServiceCollectionExtensions.cs:40` of `Cat.Messaging.AzureServiceBus`. Confirmed in the code.
- The developer skill `cat-add-message` does not set up the dead letter metric or an alert, and does not mention the name as part of the contract. `claudeskills/skills/cat-add-message/SKILL.md`. Confirmed.
- `Cat.UnitTesting.Messaging` has no fake for `ICatSystemMessageSender`, and `FakeMessageSender` is kinder than the real sender. `FakeMessageSender.cs`. Confirmed.

#### Decided
- Question 11: `CatServiceBusOptions` gets `FullyQualifiedNamespace` and `Credential`, a `TokenCredential` of `Azure.Core`. When the connection string is empty, both `ServiceBusClient` and `ServiceBusAdministrationClient` use them. The module takes no reference to `Azure.Identity`, the developer passes their own credential, such as `DefaultAzureCredential`. It gets unit tests and a chapter in the module readme. The owner chose this on 2026-12-01.
- Question 12: `CatServiceBusOptions` is validated at startup with `ValidateOnStart`. It needs a connection string, or a `FullyQualifiedNamespace` with a `Credential`. `AddCatMessagingAzureServiceBus` adds the rule only when no `ServiceBusClient` is registered yet, so a developer who registers their own clients before the call is not blocked. The XML doc names that order. It gets unit tests for both paths. The owner chose this on 2026-12-01.
- Question 13: `FakeMessageSender` implements `ICatMessageSender` and `ICatSystemMessageSender`, and `SentMessage` records which one was used. The checks of the sender move to a public static class in `Cat.Messaging`: the null check, a value type, an empty `MessageId` and a missing `SessionId` for a queue with sessions. They live in `CatMessageSenderBase.CheckMessage` today. The real sender and the fake both call it, so a test fails for the same reasons as production. `Cat.UnitTesting.Messaging` gets a reference to `Cat.Messaging`, which only lands in test projects. The tests and the module readme of `Cat.UnitTesting` change with it. The owner chose this on 2026-12-01.
- Question 14: the developer skill `cat-add-message-handler` gets a step that offers `AddCatDeadLetterMetric` with the queue or subscription the new handler reads, and an alert on `cat.messaging.dead_letters` and on the counter `cat.messaging.dead_letters.read_failures`. The receiving side owns the dead letters and knows the names. `cat-add-message` gets no step. Its row in `claudeskills/README.md` changes with it. The owner chose this on 2026-12-01.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

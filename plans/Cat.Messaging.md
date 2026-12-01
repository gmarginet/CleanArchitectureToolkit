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
Review of 2026-12-01 by the cat-internal-review-module skill.

#### Findings
- Two message types with the same class name in different `Contracts` projects share one queue or topic and one subject. A receiver gets the other message and reads it with lenient JSON. `CatMessageNameResolver.cs:17`. Confirmed for the sender, suspected for what the handler then does.
- A message with `MessageId` set to `Guid.Empty`, or the same instance sent twice, is dropped by the duplicate detection of the bus without an error. The sender never checks it. `CatMessageSenderBase.cs:65`, `CatServiceBusMessageMapper.cs:22`. Confirmed.
- One queue or subscription in the dead letter metric that cannot be read stops the counts of every other entity. The gauge keeps old counts, or shows nothing at all. `DeadLetterMetricsService.cs:52`, `DeadLetterMetricsService.cs:78`. Confirmed.
- `ICatSystemMessageSender` sends a message without a token when the provider returns null or empty for the system. The readme says it throws instead of sending an anonymous message. `CatMessageSenderBase.cs:84`, `modules/Cat.Messaging/README.md` chapter "Send work that has no user". Confirmed.
- The token of the user is taken when the message is accepted. With the outbox, a row can be sent up to about an hour later, and the receiver checks the lifetime against the time the bus got it. `CatMessageSenderBase.cs:83`. Suspected.
- A rename of a message class changes its queue or topic. Messages on the bus and outbox rows still go to the old name. The readme does not warn. `CatMessageNameResolver.cs:17`, `modules/Cat.Messaging/README.md` chapter "Names and sessions". Confirmed.
- A message type with `RequiresSession` is accepted without a session ID. The send fails later at the bus, and with the outbox it fails on every try. `CatMessageSenderBase.cs:67`. Suspected for the answer of the bus.
- `PollInterval` of the dead letter metric is not validated. A negative value stops the host, zero calls the administration API without a pause. `DeadLetterMetricsService.cs:65`. Confirmed in the code.
- The readme chapter "Declare a message" says the `Contracts` project references only `Cat.Messaging.Abstractions`, and its samples lack `ICatServiceRequest`. `Cat.EventProcessor` needs it, so a receiver that follows the readme does not compile. `modules/Cat.Messaging/README.md` chapter "Declare a message", `CatEventProcessorBuilder.cs:40`. Confirmed.
- `EnsureTopologyAsync` stops halfway at a type that is both an event and a command, and skips a struct message type although `CatMessageAttribute` allows structs. `ServiceBusTopology.cs:40`, `ServiceBusTopology.cs:98`. Confirmed.

#### Decided
- Question 1: the name convention uses the full name of the type, with its namespace, so two services that both declare `StatusChanged` get two topics. `[CatMessage(Name = "...")]` still overrides it. The owner chose this on 2026-12-01, because the demo is the only setup that runs today, so no developer has queues or topics to move. `CatMessageNameResolver.GetName` is the one place that makes the name. The sender, the topology helpers of `Cat.Messaging` and `Cat.EventProcessor`, the listener and the endpoint of `Cat.EventProcessor.Minimal.Api` all call it. The demo gets new queues and topics, and its outbox rows with the old names can be deleted.
- Question 15: the `+` of a nested type becomes a period, so `Orders.Contracts.Messages+StatusChanged` goes to `Orders.Contracts.Messages.StatusChanged`. The resolver throws a clear error for a generic message type and for a name longer than 260 characters, unless `[CatMessage(Name = "...")]` sets the name. The owner chose this on 2026-12-01. On the emulator on 2026-12-01, a topic and a queue with periods in the name, such as `Cat.Demo.OrderService.Contracts.Messages.ReserveStock`, were created and took a message. A name of 260 characters worked, and one of 261 made the administration client of the SDK throw an `ArgumentOutOfRangeException` before any call to the bus.
- Question 2: the sender throws an `ArgumentException` that names the message type when `MessageId` is `Guid.Empty`. It gets a unit test and a line in the chapter "Declare a message" of the module readme. The owner chose this on 2026-12-01. One instance sent twice is not a bug: the bus drops the second one on purpose, so a retry is safe.
- Question 3: `DeadLetterMetricsService` reads each queue and subscription on its own. A failure logs a warning with the name of the entity and leaves that entity out of the gauge for that round, so a frozen count never hides a broken entity. A counter `cat.messaging.dead_letters.read_failures` with the entity as a tag counts the failures, so a developer can alert on a metric that stopped working. It gets a unit test with a fake administration client and a line in the module readme. The owner chose this on 2026-12-01.
- Question 4: both senders throw an `InvalidOperationException` that names the message type when they ask `ICatTokenProvider` for `CatTokenSubject.System` and get null or an empty string. That covers `ICatSystemMessageSender` and a scheduled message of `ICatMessageSender`. An empty token for `CatTokenSubject.CurrentUser` still sends the message without a token, as today. The XML doc of `ICatTokenProvider` and the module readme say so, with unit tests. `DemoMessageTokenProvider` and its XML doc change too, because they now send without a token on purpose. The owner chose this on 2026-12-01.
- Question 5: the module readmes of `Cat.Messaging` and `Cat.Outbox` say that a message the outbox sends after the token of its user expired is dead lettered as `Unauthorized`. The fix is to send the work again with a fresh token, because a resubmitted dead letter keeps the expired token. The owner chose this on 2026-12-01. A fix in code belongs to `Cat.Outbox` and `Cat.EventProcessor`, not to this module. The review checklist got a class for it under Security, so the reviews of those modules check it.
- Question 6: the chapter "Names and sessions" of the module readme says that the full name of the type is part of the contract. A rename, or a move to another namespace, changes the queue or topic. Pin the name with `[CatMessage(Name = "...")]` before the move, and deploy the receivers before the sender. The template and the skill do not write the attribute by default. The owner chose this on 2026-12-01.
- Question 7: the sender throws an `ArgumentException` that names the message type when the type has `[CatMessage(RequiresSession = true)]` and the message has no `SessionId`, because it does not implement `ICatSessionMessage` or its `SessionId` is empty. It gets a unit test. With the outbox the error comes in the handler, so nothing is committed. The owner chose this on 2026-12-01. On the emulator on 2026-12-01, a send without `SessionId` to a queue with sessions failed with an `InvalidOperationException` of the SDK: "The SessionId was not set on a message, and it cannot be sent to the entity." The message does not name the message type.
- Question 8: `CatDeadLetterMetricsOptions` is validated at startup with `ValidateOnStart`. `PollInterval` must be longer than zero, with a message that names the setting, as `Cat.Outbox` does for its intervals. It gets a unit test. The owner chose this on 2026-12-01.
- Question 9: the chapter "Declare a message" of the module readme keeps "references only `Cat.Messaging.Abstractions`" as the base. It adds that when a CAT service receives the message with `Cat.EventProcessor`, the message also implements `ICatServiceRequest` and the `Contracts` project references `Cat.ServiceRequests.Abstractions`. The samples show that case, as the templates and the demo do. The owner chose this on 2026-12-01.
- Question 10: `EnsureTopologyAsync` collects all message types and checks them before the first call to the bus. It throws one error that names every bad type, such as a type that is both an event and a command. An entity that another deploy made in the meantime, `MessagingEntityAlreadyExists`, counts as skipped. `CatMessageAttribute` drops `AttributeTargets.Struct`, so the toolkit has one shape for a message: a class, records included. `Cat.EventProcessor` and `Cat.ServiceRequests` already require a class. It gets unit tests. The owner chose this on 2026-12-01, before `v1.0.0`, so the breaking change needs no upgrade chapter.
- Question 16: the sender throws an `ArgumentException` that names the type when the message is a value type, also without `CatMessageAttribute`. It sits with the checks of questions 2 and 7, and gets a unit test. The owner chose this on 2026-12-01.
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
Review of 2026-12-01 by the cat-internal-review-module skill.

#### Findings
- The Azure Service Bus transport only takes a connection string. A developer on managed identity has no documented way. `Extensions/ServiceCollectionExtensions.cs:28` of `Cat.Messaging.AzureServiceBus`. Confirmed.
- An empty connection string is not caught at startup. The first send fails, or the outbox sender fails on every round. `Extensions/ServiceCollectionExtensions.cs:40` of `Cat.Messaging.AzureServiceBus`. Confirmed in the code.
- The developer skill `cat-add-message` does not set up the dead letter metric or an alert, and does not mention the name as part of the contract. `claudeskills/skills/cat-add-message/SKILL.md`. Confirmed.
- `Cat.UnitTesting.Messaging` has no fake for `ICatSystemMessageSender`, and `FakeMessageSender` is kinder than the real sender. `FakeMessageSender.cs`. Confirmed.

#### Decided
- Question 11: `CatServiceBusOptions` gets `FullyQualifiedNamespace` and `Credential`, a `TokenCredential` of `Azure.Core`. When the connection string is empty, both `ServiceBusClient` and `ServiceBusAdministrationClient` use them. The module takes no reference to `Azure.Identity`, the developer passes their own credential, such as `DefaultAzureCredential`. It gets unit tests and a chapter in the module readme. The owner chose this on 2026-12-01.
- Question 12: `CatServiceBusOptions` is validated at startup with `ValidateOnStart`. It needs a connection string, or a `FullyQualifiedNamespace` with a `Credential`. `AddCatMessagingAzureServiceBus` adds the rule only when no `ServiceBusClient` is registered yet, so a developer who registers their own clients before the call is not blocked. The XML doc names that order. It gets unit tests for both paths. The owner chose this on 2026-12-01.
- Question 13: `FakeMessageSender` implements `ICatMessageSender` and `ICatSystemMessageSender`, and `SentMessage` records which one was used. The checks of questions 2, 7 and 16 and the null check move to a public static class in `Cat.Messaging`. The real sender and the fake both call it, so a test fails for the same reasons as production. `Cat.UnitTesting.Messaging` gets a reference to `Cat.Messaging`, which only lands in test projects. The tests and the module readme of `Cat.UnitTesting` change with it. The owner chose this on 2026-12-01.
- Question 14: the developer skill `cat-add-message-handler` gets a step that offers `AddCatDeadLetterMetric` with the queue or subscription the new handler reads, and an alert on `cat.messaging.dead_letters` and on the counter `cat.messaging.dead_letters.read_failures` of question 3. The receiving side owns the dead letters and knows the names. `cat-add-message` gets no step. Its row in `claudeskills/README.md` changes with it. The owner chose this on 2026-12-01.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

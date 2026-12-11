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

# Plans for `Cat.Responses` <!-- omit in toc -->  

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

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
A handler can say more than the response types of today, mainly that the caller has to try again later. `CatResponseType` has `BadRequest`, `NotFound`, `Conflict`, `Unauthorized`, `Forbidden` and `InternalServerError` as failures. The success types look complete.

#### Facts
Read in the code on 2026-12-10. The paths start in `modules/`.

- A handler that knows that something it depends on is down, or that a quota is used up, can only answer `InternalServerError` or a type that does not fit.
- A new type that no other module knows is handled as a failure that never goes away: the receiver dead letters the message, the retry rules do not try it again, and a job stops. `Cat.EventProcessor/Cat.EventProcessor/CatFailureTable.cs:79`, `Cat.Resilience/Cat.Resilience.Commands/CatRetryRule.cs:14`, `Cat.Scheduling/Cat.Scheduling/CatJobRunner.cs:119`.
- A `switch` of a developer on the type that throws for an unknown one throws for a new type. `ToHttpStatusCode` of `Cat.Minimal.Api` is written that way.

#### Decided
- Two failure types are added, `ServiceUnavailable` with status 503 and `TooManyRequests` with status 429. No type for 422, so a request that is not valid stays `BadRequest`. The owner decided this on 2026-12-10.
- Both new types are tried again by default. The retry rules for commands and queries and a job try them again, and the receiver of messages abandons the message. A developer switches it off with `NeverRetryOn<T>` or the settings of the receiver. The owner decided this on 2026-12-10.
- A response of a new type carries an optional time to wait. The minimal API sets the `Retry-After` header, the API client reads it, and the retry rules and jobs respect it. The owner decided this on 2026-12-10. The message receiver respects it in [phase 2](#phase-2).
- A setting holds the longest wait, 1 minute by default. A longer time is cut to it, and the try still happens. The retry rules and jobs use it. The receiver has its own, see [phase 2](#phase-2). The owner decided this on 2026-12-10.
- The time to wait lives on a separate interface that `CatResponse` implements, so an own `ICatResponse` of a developer keeps compiling. The owner decided this on 2026-12-10.
- The rate limiter of the API gateway sets the `Retry-After` header, on every target framework of the gateway. On net10.0 the time can be longer than needed. The owner decided this on 2026-12-10.

#### Facts on waiting
Read in the code and on Microsoft Learn on 2026-12-10. The paths start in `modules/`.

- The rate limiter of the API gateway sets no `Retry-After` header, `Cat.Api.Gateway/Cat.Api.Gateway/CatApiGatewayExtensions.cs:170`.
- The gateway uses a fixed window limiter. It [reports the time to wait](https://learn.microsoft.com/aspnet/core/performance/rate-limit?view=aspnetcore-11.0#rate-limiting-partitions) of a rejected request, and an application copies it to the header itself. Only [.NET 11 reports the time to the next window](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0#miscellaneous).
- A probe of 2026-12-10 with a window of 30 seconds confirmed that. .NET 10.0.14 reported 30 seconds for every rejected call, also 2 seconds before the next window. .NET 11.0.0 reported the time that was left.
- `CatApiException` has the headers of the answer, and the HTTP retries of `Cat.Resilience` already respect `Retry-After`, `Cat.Resilience/Cat.Resilience/Extensions/HttpClientBuilderExtensions.cs:74`.

#### Notes for the build
A new type is handled in each of these places, in one phase:
- `CatResponseType` and the factories of `CatResponse`, with a value, without one and in `CatResponse.List`.
- `ToHttpStatusCode` and `ToTitle` in `Cat.Minimal.Api/Cat.Minimal.Api/Extensions/CatResponseTypeExtensions.cs`, and the OpenAPI responses.
- `CatApiCall` of `Cat.Api.Client`, so the type survives a call between services. What it does with other statuses is in [How errors map to a response](../modules/Cat.Api.Client/README.md#how-errors-map-to-a-response) of the module readme.
- The retry rules of `Cat.Resilience` for commands and queries, `CatFailureTable` and `CatJobRunner`.
- `Cat.Caching` and `CatIs` of `Cat.UnitTesting` need no change, read on 2026-12-10. The cache only stores successes and `NotFound`, so a new failure type goes past it. `CatIs` has no list of types.
- `AddRateLimiting` of `Cat.Api.Gateway` sets the header of a rejected request, with a test.
- The module readmes of Responses, Minimal.Api, Api.Client, Api.Gateway, Commands, Queries, ServiceRequests, Resilience, Scheduling and EventProcessor, and the skills in `claudeskills/`.
- The commit message names the new types, because a `switch` of a developer can throw for them.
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
The message receiver waits before it takes a message again, when the response says how long.

#### Needs
- [Phase 1](#phase-1), for the new types and the time on a response.

#### Facts
Read in the code and on Microsoft Learn on 2026-12-10. The paths start in `modules/`.

- An abandoned message is [available again at once](https://learn.microsoft.com/dotnet/api/azure.messaging.servicebus.processmessageeventargs.abandonmessageasync), and its delivery count goes up. `CatSettlement` has no delay, `Cat.EventProcessor/Cat.EventProcessor.Abstractions/CatSettlement.cs`.
- Queues and topics of the toolkit have duplicate detection, `Cat.Messaging/Cat.Messaging.AzureServiceBus/ServiceBusTopology.cs:118` and line 130, and set no window of their own. [Scheduled messages count too](https://learn.microsoft.com/azure/service-bus-messaging/duplicate-detection#how-it-works), so a scheduled copy with the same message id can be dropped without an error.
- A copy sent to a topic reaches every subscription, not only the one that failed.
- A [deferred message](https://learn.microsoft.com/azure/service-bus-messaging/message-deferral) is only received again by its sequence number, and it does not expire until someone asks for it.
- The lock renewal of a message starts before its handler runs, so the time of the handler counts. Read in `ReceiverManager.cs` of `Azure.Messaging.ServiceBus` 7.21.0.
- The lock renewal of a session starts once, when the processor accepts the session. All messages and waits of that session share it. Read in `SessionReceiverManager.cs` of the same version.
- A handler can renew the session lock itself with `RenewSessionLockAsync`, and the processor then moves its own expiry time too. Read in `ProcessSessionMessageEventArgs.cs` of the same version, not tried.

#### Probe of the wait
A probe of 2026-12-10 on the Service Bus emulator 2.0.0 with `Azure.Messaging.ServiceBus` 7.21.0 on net10.0 waited 45 seconds with a lock of 30 seconds, then abandoned. It used the processors of the SDK directly, not the listener, the receiver or the inbox of the toolkit, and not the cloud service.

- The abandon after 45 seconds succeeded, and the same message came back with delivery count 2. In a session queue it came back before the next message of its session, and another session went on.
- With one call the next message waited. With two calls it was handled at once.
- On a topic only the subscription that abandoned got the message again.
- Every wait uses one delivery. With a limit of 3 the message went to the dead letter queue after the third wait. So a long rate limit can dead letter a message.
- A wait on the token that the processor gives its handler ended the moment the processor stopped, and the message was available again.
- With a prefetch of 5 the locks of the messages that waited in the prefetch ran out. Their handler ran, completing failed, and they were handled again. Prefetch is off by default, and a developer can turn it on.
- A scheduled copy with the same message id was dropped by duplicate detection, without an error.
- A lock renewal that was set to 5 seconds showed no lost lock either, so the probe does not show that the renewal kept the lock. To check on the cloud service.

#### Notes for the build
- The wait uses the token of the processor. The listener gives its handlers another one, which is cancelled only when the shutdown time runs out, `Cat.EventProcessor/Cat.EventProcessor.AzureServiceBus/ServiceBusListener.cs:94`.
- The time to wait has to travel from the receiver to the listener, so `CatSettlement` or `CatSettlementResult` of `Cat.EventProcessor.Abstractions` changes. The commit message names it.
- The listener can wait after the receiver returns, so the claim of the inbox is released and the scope of the message is gone during the wait.
- Integration tests cover the wait on a queue, a session queue and a topic, and a stop during the wait.
- The emulator kept a lock that it should have lost, so test the session lock renewal on a real Service Bus namespace.

#### Decided
- The receiver respects the time to wait of a response. The owner decided this on 2026-12-10, to get it right before the first stable release.
- The receiver waits while it holds the lock of the message, and then abandons it. The message, its id, the order of a session and the inbox stay as they are, and no copy is made. The owner decided this on 2026-12-10.
- The wait takes one call of the processor, by default the only one, so other messages of that type wait too. The module readme says so, and that a developer can allow more calls for a type.
- The receiver has its own longest wait, 4 minutes by default. A longer time is cut to it. The owner decided this on 2026-12-10.
- A developer sets that wait per message type, in `CatReceiveOptions`, next to `MaxConcurrentCalls`. There is no setting for the whole service. The owner decided this on 2026-12-10.
- For a type without sessions, the wait stays within the [lock renewal](https://learn.microsoft.com/dotnet/api/azure.messaging.servicebus.servicebusprocessoroptions.maxautolockrenewalduration) of 5 minutes by default. The default of 4 minutes leaves room for the time the handler runs before the wait.
- When the lock renewal of a type without sessions is shorter than its wait, the listener cuts the wait to stay within the renewal, and warns once. A developer can lower the renewal with `ConfigureProcessor`. The owner decided this on 2026-12-10.
- For a type with sessions, the listener renews the session lock itself during the wait, so the message gets its full wait. The owner decided this on 2026-12-10.
- The listener does not wait for a message type with prefetch, and warns once. It abandons the message at once, so a rate limited message of that type can use up its deliveries fast. A developer turns prefetch on with `ConfigureProcessor` or `ConfigureSessionProcessor`. The module readme says so. The owner decided this on 2026-12-10.
- A rate limit that lasts longer than the deliveries still dead letters the message. A queue or subscription allows [10 deliveries by default](https://learn.microsoft.com/azure/service-bus-messaging/service-bus-dead-letter-queues#maximum-delivery-count), and the toolkit does not raise that. The module readme says so. The owner decided this on 2026-12-10.
- The receiver has its own phase, so the types, the header, the client, the retry rules and jobs do not wait on it. Until this phase is built the receiver abandons such a message at once. The owner decided this on 2026-12-10.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

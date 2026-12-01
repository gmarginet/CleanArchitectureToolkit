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
Review of 2026-12-01 by the cat-internal-review-module skill.

#### Findings
- A message with a scheduled time skips the lifetime check of its token, and the sender sets that time. Anyone with the send right can replay any expired token, also the token of a user, by scheduling a copy. `CatMessageTokenValidator.cs:49`, `ServiceBusIncomingMessageMapper.cs:26`, module readme chapter "Who sent the message and what may it do". Confirmed in the code.
- An exception in a handler is never logged with its stack trace or its message. The listener logs only the name of the exception type as a warning, and the bus dead letters the message after the last delivery with no trace of the cause. A dead letter is logged as a warning too. `CatMessageReceiver.cs:117`, `ServiceBusListener.cs:201`, `ServiceBusListener.cs:206`. Confirmed.
- The health check stays healthy or degraded when a queue or subscription is missing or the service lacks the right to read it, because the SDK processor keeps retrying and `IsProcessing` stays true. The module readme promises unhealthy. `EventProcessorHealthCheck.cs:27`, module readme chapter "Add the health check". Suspected.
- With `UseInbox` on, a handler that saves nothing, such as one that sends a mail, never saves the inbox row. A repeated message runs the handler again, with no error and no log. The service template turns the inbox on for every message type and says a message is handled once. `CatMessageReceiver.cs:105`, `templates/Cat.Templates/content/service/ServiceName.Api/Extensions/MessageHandlerExtensions.cs:21`, skill `cat-add-message-handler` step 5. Confirmed.
- A second call to `AddCatEventProcessor` replaces the first registry without an error. The listener never reads the message types of the first call. `Cat.EventProcessor/Extensions/ServiceCollectionExtensions.cs:42`. Confirmed in the code.
- With `AddCatEventProcessorAuthorization` and no JWT bearer scheme registered, every message that carries a token is dead lettered as `Unauthorized`, also for a message type without a rule. The startup check does not look for the scheme. `CatMessageTokenValidator.cs:35`, `CatMessageAuthorizer.cs:41`, `AuthorizationStartupCheck.cs:25`. Suspected for the exact failure of the default options.
- The module readme says the listener finishes the running messages at shutdown. The SDK cancels the token of a running handler when it stops, the receiver throws, and the message stays locked until its lock expires, with one more delivery counted. `CatMessageReceiver.cs:113`, `ServiceBusListener.cs:70`, module readme chapter "Competing consumers and shutdown". Suspected.
- An exception of the JSON reader that is not a `JsonException`, such as a `NotSupportedException` or an `InvalidOperationException` for a type it cannot build, leaves `ReceiveAsync`, which the XML doc says never throws. The message is retried until the bus dead letters it with no reason. `CatMessageReceiver.cs:48`, `ICatMessageReceiver.cs:13`. Confirmed in the code, suspected for which types throw what.
- The keys of `FailureOverrides` are case sensitive, and a key that names no response type is ignored without a warning. `CatReceiveOptions.cs:52`, `CatFailureTable.cs:29`. Confirmed.
- Two message types with the same class name in two namespaces share one configuration section, and the development endpoint always runs the first one. `Cat.EventProcessor/Extensions/ServiceCollectionExtensions.cs:39`, `EndpointRouteBuilderExtensions.cs:55`. Confirmed.
- The module readme says the development endpoint has no tests, but `DevEndpointTests` exists. The settlement in the listener, `HandleAsync`, has no test. Module readme chapter "What is not built yet", `ServiceBusListener.cs:187`. Confirmed.

#### Decided
- Question 1: `CatMessageAuthorizationOptions` gets a setting `MaxScheduleDelay`, 7 days by default. A scheduled message passes the lifetime check only when its token expired less than `MaxScheduleDelay` before the message arrived. The signature, the issuer and the audience are checked as today. It gets unit tests and a line in the module readme. The module readme of `Cat.Sagas` says that a timeout of a saga must stay below `MaxScheduleDelay`, because `CatMessageSender` gives a scheduled message the token of the system and a longer timeout is dead lettered as `Unauthorized`. The owner chose this on 2026-12-01.
- Question 2: the receiver logs an exception of a handler as a warning with its stack trace, the message type and the message ID. The abandon puts the exception type and its message on the message as application properties, so they show in the dead letter queue. A dead letter that the module makes itself, such as `InvalidMessage` or `Unauthorized`, is logged as an error. It gets unit tests and a line in the module readme, which says that the text of an exception is stored on the bus. The alert stays the dead letter gauge of `Cat.Messaging`. The listener cannot log the last delivery apart, because `MaxDeliveryCount` is a setting of the entity and reading it needs the manage right. The owner chose this on 2026-12-01.
- Question 3: `ListenerStatus` keeps, per entity, the time of the last fatal error, a `ServiceBusException` with the reason `MessagingEntityNotFound` or an `UnauthorizedAccessException`. The health check is unhealthy while that time is less than 5 minutes ago. The SDK reports the error again on every retry, so a lasting problem stays unhealthy and a fixed one turns healthy by itself, also for a quiet entity. Other errors keep the degraded window of today. The module readme says to use the check for readiness or an alert, not for liveness, because a restart does not bring back a missing entity. It gets unit tests. The owner chose this on 2026-12-01. On the emulator on 2026-12-01, a processor on a subscription that does not exist kept `IsProcessing` true for 3 minutes, and reported a `ServiceBusException` with the reason `MessagingEntityNotFound` about every 7 seconds, so the window of 5 minutes stays unhealthy while the problem lasts.
- Question 4: `ICatHandledMessages` and `ICatInboxStore` get a method that saves the inbox row only when it is still pending. The receiver calls it only when the handler returned a success response, because a save after a failure would also write the changes that the handler left unsaved, and a failure that is settled as `Complete` is not delivered again. A handler that saved the row itself leaves nothing to save. The new method breaks a store of the developer, which needs no upgrade chapter before `v1.0.0`. It gets unit tests, integration tests on SQL Server and PostgreSQL in `integrationtests/`, and a line in the module readmes of `Cat.EventProcessor` and `Cat.Inbox`. A crash between the side effect and the save still runs the handler twice. A setting that saves the row before the handler is left out until a developer asks for it. The owner chose this on 2026-12-01.
- Question 5: a second call to `AddCatEventProcessor` adds its message types to the registry of the first call, so a saga can declare its answers in an extension file of its own next to the handlers of the template. A message type that two calls declare throws, because its settings would clash. Two calls that disagree on `ApplySenderCulture` throw, because it is one setting for the whole service. It gets unit tests. The XML doc and the module readmes of `Cat.EventProcessor` and `Cat.Sagas` say that a call adds to the calls before it. The owner chose this on 2026-12-01.
- Question 6: `AuthorizationStartupCheck` reads the `JwtBearerOptions` of `AuthenticationScheme`, the options that the validator reads. It stops the start when they have no `Authority`, no `MetadataAddress`, no `ConfigurationManager` and no signing key, with a message that names the scheme. It does not use `IAuthenticationSchemeProvider`, because a worker without `AddAuthentication` has none, and a worker that only configures the options works today. It gets unit tests and a line in the module readme. A wrong value, such as a mistyped authority, still passes. The owner chose this on 2026-12-01.
- Question 7: a running handler gets a token that is cancelled only when the stop of the host runs out of time, `HostOptions.ShutdownTimeout`, and not the token of the SDK, which is cancelled when the stop starts. A handler that finishes in time is completed as usual, so the promise of the module readme holds. When the time runs out, the listener abandons the message with a token of its own, so another instance takes it at once and does not wait for the lock. An abandon counts as a delivery too. It gets unit tests and a line in the module readme. The owner chose this on 2026-12-01. On the emulator on 2026-12-01, `StopProcessingAsync` cancelled the token of a running handler at once, the handler threw, the stop returned, and the SDK reported no error. The message stayed locked until its lock of 30 seconds ran out and came back with delivery count 2.
- Question 8: every exception of the JSON reader in `CatMessageReceiver`, not only a `JsonException`, dead letters the message with the reason `InvalidMessage` and the text of the exception. So `ReceiveAsync` keeps the promise of `ICatMessageReceiver` that it never throws for a message it cannot read. It gets a unit test. A check of the message types at startup is left out until a developer meets a type error often. The owner chose this on 2026-12-01.
- Question 9: `CatFailureTable` finds a key of `FailureOverrides` without regard to casing. It searches the keys itself, so it also works when code assigns a dictionary of its own. At startup the listener logs a warning for a key that names no built-in failure type of `CatResponseType.Failed`, or that names a success type such as `Ok`. The warning says that the key is ignored unless it is a failure type of the developer. An unknown key does not stop the start, because the response types are public and not sealed, so a developer can add a failure type of their own. It gets unit tests and a line in the module readme. The owner chose this on 2026-12-01.
- Question 10: `CatReceiveOptions` gets `ConfigurationName`. The configuration section, the development endpoint and the logs use it instead of the class name of the message type. When two declared message types share a class name and neither sets `ConfigurationName`, the start stops with a message that names both types and shows how to set one, such as `receive.ConfigurationName = "PaymentStatusChanged"`. Nothing breaks for a service without such a clash. It gets unit tests and a line in the module readme. The configuration keeps the class name and not the full name that `Cat.Messaging` uses for the queues and topics, because a key with dots cannot be set as an environment variable in every shell or platform, and a clash of sections only happens within the message types of one service. The owner chose this on 2026-12-01.
- Question 11: `ServiceBusListener.HandleAsync` becomes internal, and a test class covers every settlement with fake settle callbacks, also the properties of question 2 and the shutdown of question 7. The line in the chapter "What is not built yet" of the module readme then names only what is still checked by hand: the listener host and the run on the emulator. The owner chose this on 2026-12-01.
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

<!-- region start: Header-->
<!-- Header template: @.claude\skills\cat-internal-create-header\header.template.md, RootPath: ../.. -->
<link href="../../resources/styles/style.css" rel="stylesheet" />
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
            <img src='../../resources/logo/CatLogo.svg' alt='' width='200' style='padding: 15px; float: right; background: #121314; border-radius: 10px'/>
        </td>
    </tr>
    <tr>
        <td colspan='6' markdown='1' style='padding-left: 0; padding-right: 0; padding-top: 15px; padding-bottom: 0; border: none; border-top: 1px dashed #494949; border-bottom: 1px dashed #494949;'>

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>
<!-- region end: Header-->

<!-- region start: TemplateSkill-->
<!-- Use the cat-internal-create-module-readme skill to update this readme.-->
<!-- region end: TemplateSkill-->

# Cat.EventProcessor <!-- omit in toc -->  

<!-- region start: Intro-->
Cat.EventProcessor is the receiving side of the messaging modules. Not all work comes in over HTTP. A message on the bus is work that starts on its own. The module listens to the bus and turns every incoming message into a service request that your core handles. The worker holds no business logic.

The message is the service request. There is no mapping step. You write one `ICatServiceRequestHandler` for the message type, like for any other service request, and the decorators of `Cat.ServiceRequests` (logging, validation, tracing) work for it too.

The module settles every message for you. A handler that succeeds completes the message. A failure that will not change dead letters it, and a failure that may go away abandons it, so the bus delivers it again. Azure Service Bus is the first broker. Every broker gets its own project.  
<!-- region end: Intro-->

## Table of contents <!-- omit in toc -->  
- [NuGet packages](#nuget-packages)
- [Namespaces](#namespaces)
- [Dependencies](#dependencies)
- [Usage](#usage)
  - [Declare the message types](#declare-the-message-types)
  - [Write the handler](#write-the-handler)
  - [Register the module](#register-the-module)
  - [Settings per message type](#settings-per-message-type)
  - [What happens to a message](#what-happens-to-a-message)
  - [Create the subscriptions](#create-the-subscriptions)
  - [Change the options of Azure Service Bus](#change-the-options-of-azure-service-bus)
  - [Try a message in development](#try-a-message-in-development)
  - [Add the health check](#add-the-health-check)
  - [The inbox](#the-inbox)
  - [Repeats of the inbox](#repeats-of-the-inbox)
  - [Competing consumers and shutdown](#competing-consumers-and-shutdown)
  - [Traces](#traces)
  - [Metrics](#metrics)
  - [Log scope](#log-scope)
  - [Culture of the sender](#culture-of-the-sender)
  - [Who sent the message and what may it do](#who-sent-the-message-and-what-may-it-do)
  - [What is not built yet](#what-is-not-built-yet)

## NuGet packages  
<!-- region start: NuGet-->
[![NuGet Version](https://img.shields.io/nuget/vpre/gmarginet.Cat.EventProcessor)](#nuget-packages)

| Package | Role | Targets | Install | Downloads |
|---------|------|---------|---------|-----------|
| [Cat.EventProcessor.Abstractions](https://www.nuget.org/packages/gmarginet.Cat.EventProcessor.Abstractions/) | Contracts | netstandard2.0 | `dotnet add package gmarginet.Cat.EventProcessor.Abstractions` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.EventProcessor.Abstractions)](https://www.nuget.org/packages/gmarginet.Cat.EventProcessor.Abstractions/) |
| [Cat.EventProcessor](https://www.nuget.org/packages/gmarginet.Cat.EventProcessor/) | Implementation | netstandard2.0 | `dotnet add package gmarginet.Cat.EventProcessor` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.EventProcessor)](https://www.nuget.org/packages/gmarginet.Cat.EventProcessor/) |
| [Cat.EventProcessor.Authorization](https://www.nuget.org/packages/gmarginet.Cat.EventProcessor.Authorization/) | Optional token and policy check | net10.0, net11.0 | `dotnet add package gmarginet.Cat.EventProcessor.Authorization` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.EventProcessor.Authorization)](https://www.nuget.org/packages/gmarginet.Cat.EventProcessor.Authorization/) |
| [Cat.EventProcessor.AzureServiceBus](https://www.nuget.org/packages/gmarginet.Cat.EventProcessor.AzureServiceBus/) | Azure Service Bus listener | netstandard2.0 | `dotnet add package gmarginet.Cat.EventProcessor.AzureServiceBus` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.EventProcessor.AzureServiceBus)](https://www.nuget.org/packages/gmarginet.Cat.EventProcessor.AzureServiceBus/) |
| [Cat.EventProcessor.Minimal.Api](https://www.nuget.org/packages/gmarginet.Cat.EventProcessor.Minimal.Api/) | Optional development endpoint | net10.0, net11.0 | `dotnet add package gmarginet.Cat.EventProcessor.Minimal.Api` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.EventProcessor.Minimal.Api)](https://www.nuget.org/packages/gmarginet.Cat.EventProcessor.Minimal.Api/) |

<!-- region end: NuGet-->

## Namespaces
<!-- region start: Namespaces-->

| Namespace | What it holds |
|-----------|---------------|
| [Cat.EventProcessor.Abstractions](namespaces/Cat.EventProcessor.Abstractions/index.md) | The incoming message, the settlement, the receiver, the contract of the handled messages and the settings per message type. |
| [Cat.EventProcessor](namespaces/Cat.EventProcessor/index.md) | The receiver, the failure table, the builder for the message types, the checks at start and the module registration. |
| [Cat.EventProcessor.Authorization](namespaces/Cat.EventProcessor.Authorization/index.md) | The token validation, the user of the message and the policy check. |
| [Cat.EventProcessor.AzureServiceBus](namespaces/Cat.EventProcessor.AzureServiceBus/index.md) | The Azure Service Bus listener, the health check and the creation of the subscriptions. |
| [Cat.EventProcessor.Minimal.Api](namespaces/Cat.EventProcessor.Minimal.Api/index.md) | The development endpoint that simulates an incoming message. |

<!-- region end: Namespaces-->

## Dependencies
<!-- region start: Dependencies-->

| Module | Why Cat.EventProcessor needs it |
|--------|---------------------------------|
| [Cat.Messaging](../Cat.Messaging/README.md) | The message types, the name convention and the Azure Service Bus connection. |
| [Cat.ServiceRequests](../Cat.ServiceRequests/README.md) | The message is the service request, and its handler runs through the service request processor. |
| [Cat.Responses](../Cat.Responses/README.md) | The response of the handler decides what happens to the message. |
| [Cat.Inbox](../Cat.Inbox/README.md) | Only its abstractions, which have no dependencies of their own. The receiver uses the inbox store for the message types with the inbox on. |
| [Cat.Users](../Cat.Users/README.md) | Only the optional authorization project. It sets the user of the message. |

<!-- region end: Dependencies-->

## Usage
<!-- region start: Usage-->
### Declare the message types

A message type that the service receives is a message and a service request at the same time. The `Contracts` project of the sender references `Cat.Messaging.Abstractions` and `Cat.ServiceRequests.Abstractions`:

```csharp
using Cat.Messaging.Abstractions;
using Cat.ServiceRequests.Abstractions;

public class OrderPlaced : CatEventMessage, ICatServiceRequest
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
}
```

### Write the handler

Every service that receives the message writes its own handler. An event with several receivers works, because every service has its own handlers:

```csharp
public class OrderPlacedHandler : ICatServiceRequestHandler<OrderPlaced>
{
    public async Task<ICatResponse> HandleAsync(OrderPlaced message, CancellationToken cancellationToken = default)
    {
        await ReserveStockAsync(message.OrderId, cancellationToken);

        return CatResponse.Ok();
    }
}
```

Write the handler so that it can run twice for the same message. The bus delivers a message at least once. See [The inbox](#the-inbox) for a handler that cannot do that.

### Register the module

The module needs no project of its own. The API project of the service registers it with extension methods. It declares the message types, registers the service request module, the connection to the bus and the listener. The subscription name is the name this service uses on the topic of every event:

```csharp
using Cat.EventProcessor.AzureServiceBus.Extensions;
using Cat.EventProcessor.Extensions;
using Cat.Messaging.AzureServiceBus.Extensions;
using Cat.Messaging.Extensions;
using Cat.ServiceRequests.Extensions;

builder.Services.AddCatServiceRequestsModule(typeof(OrderPlacedHandler));
builder.Services.AddCatMessagingModule();
builder.Services.AddCatMessagingAzureServiceBus(options =>
    options.ConnectionString = builder.Configuration.GetConnectionString("messaging")!);
builder.Services.AddCatEventProcessor(builder.Configuration, processor => processor
    .Receive<OrderPlaced>()
    .Receive<ReserveStock>(options => options.MaxConcurrentCalls = 4));
builder.Services.AddCatEventProcessorAzureServiceBus(options => options.SubscriptionName = "inventory");
```

An event is read from the subscription of the service on its topic. A command message is read from its queue. The names follow the convention of `Cat.Messaging`, so `[CatMessage(Name = "...")]` works on the receiving side too. The listener starts one Azure Service Bus processor for every declared message type, and stops them together.

The listener checks every declared message type before it starts the first processor. A type that cannot get a queue or topic stops the start with one error that names every bad type, as `EnsureTopologyAsync` of `Cat.Messaging` does. Such a type is a generic type without a name, a name longer than 260 characters, or a type that is both an event and a command message. The `SubscriptionName` is needed only when the service declares an event.

The start also stops when a message type needs something that the service did not register: an inbox for `UseInbox`, or an `ICatMessageAuthorizer` for a policy or a rule. The module checks this itself, before any listener starts, so it works the same for every transport and for a service with only the development endpoint.

You can call `AddCatEventProcessor` more than once, such as once for the handlers of the service and once in an extension file of a saga. Each call adds its message types to the ones before. A message type that two calls declare stops the start, because its settings would clash. `ApplySenderCulture` is one setting for the whole service, so two calls that disagree on it stop the start too.

### Settings per message type

Set them in code, as in the example above. Whoever runs the service can also set them in the configuration, and the configuration wins, so no build is needed:

```json
{
  "CatEventProcessor": {
    "Messages": {
      "OrderPlaced": {
        "MaxConcurrentCalls": 8,
        "FailureOverrides": { "NotFound": "Complete" }
      }
    }
  }
}
```

- **`MaxConcurrentCalls`:** how many messages of this type run at the same time. The default of the bus applies when it is empty. For a message type that needs sessions it is the number of sessions at the same time. A session handles one message at a time, so it is still the number of messages at the same time. The default of the Azure Service Bus SDK is 8 sessions.
- **`Policy`:** the authorization policy of this message type, see the chapter about who sent the message.
- **`FailureOverrides`:** what to do with a failed response of a given type. See the table below.
- **`ConfigurationName`:** the name of the section in the configuration, which the development endpoint and the logs use too. The default is the class name of the message type, such as `OrderPlaced`. Two message types with the same class name in two namespaces would share one section, so the start stops and asks you to set it on one of them:

```csharp
builder.Services.AddCatEventProcessor(builder.Configuration, processor => processor
    .Receive<Orders.Contracts.PaymentStatusChanged>()
    .Receive<Payments.Contracts.PaymentStatusChanged>(options => options.ConfigurationName = "PaymentProviderStatusChanged"));
```

The section keeps the class name and not the full name that `Cat.Messaging` uses for the queues and topics. A key with dots cannot be set as an environment variable in every shell or platform, and a clash only happens within the message types of one service.

### What happens to a message

The listener turns the response of the handler into an action on the message:

| The handler returns | What the listener does | Why |
|---|---|---|
| Succeeded | Completes the message. | Done. |
| `BadRequest`, `NotFound`, `Conflict`, `Forbidden` or `Unauthorized` | Dead letters it at once, with the error codes as the reason and the error messages as the description. | Trying again gives the same answer. |
| `InternalServerError`, or an exception | Abandons it, so the bus delivers it again. After the maximum number of deliveries the bus dead letters it. | The cause may go away, such as a database that is down for a moment. |

A message that fails the authorization is dead lettered with the reason `Unauthorized` or `Forbidden`, see the chapter about who sent the message. A body that is not JSON, or that the JSON reader cannot turn into the message type for any reason, is dead lettered with the reason `InvalidMessage` and the text of the exception. A content type other than `application/json` is dead lettered with the reason `UnsupportedContentType`.

The bus alone retries. The module adds no retry loop of its own, because two retry layers multiply. The bus uses its own settings, with a default of 10 deliveries. It redelivers at once, so a dependency that is down gets hit up to ten times in a second, and a database that is down for a few seconds uses up all deliveries. Two tools cover that:
- **`Cat.Resilience` in the handler.** Retry the command or query that calls the database, with a wait between the tries. It covers a short outage inside one delivery. See its module readme.
- **More deliveries.** Raise `MaxDeliveryCount` of the queue or subscription, so a longer outage leaves more tries. For a subscription that `EnsureSubscriptionsAsync` creates, set it with `ConfigureSubscription`, see [Change the options of Azure Service Bus](#change-the-options-of-azure-service-bus).

The listener adds no wait between deliveries. A copy of the message with a growing wait would need the same `MessageId` for the inbox, and the duplicate detection that `Cat.Messaging` turns on drops such a copy within its window.

What the logs and the dead letter queue show:
- **A handler that throws.** The receiver logs a warning with the exception and its stack trace, the message type, the message ID and the delivery count.
- **An abandon.** The listener puts the reason and the description on the message, as the application properties `CatAbandonReason` and `CatAbandonDescription`, each cut at 1024 characters. After the last delivery the bus moves the message to the dead letter queue with them, so you see why it failed. For an exception that is its type and its message, so the text of an exception is stored on the bus. Keep secrets out of exception messages.
- **A dead letter.** The listener logs it as an error, with the reason and the description.
- **The alert.** Use the dead letter gauge of `Cat.Messaging`. The listener cannot tell the last delivery apart, because `MaxDeliveryCount` is a setting of the queue or subscription and reading it needs the manage right.

Override the table per message type with `FailureOverrides`. The key is the name of the response type, in any casing, and the value is `Complete`, `Abandon` or `DeadLetter`. At startup the receiver logs a warning for a key that names no built-in failure type, such as a typo, or that names a success type such as `Ok`. Such a key is ignored, unless it is a failure type of your own. It does not stop the start, because you can add your own failure types.

### Create the subscriptions

Nothing is created when the service starts. A subscription belongs to the service that receives the message, so the service creates its own. The topic comes from the sender, see `Cat.Messaging`. The topic must exist already:

```csharp
var topology = app.Services.GetRequiredService<ICatEventProcessorTopology>();
var created = await topology.EnsureSubscriptionsAsync();
```

It creates the subscription of this service on the topic of every declared event, and skips what exists. It needs the manage right on the namespace, so call it from a deployment step or a test, and not from the service itself.

It works like `EnsureTopologyAsync` of `Cat.Messaging`:
- **All types first.** It checks every declared message type before the first call to the bus. A bad type stops it with one error that names every bad type, and nothing is created.
- **Two deploys at once.** A subscription that another deploy made between the check and the create counts as skipped.
- **Sessions.** An event with `[CatMessage(RequiresSession = true)]` gets a subscription with sessions. Azure Service Bus cannot turn sessions on or off for a subscription that exists, so delete an existing subscription and create it again when you change the setting.
- **No events.** A service that only receives command messages needs no `SubscriptionName`. The method then creates nothing. The topic is named after the full name of the message type, with its namespace, unless `CatMessageAttribute` sets a name. A sample with the Azure CLI:

```powershell
az servicebus topic subscription create --resource-group <group> --namespace-name <namespace> --topic-name Orders.Contracts.Messages.OrderPlaced --name inventory
```

### Change the options of Azure Service Bus

The listener starts from the defaults of Azure Service Bus and sets only what it needs. You can change any other option with a callback on `CatEventProcessorServiceBusOptions`. The listener builds the SDK options with its own values first, and then calls your callback, so your callback wins. The callbacks for the client, the administration client, the queues and the topics are on the options of `Cat.Messaging`, see its module readme.

| Callback | Changes | When it runs |
|---|---|---|
| `ConfigureProcessor` | `ServiceBusProcessorOptions` | For every message type that does not need sessions, when the listener starts. |
| `ConfigureSessionProcessor` | `ServiceBusSessionProcessorOptions` | For every message type that needs sessions, when the listener starts. |
| `ConfigureSubscription` | `CreateSubscriptionOptions` | For every subscription that `EnsureSubscriptionsAsync` creates. |

The two processor callbacks get the message type as the first argument, so you can tune one message type:

```csharp
builder.Services.AddCatEventProcessorAzureServiceBus(options =>
{
    options.SubscriptionName = "inventory";
    options.ConfigureProcessor = (messageType, processor) =>
    {
        if (messageType == typeof(OrderPlaced))
        {
            processor.PrefetchCount = 20;
        }
    };
    options.ConfigureSubscription = subscription => subscription.MaxDeliveryCount = 5;
});
```

Things to know:
- **The callback wins over the settings per message type.** The listener sets `MaxConcurrentCalls`, or the number of sessions, from the declaration and the configuration first. A callback that sets it again replaces that value.
- **The listener settles every message itself.** It sets `AutoCompleteMessages` to false after your callback runs, so a callback cannot turn it on. The table in [What happens to a message](#what-happens-to-a-message) depends on it.
- **A subscription gets the defaults.** The module sets only the names of the topic and the subscription, and `RequiresSession`.
- **The message type decides sessions.** The module sets `RequiresSession` on a subscription after your callback runs, so a callback cannot break how sessions work.
- **The mapper.** `CatServiceBusIncomingMessageMapper` turns a received message into a `CatIncomingMessage`, for a test or a listener of your own. It is the counterpart of `CatServiceBusMessageMapper` of `Cat.Messaging`. Before `v1.0.0` it was named `ServiceBusIncomingMessageMapper`.

### Try a message in development

The API can map a development endpoint. It exists only in the Development environment. In any other environment nothing is mapped:

```csharp
using Cat.EventProcessor.Minimal.Api.Extensions;

app.MapCatEventProcessor();
```

- `GET /dev/event-processor` lists the declared message types with their queue or topic.
- `POST /dev/event-processor/{messageType}` takes the JSON of a message and runs it through the same pipeline as a real message. `{messageType}` is the `ConfigurationName` of the message type, its class name by default, in any casing. The answer says what the listener would do with the message: `Complete`, `Abandon` or `DeadLetter`, with the reason.
- The `Authorization` header of the request becomes the token of the message. Send the same bearer token as for the API to try a message type with an authorization rule. Without the header the message has no token, and such a type answers `DeadLetter` with the reason `Unauthorized`.

Nothing is settled on the bus, because there is no real message.

The endpoints have the OpenAPI group name `dev`, so they are not in the default OpenAPI document. A client generated from that document, such as the one from NSwag, never gets them. To see them in an API explorer, add a document named `dev` and map it. That document holds the development endpoints and all the normal endpoints, and it is served at `/openapi/dev.json`:

```csharp
builder.Services.AddOpenApi("dev");

app.MapOpenApi();
```

### Add the health check

A listener can stop because of a fatal error, such as a deleted queue or a missing permission, while the API still answers. The health check tells the platform:

```csharp
builder.Services.AddHealthChecks().AddCatEventProcessorHealthCheck();
```

What it reports:
- **A failure** when a listener has stopped.
- **A failure** while a queue or subscription is missing, or the service lacks the right to read it. The description names the queue or subscription. The SDK keeps such a listener running and reports the error again on every retry, about every 7 seconds. The check keeps failing until 5 minutes after the last such error, so it turns healthy by itself once the entity exists.
- **Degraded** for a minute after any other error, because the SDK restarts the connection by itself.

A failure is `Degraded` by default. A problem in the background then shows in the health report, and the API keeps its traffic. `Degraded` still answers `200`, so a gateway that leaves out an instance that answers `503`, such as the one of `Cat.Api.Gateway` on `/health`, keeps the instance.

Ask for `Unhealthy` when a failure should take the instance out, such as on a host that only runs workers. The check also takes a name, `cat-event-processor` by default, and tags:

```csharp
builder.Services.AddHealthChecks().AddCatEventProcessorHealthCheck(
    failureStatus: HealthStatus.Unhealthy,
    tags: ["ready"]);
```

The error of the last minute stays `Degraded`, whatever you ask for. To alert on a failure with the default, look at the status of the check by its name, and not only at the answer of `/health`.

Use an `Unhealthy` check for readiness or an alert, not for liveness. A restart does not bring back a missing queue or subscription, so a liveness probe would restart the service in a loop.

**Upgrading.** Before `v1.0.0` a failure was always `Unhealthy`. Now it is `Degraded`, so `/health` answers `200` while a listener has stopped. Pass `failureStatus: HealthStatus.Unhealthy` to get the old behavior back.

### The inbox

Use the inbox only when a handler cannot run twice for the same message. It claims the ID of the message in the service database before the handler runs, and marks it as handled in the same `SaveChanges` as the work of the handler. A repeated message finds the row and is skipped. The inbox itself is the module `Cat.Inbox`, see its [module readme](../Cat.Inbox/README.md).

Add the package `Cat.Inbox.EFCore`. Map the table in the context that the handlers use and register the store. The receiver finds the store by itself:

```csharp
using Cat.Inbox.EFCore;
using Cat.Inbox.EFCore.Extensions;

public class InventoryDbContext : DbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.AddCatInbox();
    }
}

builder.Services.AddCatInboxEfCore<InventoryDbContext>();
```

Add a migration afterwards, so the `CatInbox` table exists. Then switch the inbox on for the message types that need it:

```csharp
builder.Services.AddCatEventProcessor(builder.Configuration, events => events
    .Receive<OrderPlaced>(options => options.UseInbox = true)
    .Receive<StockCounted>());
```

What to know:
- **Per message type.** `UseInbox` is false by default. Only a message type with it on gets the inbox, so you pick the types and not every handler.
- **Configuration.** The configuration of the service wins over the code, like the other settings: `CatEventProcessor:Messages:OrderPlaced:UseInbox`.
- **Where it runs.** The receiver does the work, not a decorator. Before the handler runs, it claims the message ID in a save of its own. A handled message completes without running the handler. After the claim, the receiver opens `CatInboxHandling` of `Cat.Inbox` and marks the row as handled, without a save. The first `SaveChanges` of the work then commits the mark with the work, or neither.
- **The mark follows the work.** The EF Core store of `Cat.Inbox` adds the mark to the first save of its context type during the handling, in any scope. A command of `ICatCommandProcessor` runs in a fresh scope and context, and its save carries the mark. See the module readme of `Cat.Inbox` for the details, such as a transaction or a workflow.
- **A handler that saves nothing.** A handler that only sends a mail or calls another service never calls `SaveChanges`. After a success response the receiver saves the mark itself, with `SavePendingAsync`, when it is still pending. A crash between the mail and the save still sends the mail twice.
- **Publish through a command.** `ICatServiceRequestProcessor` opens a scope of its own for the handler, and the receiver never saves that scope. A handler that calls `ICatMessageSender` itself with the outbox on leaves an outbox row that nobody saves, so the message is lost. Publish from a command instead, so the outbox row, the work and the inbox mark share one `SaveChanges`.
- **A failed handling.** After a failure response, an exception or a cancelled handling, the receiver releases the claim and saves nothing, because a save would also write the changes that the handler left unsaved. The retry takes the released claim over and runs the handler again.
- **A handler saves once.** Save the work in one `SaveChanges`, or in one transaction. The first save carries the mark, so a crash after it skips the rest of the work on the repeat, such as the second of two commands. The inbox logs a warning with the message type for a second save. A workflow of `Cat.FluentWorkflows` is the exception: it holds the mark back while its steps save. The receiver opens no transaction for the handler.
- **Two copies at once.** The second copy finds the claim of the first. A copy with a `DeliveryCount` of 1 is a duplicate send, whose first delivery settles itself, so the receiver completes it without the handler and logs a warning with the ID. A copy with a `DeliveryCount` of 2 or more is a redelivery after a crash or a lock that ran out, so the receiver takes the claim over and runs the handler. When the first delivery still runs, its save then fails, because its mark carries a token that no longer holds the row.
- **A long handler.** A handler that runs longer than the SDK renews its lock, 5 minutes by default, runs twice at the same time, as it does without the inbox. The claim of the receiver does not run out by time, because the bus tells it when to take over.
- **The key.** The row is keyed on the bare `MessageId`, which the bus keeps unique per message. A renamed message class keeps its rows.
- **An `ICatHandledMessages` of your own.** It implements `ClaimAsync`, `TakeOverAsync`, `MarkHandled`, `ReleaseAsync` and `SavePendingAsync`. `WasHandledAsync` and the old `MarkHandled` with a type are gone.
- **No message ID.** A message without an ID is handled without the inbox.
- **Which inbox.** The receiver uses an `ICatHandledMessages` of `Cat.EventProcessor.Abstractions` when you register one. Otherwise it uses the `ICatInboxStore` of `Cat.Inbox`, such as the one of `AddCatInboxEfCore`.
- **No inbox.** The start fails when a message type has `UseInbox` on and neither of the two is registered.
- **Upgrading.** The package `Cat.EventProcessor.Inbox` is gone, and so is `AddCatEventProcessorInbox`. Remove the package and the call. `AddCatInboxEfCore` is enough.
- **The sender helps.** It sets the message ID, and duplicate detection of the queue or topic can drop a repeated message.
- **Growth.** Nothing removes a row by itself. See [Clean the inbox](../Cat.Inbox/README.md#clean-the-inbox).

### Repeats of the inbox

Every repeated message leaves a trace, so you see how often the bus delivers twice, or that a wrong message ID makes the inbox skip real work. The receiver logs it, and tags the counter `cat.event_processor.messages` with `cat.event_processor.inbox`. A new message has no such tag, so the bus needs no instrument of its own.

| Outcome | When | Log |
|---|---|---|
| `skipped` | The message was handled before. The receiver completes it without the handler. | Debug |
| `busy` | A duplicate send, with a `DeliveryCount` of 1, while another delivery handles the message. The receiver completes it without the handler. | Warning |
| `retried` | An earlier handling failed and released its claim. The handler runs again. | Debug |
| `taken_over` | A redelivery takes over the claim of an earlier delivery that crashed or lost its lock. The handler runs again. | Warning |

Watch `taken_over`: it means a handling crashed or ran longer than its lock. The constants of the outcomes are on `CatEventProcessorTelemetry`, such as `CatEventProcessorTelemetry.InboxSkipped`.

### Competing consumers and shutdown

Several instances of the same service can listen to the same subscription, and the bus gives a message to one of them. The module never assumes one instance. The order of messages is not guaranteed, unless the message type needs sessions, see `Cat.Messaging`.

When the service stops, the listener stops taking new messages and lets the running handlers finish. A handler gets a token that is cancelled only when the stop of the host runs out of time, `HostOptions.ShutdownTimeout`. A handler that finishes in time completes its message as usual. When the time runs out, the listener abandons the running messages, so another instance takes them at once and does not wait for the lock to expire. An abandon counts as a delivery.

### Traces

The trace of the sender continues in the service. The receiver reads the `Diagnostic-Id` of the message, a W3C `traceparent`, and starts the activity of the handling with it as the parent, so the second half of a flow joins the same trace. The span is named `Cat.EventProcessor.Receive <message type>`, has the kind `Consumer` and the tag `messaging.message.id`. It does not depend on the SDK of the broker, so it works the same with another broker.

- **The source.** Add `CatEventProcessorTelemetry.SourceName`, which is `Cat.EventProcessor`, to the OpenTelemetry setup of the service. `AddCatTelemetry` of `Cat.Telemetry` does it for you.
- **No `Diagnostic-Id`.** A message without one, or with a value that is not a `traceparent`, gets a span that starts a new trace.
- **No double span.** When the current activity already belongs to the trace of the sender, for example because the SDK of the broker started it, the receiver starts no second span.
- **Nobody listens.** Without a listener on the source nothing is started, and the handling runs as before.
- **The settlement.** The span gets the tag `cat.event_processor.settlement`, with `Complete`, `Abandon` or `DeadLetter`. A message that is not completed gives the span the error status, with the reason as its description. A message that is handled inside a trace that already runs, such as from the development endpoint, has no span of its own to mark.

### Metrics

The meter `Cat.EventProcessor` counts every handled message and measures how long it took:

| Metric | Kind | Tags |
|---|---|---|
| `cat.event_processor.messages` | Counter | `type`, `settlement`, and `cat.event_processor.inbox` for a repeated message |
| `cat.event_processor.duration` | Histogram, in seconds | `type` and `settlement` |

- **`type`** is the `ConfigurationName` of the message type, its class name by default.
- **`settlement`** is `Complete`, `Abandon` or `DeadLetter`.
- **`cat.event_processor.inbox`** tells what the inbox did with a repeated message, see [Repeats of the inbox](#repeats-of-the-inbox). A new message, or a type without the inbox, has no such tag.
- **No reason.** The reason of a settlement is no tag, because its error codes would make too many series. The logs and the dead letter queue hold it.
- **Also a message that cannot be read.** A body that is not JSON is counted as `DeadLetter`. A handling that the stop of the service cancels is not counted, because the listener abandons it.
- **The source.** Add `CatEventProcessorTelemetry.SourceName` to the metrics of the OpenTelemetry setup. `AddCatTelemetry` of `Cat.Telemetry` does it for you.

The names follow `cat.messaging.dead_letters` of `Cat.Messaging`, and not the messaging metrics of the OpenTelemetry semantic conventions, which are still in development. Alert on a rise of `Abandon` or `DeadLetter`, next to the dead letter gauge of `Cat.Messaging`.

### Log scope

The listener opens a log scope with the key `CorrelationId` for the whole handling of a message, with the correlation id that the sender set. The gateway uses the same key for a request, so one filter on `CorrelationId` finds the logs of a whole flow. That works also for a hop that the trace does not cover. A message with no correlation id gets no scope. The scope needs an `ILogger`, so a service without logging registered gets none.

### Culture of the sender

A message carries the two cultures of its sender, in the properties `Culture` and `UICulture`, see the module readme of `Cat.Messaging`. The listener ignores them unless the service asks for them. Call `ApplySenderCulture` when you declare the message types:

```csharp
services.AddCatEventProcessor(configuration, processor => processor
    .Receive<OrderConfirmed>()
    .ApplySenderCulture());
```

The listener then sets the cultures for the handling of each message, and puts the old ones back when the handling ends:
- **`CurrentCulture`** from `Culture`, so numbers and dates are formatted as the sender does.
- **`CurrentUICulture`** from `UICulture`, so `IStringLocalizer` works in the language of the sender.
- **A sender before `v1.0.0`.** Its message has no `UICulture`, and its `Culture` holds the language, so both cultures come from `Culture`, as before.
- **A missing or unknown culture.** A culture that the message does not carry, or with a name .NET does not know, stays on the default of the service.

The receiving service opts in because its formatting is what changes. Upgrade the receivers before the senders, because a receiver before `v1.0.0` would take the formatting culture of a new sender as the language too.

### Who sent the message and what may it do

A message can carry the token of its sender. The optional project `Cat.EventProcessor.Authorization` reads it, sets the user of the message and checks a policy per message type before the handler runs. Without the project a message runs without a user, and a message type with a policy or a rule stops the start, unless you register an `ICatMessageAuthorizer` of your own.

```csharp
builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    options.Authority = "https://keycloak.example/realms/shop";
    options.Audience = "cat-gateway";
    options.MapInboundClaims = false;
});
builder.Services.AddAuthorization(options => options.AddPolicy("PriceAdmin", policy => policy.RequireRole("admin")));

builder.Services.AddCatEventProcessor(builder.Configuration, events => events
    .Receive<PriceChanged>(options => options.Policy = "PriceAdmin")
    .Receive<StockCounted>(options => options.Require(policy => policy.RequireRole("warehouse")))
    .Receive<OrderPlaced>());
builder.Services.AddCatEventProcessorAuthorization();
```

How it works:

- **The token.** It travels in the message property `Authorization`, with the value `Bearer <token>`, as in HTTP. The sender puts it there, see the chapter about the token in `Cat.Messaging`. It is not part of the message body.
- **The validation.** The receiver validates the token with the JWT bearer options of the service, so one setup serves the endpoints and the messages. Register the scheme, `Bearer` by default, also when the service has no HTTP authentication. Use another scheme with `AddCatEventProcessorAuthorization(options => options.AuthenticationScheme = "...")`. Set `MapInboundClaims` to `false`, as above, so the claim names stay as they are in the token.
- **The lifetime.** It is checked against the time the bus received the message, and not against the clock now, because a message can be hours old when it is handled. The clock skew of the JWT bearer options applies. A token that expired shortly before the message arrived still passes, for `CatMessageAuthorizationOptions.ExpiredTokenGrace`, 1 hour by default. The outbox sends a message after the commit, so after a short outage it can send one whose token expired in between. The cost is that the roles come from the token, so a role that was taken away still works in a message for up to the grace. Set it to `TimeSpan.Zero` for a strict check.
- **Scheduled messages.** A message with a scheduled time carries the token of the sending system, not of a user, because a token is expired when the bus delivers the message. The receiver accepts a token that expired up to `CatMessageAuthorizationOptions.MaxScheduleDelay` before the message arrived, 7 days by default. The signature, the issuer and the audience are checked as usual. The sender sets the scheduled time, so without the limit anyone with the send right could replay any old token by scheduling a copy. Keep a timeout of `Cat.Sagas` and any other scheduled message below the limit, or it is dead lettered as `Unauthorized`.
- **The user.** The receiver sets `ICatUser` of `Cat.Users` for the scope of the message, from the claims of the token. A message without a token runs as the anonymous user, so a policy that needs a login denies it.
- **The policy.** `Policy` names a policy of ASP.NET Core. `Require` takes a callback that builds a rule with the policy builder of ASP.NET Core, so every rule of ASP.NET Core works. A message must pass the named policy and every rule. The check runs before the inbox, so a message that is not allowed leaves no trace in the inbox. A handler that needs the `HttpContext` does not work for a message.
- **A message that fails.** A token that is not valid gets the reason `Unauthorized`. A caller that is known and not allowed gets `Forbidden`, and a message without a token that a policy denies gets `Unauthorized`. The message is dead lettered and not retried, because trying again gives the same answer.
- **At startup.** A policy name that does not exist stops the service at startup, and so does a policy or a rule without an `ICatMessageAuthorizer`, which `AddCatEventProcessorAuthorization` registers. Before, only the Service Bus listener checked the second one, so the development endpoint ran such a handler without the policy. The start also stops when the JWT bearer options of the scheme have no `Authority`, no `MetadataAddress`, no configuration and no signing key, because every token would fail. A wrong value, such as a mistyped authority, still passes. The service logs a warning with the message types that have no policy and no rule.
- **Message types without a rule.** The default is to run them, so a service keeps working while its message types get their rules. Set `CatMessageAuthorizationOptions.DenyMessagesWithoutPolicy` to `true` to deny them. A message type that is open on purpose sets `AllowAnonymous` to `true`. The startup log lists these types as open on purpose. A token that the message carries is still validated, and a policy or rule on the same type still applies. The startup log warns about a type that sets both.

Set the policy from the configuration too, with `CatEventProcessor:Messages:PriceChanged:Policy`. `AllowAnonymous` works the same way, with `CatEventProcessor:Messages:PriceChanged:AllowAnonymous`. The inline rules come from code only.

The project targets `net10.0` and `net11.0`, because it uses the JWT bearer package of ASP.NET Core. The token stays in the message, so it is in the queue, in the dead letter queue and in the outbox table. Keep the risk small:

- Use short lived tokens.
- Keep message bodies out of the logs.
- Give the queues small rights. A person with the right to receive from a queue sees the tokens in clear.
- Azure Service Bus encrypts the data at rest with keys of Microsoft. Customer-managed keys are optional and need the Premium tier.

Let a person who knows security look at this before the module is used in production.

### What is not built yet

- **The arrival time of the real service.** The rule for a normal message uses the time the bus received it. The emulator sets it to the scheduled time for a scheduled message, and the rule for a scheduled message does not depend on it. The documentation of Azure Service Bus does not say what the real service sets, so check it once against the real service before production use.
- **Tests of the listener host.** Unit tests cover the settlement of the listener, the shutdown and the development endpoint. One test runs against the Azure Service Bus emulator: an event with sessions gets a subscription with sessions from `EnsureSubscriptionsAsync`, and the listener takes the message from it. It is explicit, so the normal test run and the build workflow skip it. Start the demo AppHost, then run `dotnet test tests/Cat.EventProcessor.Tests --filter "TestCategory=Emulator"`. The other paths of the listener, such as a queue without sessions, have no test on a bus.
<!-- region end: Usage-->

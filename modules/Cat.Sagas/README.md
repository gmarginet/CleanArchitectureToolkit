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

# Cat.Sagas <!-- omit in toc -->  

<!-- region start: Intro-->
Cat.Sagas runs a workflow over a long time. A workflow sends a message, waits for the answer and goes on when the answer arrives, maybe hours later. While it waits, its state sits in a store and nothing stays in memory.

It builds on `Cat.FluentWorkflows`. The engine there can stop at a step and go on from the same place later. This module adds what a long wait needs: a saved instance, a step that sends a request and waits, and a handler that gives the answer to the right instance. It covers any long running workflow, not only the classic saga with compensation.

A message that arrives twice, or a workflow that changed while instances wait, does not corrupt an instance. See [Rules to follow](#rules-to-follow).  
<!-- region end: Intro-->

## Table of contents <!-- omit in toc -->  
- [NuGet packages](#nuget-packages)
- [Namespaces](#namespaces)
- [Dependencies](#dependencies)
- [Usage](#usage)
  - [Write the messages](#write-the-messages)
  - [Write the workflow](#write-the-workflow)
  - [Register the module](#register-the-module)
  - [Keep the instances in your database](#keep-the-instances-in-your-database)
  - [Start a saga](#start-a-saga)
  - [Start a saga from a step](#start-a-saga-from-a-step)
  - [What happens at the wait step](#what-happens-at-the-wait-step)
  - [Use the outbox](#use-the-outbox)
  - [Answer from another service](#answer-from-another-service)
  - [Skip a repeated answer](#skip-a-repeated-answer)
  - [Wait for more than one kind of answer](#wait-for-more-than-one-kind-of-answer)
  - [Time out a wait](#time-out-a-wait)
  - [A saga that fails](#a-saga-that-fails)
  - [Undo a late answer](#undo-a-late-answer)
  - [Find a stuck saga](#find-a-stuck-saga)
  - [Clean the saga table](#clean-the-saga-table)
  - [Rules to follow](#rules-to-follow)
  - [Upgrade to wait ids and a timeout queue per service](#upgrade-to-wait-ids-and-a-timeout-queue-per-service)
  - [Upgrade to a saga that finds the outbox](#upgrade-to-a-saga-that-finds-the-outbox)
  - [Test a saga](#test-a-saga)

## NuGet packages
<!-- region start: NuGet-->
[![NuGet Version](https://img.shields.io/nuget/vpre/gmarginet.Cat.Sagas)](#nuget-packages)

| Package | Role | Targets | Install | Downloads |
|---------|------|---------|---------|-----------|
| [Cat.Sagas.Abstractions](https://www.nuget.org/packages/gmarginet.Cat.Sagas.Abstractions/) | Contracts | netstandard2.0 | `dotnet add package gmarginet.Cat.Sagas.Abstractions` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Sagas.Abstractions)](https://www.nuget.org/packages/gmarginet.Cat.Sagas.Abstractions/) |
| [Cat.Sagas](https://www.nuget.org/packages/gmarginet.Cat.Sagas/) | Implementation | netstandard2.0 | `dotnet add package gmarginet.Cat.Sagas` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Sagas)](https://www.nuget.org/packages/gmarginet.Cat.Sagas/) |
| [Cat.Sagas.EFCore](https://www.nuget.org/packages/gmarginet.Cat.Sagas.EFCore/) | Optional store for EF Core | net10.0, net11.0 | `dotnet add package gmarginet.Cat.Sagas.EFCore` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Sagas.EFCore)](https://www.nuget.org/packages/gmarginet.Cat.Sagas.EFCore/) |

<!-- region end: NuGet-->

## Namespaces
<!-- region start: Namespaces-->

| Namespace | What it holds |
|-----------|---------------|
| [Cat.Sagas.Abstractions](namespaces/Cat.Sagas.Abstractions/index.md) | The saga instance and its status, the store and the maintenance store, the serializer, the runner and the dispatcher. |
| [Cat.Sagas](namespaces/Cat.Sagas/index.md) | The runner, the dispatcher, the wait step, the answer handler, the JSON serializer, an in-memory store, the metrics and the registration. |
| [Cat.Sagas.EFCore](namespaces/Cat.Sagas.EFCore/index.md) | The saga tables and the store on EF Core. |

<!-- region end: Namespaces-->

## Dependencies
<!-- region start: Dependencies-->

| Module | Why Cat.Sagas needs it |
|--------|-----------------------------|
| [Cat.FluentWorkflows](../Cat.FluentWorkflows/README.md) | The engine that stops a workflow at a step and goes on from there. |
| [Cat.Messaging](../Cat.Messaging/README.md) | The wait step sends its request through the message sender. |
| [Cat.ServiceRequests](../Cat.ServiceRequests/README.md) | An answer message is a service request, and the answer handler is a service request handler. |
| [Cat.Responses](../Cat.Responses/README.md) | The dispatcher answers with a response, which tells the event processor what to do with the message. |

<!-- region end: Dependencies-->

## Usage
<!-- region start: Usage-->
### Write the messages
The request is a message that you send. The answer is a message and a service request at the same time, so the event processor can hand it to a handler. Both inherit the base classes of `Cat.Messaging`, so they have a `CorrelationId` that you can set:

```csharp
public class TakePayment : CatCommandMessage
{
    public Guid OrderId { get; set; }
    public decimal Amount { get; set; }
}

public class PaymentTaken : CatEventMessage, ICatServiceRequest
{
    public Guid OrderId { get; set; }
}
```

Every wait step opens a wait with an id of its own. The saga puts that wait id in the `CorrelationId` of the request. The other service must copy it into its answer. That is how an answer finds its instance and its wait. There is no other way to match, so a service that cannot copy the id cannot answer a saga.

Because every wait has its own id, an answer only ever resumes the wait that sent its request. An answer that comes after its wait closed, such as after a timeout, never resumes a later wait for the same answer type, such as a retry of the payment.

### Write the workflow
A saga is a workflow of `Cat.FluentWorkflows` with a `SendAndWait` step. Give the step a name that never changes, because the saved position points at it:

```csharp
public class PlaceOrderWorkflow : ICatWorkflow<PlaceOrderState>
{
    public void Build(ICatWorkflowBuilder<PlaceOrderState> builder)
    {
        builder.Run(state => state.Status = "Pending");

        builder.SendAndWait<PlaceOrderState, TakePayment, PaymentTaken>("payment")
            .Input(state => state.OrderId, step => step.Request.OrderId)
            .Input(state => state.Total, step => step.Request.Amount)
            .Output(step => step.Answer, state => state.Payment);

        builder.Run(state => state.Status = "Confirmed");
    }
}
```

`Input` fills the request before it goes out. `Output` copies the answer into the state after the workflow resumes. The steps after the wait step run when the answer is there.

### Register the module
Register the fluent workflows module and the messaging module first. Then register the sagas module with the name of the timeout queue of this service, a store, every saga and every answer message:

```csharp
using Cat.Sagas.Extensions;

services.AddCatMessagingModule();
services.AddCatSagasModule("Orders.SagaTimeout");
services.AddCatSagasInMemoryStore();
services.AddCatSaga<PlaceOrderWorkflow, PlaceOrderState>();
services.AddCatSagaAnswer<PaymentTaken>();
```

Things to know:
- **The timeout queue is yours.** `AddCatSagasModule` takes the name of the queue of the timeouts of this service, such as `Orders.SagaTimeout`. Every service with sagas gives its own name, so two services never take each other's timeouts. See [Time out a wait](#time-out-a-wait).
- **Call it after `AddCatMessagingModule`.** The module wraps the name resolver of the messaging module, so the timeout goes to that queue. When the messaging module comes later, the first name a service asks for fails with a message that says so. A test with a fake sender and no messaging module needs no names, so it works without it.
- **A saga name.** `AddCatSaga` takes an optional name, such as `AddCatSaga<PlaceOrderWorkflow, PlaceOrderState>("orders.place-order")`. Every instance stores it, so the dispatcher finds the workflow again. Without a name it is the full name of the workflow class. Give a name when you want to be free to rename or move the class. See [Rules to follow](#rules-to-follow).

`AddCatSagaAnswer` registers the handler that gives the answer to its saga. Declare the same message type with `Receive` on the event processor, as the [Cat.EventProcessor](../Cat.EventProcessor/README.md) readme describes.

### Keep the instances in your database
The in-memory store loses every instance when the process stops. For a real service add the `Cat.Sagas.EFCore` package. Map the tables in the context of the service, then register the store. It replaces the store in memory:

```csharp
using Cat.Sagas.EFCore;
using Cat.Sagas.EFCore.Extensions;

public class OrdersDbContext : DbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.AddCatSagas();
    }
}

services.AddCatSagasEFCore<OrdersDbContext>();
```

Add a migration afterwards, so the tables `CatSagas` and `CatSagaWaits` exist. A database first service gets them from `dotnet new cat-saga-table --Database <SqlServer|PostgreSQL>` of `gmarginet.Cat.Templates`. On PostgreSQL, run `CatSagas.sql` before `CatSagaWaits.sql`.

- **`CatSagas`** has one row per instance. The state and the position are JSON text, `Errors` holds the errors of a failed saga, and `Version` is the concurrency token. An index on `Status` and `UpdatedAt` serves the cleanup and the list of waiting instances.
- **`CatSagaWaits`** has one row per wait, with the wait id as its key and the id of its instance. An answer finds its instance through it. A row stays when its wait closes, so a repeated or late answer still finds its instance. A foreign key with a cascade deletes the rows with their instance.

Things to know:
- **The store saves at once.** `AddAsync` and `UpdateAsync` call `SaveChangesAsync` on the context of the scope. The new wait rows and other pending changes of that context are saved in the same call.
- **Two answers at the same moment cannot both win.** The update checks the version it loaded. The loser gets a `CatSagaConcurrencyException`, and the event processor abandons its message. The next delivery sees the new state.
- **The context is scoped.** The store lives in the scope of the message, so the runner and the dispatcher must run in a scope too, as they do in the event processor.
- **A store of your own** implements `ICatSagaStore`, with `FindByWaitAsync`, and saves the ids of `CatSagaInstance.NewWaitIds` in the same save as the instance. It keeps an id until the instance is deleted. `ICatSagaMaintenanceStore` is optional, see [Clean the saga table](#clean-the-saga-table).

### Start a saga
Ask for an `ICatSagaRunner` and start the workflow with its state:

```csharp
var result = await runner.StartAsync<PlaceOrderWorkflow, PlaceOrderState>(new PlaceOrderState { OrderId = orderId, Total = 120m });
```

The result holds the instance id and the status: `Waiting`, `Completed` or `Failed`. Pass an id as the second argument when you already have the id you want for the instance. Only an instance that waits is saved. A workflow that never reaches a wait step just runs and returns.

### Start a saga from a step
A step of a saga can start another saga with `ICatSagaRunner`, such as a child saga per order line. Inject the runner in the step body:

```csharp
public class StartShippingStep : CatStepBodyAsync<PlaceOrderState>
{
    private readonly ICatSagaRunner _runner;

    public StartShippingStep(ICatSagaRunner runner, ILogger<StartShippingStep> logger) : base(logger) => _runner = runner;

    public override async Task<ICatWorkflowResponse> RunAsync(CancellationToken cancellationToken = default)
    {
        await _runner.StartAsync<ShippingWorkflow, ShippingState>(new ShippingState { OrderId = WorkflowState.OrderId }, cancellationToken: cancellationToken);
        return CatWorkflowResponse.Succeeded(CatStepExecutionResult.Continue);
    }
}
```

The runner saves the running saga before the child starts and puts it back when the child is saved. The outer saga keeps its own id and its own waits, so its next `SendAndWait` carries its own wait id.

### What happens at the wait step
The step does not send the request at once. It hands the request to the saga, and the workflow stops. The saga then does this, in this order:

1. It saves the state, the position, the list of open waits and the new wait ids.
2. It sends the request through `ICatMessageSender`.

An answer can therefore never arrive before its instance exists. Without the outbox, two things leave the saga waiting for an answer to a request that was never sent:
- **The process stops** between the save and the send.
- **The send fails**, such as when the bus is down. The instance already waits at the new step, so a retry of the answer that started this run finds its wait closed and changes nothing. A failed send of the timeout leaves a wait without a timeout.

The saga does not undo the save, because an undo can fail for the same reason as the send. The outbox of `Cat.Messaging` closes both gaps, so use it for every saga that keeps its instances in a database. See [Use the outbox](#use-the-outbox). Without the outbox, look for such a saga with [Find a stuck saga](#find-a-stuck-saga).

### Use the outbox
With the outbox of [Cat.Outbox](../Cat.Outbox/README.md) on, `ICatMessageSender` does not send. It adds a row to the context, and the next `SaveChanges` saves it. Turn the outbox on and use the EF Core store on the same context. The saga needs no call of its own:

```csharp
services.AddCatOutboxEfCore<OrdersDbContext>();
services.AddCatOutbox();
services.AddCatSagasModule("Orders.SagaTimeout");
services.AddCatSagasEFCore<OrdersDbContext>();
```

The engine sees that the registered `ICatOutgoingMessageSink` is an `ICatStoringMessageSink`. It then hands the request to the sender first and saves once. The instance, its wait rows and the request row commit in the same `SaveChanges`, so a crash loses neither or both. When the save fails, for example on a version conflict, no request row is saved either.

With any other sink the engine saves first and sends after, in the order above. A sink of your own that stores the message for later implements `ICatStoringMessageSink`, see the [Cat.Messaging](../Cat.Messaging/README.md#use-the-outbox) readme. Without it the request is added after the instance is saved, nothing saves it, and the saga waits forever.

### Answer from another service
The other service receives the request, does its work and sends the answer with the same correlation id. In your service, the event processor receives the answer and hands it to the handler of `AddCatSagaAnswer`. The handler gives it to the dispatcher, which does this:

- It finds the instance by the wait id in the correlation id, and checks that the instance waits and the wait is open.
- It loads the state and the position, resumes the workflow at that wait step with the answer, and saves the result.
- It answers with a response, and the event processor settles the message from it.

| Situation | The response | What the event processor does |
|---|---|---|
| The answer was used | Succeeded | Completes the message. |
| The wait is closed, such as a repeated answer or one that came after a timeout | Succeeded with a warning in the log, nothing changes | Completes the message. |
| The instance is not waiting any more, so the answer came late | Succeeded with a warning in the log, nothing changes | Completes the message. See [Undo a late answer](#undo-a-late-answer). |
| No wait and no instance has that id | `NotFound` (`CAT-SAG-1001`) | Dead letters the message. |
| The answer does not fit the step, or the workflow changed | `Conflict` (`CAT-SAG-1003`) | Dead letters the message. |
| The saga is not registered in this service | `InternalServerError` (`CAT-SAG-1002`) | Abandons the message, so the bus delivers it again after a fix. |
| Another message changed the instance at the same moment | `CatSagaConcurrencyException` is thrown | Abandons the message. The next try sees the new state. |

An answer whose correlation id is an instance id, and not a wait id, still works. That is an answer to a request that was sent before the waits had their own id. It finds its wait by its answer type, as before. See [Upgrade to wait ids and a timeout queue per service](#upgrade-to-wait-ids-and-a-timeout-queue-per-service).

### Skip a repeated answer
The bus delivers a message at least once, so the same answer can arrive twice. A repeat is harmless: its wait is closed after the first one, so the dispatcher ignores it. A second answer that the other service sends with a new message id is ignored the same way.

The inbox of [Cat.EventProcessor](../Cat.EventProcessor/README.md) skips a repeated delivery before the dispatcher, so the repeat costs no load of the instance. Switch the inbox on for the answer message types, and map its table in the same context as the saga tables:

```csharp
builder.Services.AddCatEventProcessor(builder.Configuration, processor => processor
    .Receive<PaymentTaken>(options => options.UseInbox = true));
builder.Services.AddCatInboxEfCore<OrdersDbContext>();
```

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.AddCatSagas();
    modelBuilder.AddCatInbox();
}
```

The receiver claims the id of the message in the inbox before the handler and marks it as handled in the context. The store of the saga then saves that mark in the same `SaveChanges` as the instance update. A repeated delivery of the same message id is skipped. A failed update saves no mark, and the receiver releases the claim, so the bus delivers the message again and the retry runs. The saga module needs no code for this.

A command step of the saga saves in a scope of its own, but it doesn't carry the mark. The workflow runner holds the mark back while the steps run, so it always goes out with the save of the instance. A crash after a command step and before that save runs the step again on the repeat, instead of losing the answer. Keep the commands of the steps safe to repeat.

### Wait for more than one kind of answer
A wait step waits for one answer type. For several outcomes, such as `PaymentTaken` and `PaymentDeclined`, give the answers a common base class or interface and wait for that:

```csharp
public abstract class PaymentAnswer : CatEventMessage, ICatServiceRequest
{
    public Guid OrderId { get; set; }
}

public class PaymentTaken : PaymentAnswer { }
public class PaymentDeclined : PaymentAnswer { }

builder.SendAndWait<PlaceOrderState, TakePayment, PaymentAnswer>("payment")
    .Output(step => step.Answer is PaymentDeclined, state => state.Declined);
builder.If(state => state.Declined,
    then => then.Run(state => state.Status = "Cancelled"),
    otherwise => otherwise.Run(state => state.Status = "Confirmed"));
```

Register every derived type with `AddCatSagaAnswer`. The state keeps simple values, such as the `Declined` flag. The JSON of a base class property would lose the derived type.

### Time out a wait
A wait can have a limit. Pass a `timeout` to `SendAndWait`. The step then has a `TimedOut` flag next to `Answer`. On a timeout `Answer` is null and `TimedOut` is true. Copy the flag with `Output` and branch with `If`, so the workflow can compensate:

```csharp
builder.SendAndWait<PlaceOrderState, TakePayment, PaymentTaken>("payment", TimeSpan.FromHours(24))
    .Output(step => step.Answer, state => state.Payment)
    .Output(step => step.TimedOut, state => state.PaymentTimedOut);
builder.If(state => state.PaymentTimedOut,
    then => then.Run(state => state.Status = "Cancelled"),
    otherwise => otherwise.Run(state => state.Status = "Confirmed"));
```

The timeout is a message of the module, `CatSagaTimeout`. The saga sends it with a scheduled time, in the same step that sends the request. It goes to the queue that you named in `AddCatSagasModule`. The sender, `EnsureTopologyAsync` and the receiver all ask the name resolver, so they all use that name. The module registers the handler.

Declare the message on the event processor once per service, apart from the answers of each saga. A message type that two calls declare stops the start, so a second saga must not declare it again:

```csharp
// Once per service, for every saga of the service.
builder.Services.AddCatEventProcessor(builder.Configuration, processor => processor
    .Receive<CatSagaTimeout>());

// Per saga, next to its handlers.
builder.Services.AddCatEventProcessor(builder.Configuration, processor => processor
    .Receive<PaymentTaken>());
```

A call to `AddCatEventProcessor` adds its message types to the calls before it, so each saga can declare its answers in an extension file of its own.

Things to know:
- **Keep the timeout below `MaxScheduleDelay`.** With `Cat.EventProcessor.Authorization`, the timeout carries the token of the system that `CatMessageSender` gives a scheduled message. The receiver accepts it up to `CatMessageAuthorizationOptions.MaxScheduleDelay` after it expired, 7 days by default. A longer timeout is dead lettered as `Unauthorized`, so raise the setting for a longer wait.
- **The bus cannot cancel a scheduled message.** An answer that arrives in time leaves the timeout on the bus. The dispatcher finds no open wait for it and ignores it.
- **The instance keeps a list of open waits.** The `Waits` column holds one entry per open wait, with the step name, the wait id, the answer type and the time limit. A timeout carries the id of the instance and the wait id, and it only fires that wait. A late timeout of an earlier step never fires the wait that follows.
- **Waits can run side by side.** In a `Parallel` step every waiting branch has its own entry and its own wait id, so every answer finds its own wait.
- **With the outbox on, the timeout message is saved with the instance.** It goes into the outbox in the same `SaveChanges` as the request.

### A saga that fails
A step can end the workflow with errors after an answer, such as when the stock is gone. The instance then gets the status `Failed`, and:
- **The instance keeps the errors.** The column `Errors` holds them as JSON, a list with a `code` and a `message` per error, with the arguments filled into the message.
- **The log says why.** The dispatcher logs a warning with the instance id, the saga name and the errors.
- **The message is completed.** The answer did its work, so the dispatcher answers succeeded and the bus does not deliver it again.

The meter counts the instance with the status `failed`, see [Find a stuck saga](#find-a-stuck-saga).

### Undo a late answer
An answer can come after its saga is done, such as a payment that arrives after the timeout cancelled the order. The dispatcher logs a warning with the instance id, its status and the answer type, counts it with the outcome `late`, and completes the message. The saga module has no hook for it, because a repeated delivery of the last answer lands there too.

When a late answer needs undoing, do it in code of your own, such as a decorator around the answer handler, or in the handler that does the work when it runs in the same service. Read the instance with `ICatSagaStore.FindByWaitAsync` and the correlation id. When it is not `Waiting`, undo the work, such as a refund of the payment, with the correlation id as the idempotency key, so a repeat undoes it once. The demo does this in the handler that takes the payment, see the [demo readme](../../demo/README.md).

### Find a stuck saga
An instance can wait forever: its answer was dead lettered, its request got lost, or the workflow changed while it waited. The module shows such a saga the way `Cat.Outbox` shows a failed row.

The meter `Cat.Sagas` has two counters:

| Counter | Tags | What it counts |
|---|---|---|
| `cat.sagas.instances` | `saga`, `status` | The instances that `started`, `completed` or `failed`. |
| `cat.sagas.answers` | `outcome` | The answers that `resumed` a wait, were `refused` or came `late`. A refused answer is one that the saga did not take: no wait or instance has its id, its wait is closed, or it fits no open wait. |

Alert when `failed` or `refused` goes up, and when `started` keeps running ahead of `completed` and `failed`. The names are constants on `CatSagasTelemetry`. `AddCatTelemetry` of `Cat.Telemetry` adds the meter for you, through `CatTelemetryNames.Sagas`.

`ICatSagaMaintenanceStore` lists the instances that wait longer than a time, the oldest first, in pages. An item holds the id, the saga name, the version, the open waits and the times, and leaves out the state. You can build an admin endpoint on it:

```csharp
app.MapGet("/admin/sagas/waiting", (ICatSagaMaintenanceStore store, int skip = 0) =>
    store.GetWaitingAsync(DateTimeOffset.UtcNow.AddHours(-24), 100, skip));
```

Protect the endpoint. The open waits name your steps. An operator can do the same with SQL. On SQL Server:

```sql
SELECT Id, WorkflowType, UpdatedAt, Waits FROM dbo.CatSagas
WHERE Status = 0 AND UpdatedAt < DATEADD(hour, -24, SYSDATETIMEOFFSET())
ORDER BY UpdatedAt, Id;
```

On PostgreSQL:

```sql
SELECT "Id", "WorkflowType", "UpdatedAt", "Waits" FROM "CatSagas"
WHERE "Status" = 0 AND "UpdatedAt" < now() - interval '24 hours'
ORDER BY "UpdatedAt", "Id";
```

`Status` 0 is `Waiting`, 1 is `Completed` and 2 is `Failed`. Choose the time longer than the longest wait of your sagas, or the list holds sagas that are fine.

### Clean the saga table
A completed or failed instance stays in `CatSagas`, with its wait rows. The module does not delete them by itself, so you run a job that does, such as a job of [Cat.Scheduling](../Cat.Scheduling/README.md):

```csharp
var deleted = await maintenanceStore.DeleteFinishedOlderThanAsync(DateTimeOffset.UtcNow.AddDays(-30), cancellationToken);
```

Things to know:
- **Only finished instances.** It deletes the completed and failed instances that were last saved before the time limit. An instance that waits stays, however old it is.
- **The wait rows go with them.** The foreign key of `CatSagaWaits` cascades. After the cleanup a late answer to such an instance finds nothing and is dead lettered as `NotFound`, so keep an instance at least as long as an answer can still come.
- **It runs at once, in batches.** The EF Core store deletes the oldest instances first, at most 1000 per statement, until none are left, and returns the total. Each statement commits on its own, so a cleanup that stops halfway keeps its progress. It does not wait for a `SaveChanges`. Call it from a scope of its own.
- **The index.** The index on `Status` and `UpdatedAt` serves the cleanup, so it does not scan the table.
- **Both stores implement it.** `AddCatSagasEFCore` and `AddCatSagasInMemoryStore` register `ICatSagaMaintenanceStore` next to `ICatSagaStore`. A store of your own does not have to, because it is a separate interface.
- **SQLite.** SQLite cannot compare or sort a `DateTimeOffset` in a query, so the cleanup and `GetWaitingAsync` of the EF Core store throw there. Test them on a real SQL Server or PostgreSQL, or on the in-memory store.

### Rules to follow
- **The state must be serializable.** The default serializer is `System.Text.Json` with the web defaults. Keep services, delegates and interfaces out of the state. Replace `ICatSagaSerializer` to use another format.
- **`Build` must give the same steps every time.** The workflow is built again on every resume, and the saved position points into those steps.
- **Name every step that waits, and keep the names unique.** The name is how the instance finds its wait, so two wait steps in one workflow must not share a name. A name does not change when you add a step before it. Never remove or reorder a step while instances wait. Raise the version of the workflow when you must, see `ICatVersionedWorkflow` in the [Cat.FluentWorkflows](../Cat.FluentWorkflows/README.md) readme. A resume with another version fails with a `Conflict`.
- **Keep the stored names while instances wait.** An instance stores these names, and a rename or a move breaks the instances that wait:
  - **The saga name.** It is the full name of the workflow class, unless `AddCatSaga` got a name. A rename or a move of the class without a name makes every answer an `InternalServerError` until the old name is back. Give a name to be free to move the class.
  - **The answer types.** A wait stores the full name of its answer type and the name of its assembly, without the version. A new build or a rollback reads it, but a rename, a move to another namespace or to another assembly does not.
  - **The loop state types.** A `ForEach` that waits stores the type of its loop state in the checkpoint. The serializer ignores the assembly version in it, but not a rename or a move.
- **Steps before a wait step may run twice.** When two answers race, the loser has already run its steps when the store refuses its update. Write them so that a second run does no harm.
- **Write the other side to copy the correlation id.** Without it the answer finds no instance.

### Upgrade to wait ids and a timeout queue per service
An older version of the module put the instance id in every request and sent every timeout to the queue `Cat.Sagas.CatSagaTimeout`. Two services with sagas then took each other's timeouts, and a late answer could resume a later wait. The new version changes this, and it breaks a few things:

1. **`AddCatSagasModule` needs the name of the timeout queue.** It has no default, because only you know whether a timeout still waits on the old queue. When only one service has sagas, you can pass `Cat.Sagas.CatSagaTimeout`, and nothing moves. Otherwise give every service a new name of its own, such as `Orders.SagaTimeout`. A timeout that was scheduled on the old queue before the upgrade still arrives there, and no service reads it any more. After the longest timeout of your sagas has passed, look for instances that still wait, see [Find a stuck saga](#find-a-stuck-saga).
2. **Add the table and the column.** `AddCatSagas` maps the new table `CatSagaWaits` and the new column `Errors`, and changes the index on `Status` to one on `Status` and `UpdatedAt`. Add a migration. A database first service takes the new files of `cat-saga-table`.
3. **A store of your own gets `FindByWaitAsync`,** and saves `CatSagaInstance.NewWaitIds` with the instance. See [Keep the instances in your database](#keep-the-instances-in-your-database).
4. **A handler that looked up the saga by the correlation id of a request** calls `FindByWaitAsync` first, and `FindAsync` for a request from before the upgrade.

An instance that waits during the upgrade still finishes. Its request carried the instance id, and an answer with an instance id still finds its wait by its answer type. A wait type that was stored with an assembly version is still read.

### Upgrade to a saga that finds the outbox
An older version of the module needed a call of its own when the outbox was on. The saga now reads the registered sink, see [Use the outbox](#use-the-outbox). When you upgrade:

1. **Remove the call to `AddCatSagasOutbox`.** The method is gone, and so is the class `CatSagaOptions` that it set.
2. **A sink of your own that stores for later** implements `ICatStoringMessageSink` of `Cat.Messaging.Abstractions`.
### Test a saga
Use `CatInMemorySagaStore` and a fake message sender, such as `FakeMessageSender` of [Cat.UnitTesting](../Cat.UnitTesting/README.md). Start the saga and read the request from the sender. Then call `ICatSagaDispatcher.ResumeAsync` with the correlation id of the request and an answer that carries the same id, as the other service does. Read the instance from the store to see the status and the state.

<!-- region end: Usage-->

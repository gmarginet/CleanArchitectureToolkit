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

# Cat.Outbox <!-- omit in toc -->

<!-- region start: Intro-->
Cat.Outbox saves outgoing messages in the same unit of work as your data, and sends them to the bus later. A crash between saving the data and sending the message no longer loses the message.

The module plugs into `Cat.Messaging` through the sink seam `ICatOutgoingMessageSink`, so the code that sends a message does not change. `Cat.Messaging` never references the outbox. The store for EF Core is a project of its own, so a service picks the storage it needs.
<!-- region end: Intro-->

## Table of contents <!-- omit in toc -->
- [NuGet packages](#nuget-packages)
- [Namespaces](#namespaces)
- [Dependencies](#dependencies)
- [Usage](#usage)
  - [Turn the outbox on](#turn-the-outbox-on)
  - [Where to send from](#where-to-send-from)
  - [When a message cannot be sent](#when-a-message-cannot-be-sent)
  - [Send a failed message again](#send-a-failed-message-again)
  - [Run several instances](#run-several-instances)
  - [Count failed messages](#count-failed-messages)
  - [Clean the outbox](#clean-the-outbox)
  - [Keep the trace of the caller](#keep-the-trace-of-the-caller)
  - [Upgrade from 1.0.0-rc.2](#upgrade-from-100-rc2)
  - [Tests](#tests)

## NuGet packages
<!-- region start: NuGet-->
[![NuGet Version](https://img.shields.io/nuget/vpre/gmarginet.Cat.Outbox)](#nuget-packages)

| Package | Role | Targets | Install | Downloads |
|---------|------|---------|---------|-----------|
| [Cat.Outbox.Abstractions](https://www.nuget.org/packages/gmarginet.Cat.Outbox.Abstractions/) | Contracts | netstandard2.0 | `dotnet add package gmarginet.Cat.Outbox.Abstractions` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Outbox.Abstractions)](https://www.nuget.org/packages/gmarginet.Cat.Outbox.Abstractions/) |
| [Cat.Outbox](https://www.nuget.org/packages/gmarginet.Cat.Outbox/) | Implementation | netstandard2.0 | `dotnet add package gmarginet.Cat.Outbox` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Outbox)](https://www.nuget.org/packages/gmarginet.Cat.Outbox/) |
| [Cat.Outbox.EFCore](https://www.nuget.org/packages/gmarginet.Cat.Outbox.EFCore/) | Outbox storage for EF Core | net10.0, net11.0 | `dotnet add package gmarginet.Cat.Outbox.EFCore` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Outbox.EFCore)](https://www.nuget.org/packages/gmarginet.Cat.Outbox.EFCore/) |

<!-- region end: NuGet-->

## Namespaces
<!-- region start: Namespaces-->

| Namespace | What it holds |
|-----------|---------------|
| [Cat.Outbox.Abstractions](namespaces/Cat.Outbox.Abstractions/index.md) | The contract of the outbox store, the items it hands out and the order scope. |
| [Cat.Outbox](namespaces/Cat.Outbox/index.md) | The sink, the background sender, the options and the meter. |
| [Cat.Outbox.EFCore](namespaces/Cat.Outbox.EFCore/index.md) | The outbox tables and store for EF Core. |

<!-- region end: Namespaces-->

## Dependencies
<!-- region start: Dependencies-->

| Module | Why Cat.Outbox needs it |
|--------|-------------------------|
| [Cat.Messaging](../Cat.Messaging/README.md) | It stores a `CatOutgoingMessage` and plugs into the sender through `ICatOutgoingMessageSink` of `Cat.Messaging.Abstractions`. |

<!-- region end: Dependencies-->

## Usage
<!-- region start: Usage-->
### Turn the outbox on

Without the outbox, a message is sent at once. When the service crashes between saving the data and sending the message, the message is lost. The outbox closes that gap. The message is saved in the same `SaveChanges` as the data, and a background service sends it afterwards.

Add the `Cat.Outbox` and `Cat.Outbox.EFCore` packages. Map the table in your context and register the outbox after the module:

```csharp
using Cat.Outbox.EFCore;
using Cat.Outbox.EFCore.Extensions;
using Cat.Outbox.Extensions;

public class OrdersDbContext : DbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.AddCatOutbox();
    }
}

builder.Services.AddCatMessagingModule();
builder.Services.AddCatMessagingAzureServiceBus(options => options.ConnectionString = connectionString);
builder.Services.AddCatOutboxEfCore<OrdersDbContext>();
builder.Services.AddCatOutbox(options => options.PollInterval = TimeSpan.FromSeconds(2));
```

Add a migration afterwards, so the tables `CatOutbox` and `CatOutboxLease` exist. A database first service gets them from the template item `cat-outbox-table` of `gmarginet.Cat.Templates`. Your code does not change: `ICatMessageSender` now stores the message, and your own `SaveChanges` saves it with the entities.

What to know:
- The sender marks a message as sent only after the bus accepted it. A crash in between sends the message twice, never zero times. A receiver must handle a message more than once.
- A scheduled message keeps its `scheduledAt` in the outbox and goes to the bus when the sender picks it up. The store saves the time in UTC, so a time with any offset works, also on PostgreSQL. It is the same moment, and it comes back with offset 0.
- A message that fails does not block the outbox. It holds back only the messages of its own queue or topic and session, and gives up after a while. See [When a message cannot be sent](#when-a-message-cannot-be-sent).
- **Growth.** The sender never deletes a sent or a failed row. See [Clean the outbox](#clean-the-outbox).

### Where to send from

With the outbox on, `ICatMessageSender` only adds a row to the context. The row reaches the table with the next `SaveChanges` of the same scope. So send before the last `SaveChanges` of the scope, not after it.

- **A command handler on EF Core.** Send the message, then save. The command handler of `Cat.EFCore` saves at the end, so a send in the handler is safe.
- **A handler on Dapper, or a handler that only publishes.** Nothing saves the context, so the message is never stored and never sent. Call `SaveChangesAsync` on the context of the outbox after the send, or send without the outbox. A Dapper handler can also save its work and the message in one transaction, see [Use the outbox and the inbox](../Cat.Dapper/README.md#use-the-outbox-and-the-inbox) of `Cat.Dapper`.
- **Code that runs after the save.** A message sent there waits for a save that never comes.
- **A handler that saves more than once.** The first `SaveChanges` after the send stores the row. When a later save fails, the message still goes out for work that only half happened. Save once, or wrap the saves in one transaction.

When a scope ends with outbox rows that were added and not saved, the EF Core store logs a warning with the `MessageId` and the `EntityName` of each row. That is right when the request failed, because the work the message describes did not happen either. Otherwise the warning shows a message that was sent too late, so watch for it in your first test run.

### When a message cannot be sent

The transport can refuse a message. The topic may not exist yet, the message may be too large, or the bus may be down. The outbox cannot tell an outage from a message that will never go, so it handles both the same way:
1. The sender records the failed try in the row: `AttemptCount` goes up, `LastError` holds the type and the message of the error, and `NextAttemptAt` holds the time of the next try.
2. The wait before the next try starts at `PollInterval` and doubles after every try, up to `MaxRetryDelay`: 5, 10, 20, 40 seconds and so on, then 5 minutes.
3. After `MaxAttempts` tries the sender marks the row as failed with `FailedAt` and stops trying it. With the defaults, that is after about 45 minutes. A failed row stays in the table until you send it again or delete it.

While a message waits for its next try, it holds back the messages behind it with the same key, so their order is kept. `OrderScope` decides the key:

| `OrderScope` | A failing message holds back |
|--------------|------------------------------|
| `PerEntitySession` (default) | The messages of the same queue or topic and the same session. A message with no session is held back by the messages of its queue or topic with no session. |
| `Global` | Every message of the outbox. |
| `None` | Nothing. Even the messages of one session can pass each other. |

```csharp
builder.Services.AddCatOutbox(options =>
{
    options.OrderScope = CatOutboxOrderScope.PerEntitySession;
    options.MaxAttempts = 15;
    options.MaxRetryDelay = TimeSpan.FromMinutes(5);
});
```

Some errors can never pass, such as a message that is too large. Tell the sender which ones with `IsFinalError`, and it marks the row as failed at the first try. The row then stops holding back its key at once, also with `MaxAttempts` set to `null`. For Service Bus:

```csharp
builder.Services.AddCatOutbox(options => options.IsFinalError = exception =>
    exception is ServiceBusException { Reason: ServiceBusFailureReason.MessageSizeExceeded });
```

What to know:
- **The order of a key.** The sender sends the rows of one key in the order they were added. The rows of one request keep that order, also when they are saved in one `SaveChanges`. Two requests whose transactions overlap can go out in either order, because their order was never fixed.
- **The settings are checked at startup.** `MaxAttempts` is `null` or at least 1, `BatchSize` is at least 1, and `PollInterval`, `MaxRetryDelay` and `LeaseDuration` are longer than zero. A wrong value stops the host with an `OptionsValidationException` when it starts, before it takes requests.
- **Why `PerEntitySession` is the default.** Service Bus keeps the order inside a session, not over queues and topics. So a receiver can never count on an order over two queues or topics, and `Global` only adds blocking. Choose `Global` only when one process reads several of your queues and topics and needs them in the order you sent them.
- **A failed row lets the others go.** Once a row is failed, the rows behind it are sent, so the failed message loses its place in the order.
- **Never give up.** Set `MaxAttempts` to `null` when a receiver breaks if one message is skipped, such as a projection that needs every event in order. The row keeps trying with the same waits and holds back its key until it goes.
- **A row that cannot be read** fails at once, without a wait. An example is broken JSON in `PropertiesJson` after a change by hand. Trying again cannot fix it.
- **A final error.** `IsFinalError` gets the exception of the transport. When it returns true, the row is failed after one try, and you send it again or delete it as any failed row. The default is null, so every error gets all its tries. `Cat.Outbox` does not know the Service Bus SDK, so you name the errors. When your function throws, the sender logs a warning and tries the row again later.
- **Sagas.** A saga of `Cat.Sagas` sees that the outbox is on and saves its request with its instance. See the [Cat.Sagas](../Cat.Sagas/README.md) readme. With the default `OrderScope`, a failing request of a saga does not hold back its timeout message, because the timeout goes to another queue. The saga times out as it should. With `Global` the timeout waits behind the request.
- **The log.** A failed try is a warning and a failed row is an error. Both name the `Id` of the row, the `MessageId` and the `EntityName`, and hold the exception.

### Send a failed message again

`ICatOutboxStore` lists the failed rows, lists the rows that still try, and sends a failed row again. You can build an admin endpoint or a support screen on it without knowing the table:

```csharp
app.MapGet("/admin/outbox/failed", (ICatOutboxStore store, int skip = 0) => store.GetFailedAsync(100, skip));
app.MapGet("/admin/outbox/retrying", (ICatOutboxStore store, int skip = 0) => store.GetRetryingAsync(100, skip));
app.MapPost("/admin/outbox/{id}/retry", (Guid id, ICatOutboxStore store) => store.RetryFailedAsync(id));
app.MapPost("/admin/outbox/retry-all", (ICatOutboxStore store) => store.RetryAllFailedAsync());
```

What to know:
- **Failed or still trying.** `GetFailedAsync` lists the rows the sender gave up on, the oldest failure first. `GetRetryingAsync` lists the pending rows that failed at least once and still try, the oldest first, with their last error and their next try. A blocked key shows up there, also with `MaxAttempts` set to `null`. Look there first when messages of a queue or topic stop arriving.
- **Pages.** Both lists take a `skip`, so a screen can page. Rows with the same time come in the order of their `Id`, so two pages do not overlap.
- **What a retry does.** It clears `FailedAt`, `AttemptCount` and `NextAttemptAt`, so the row is pending again and gets all its tries again. It runs at once, with its own statement.
- **After an outage.** An outage longer than the time of all tries leaves a failed row for every queue or topic that sent something. `RetryAllFailedAsync` sends them all again with one call.
- **An expired token.** A row keeps the token of the user from the moment the message was accepted. A row that is sent after that token expired, after an outage or a retry, reaches the receiver with an expired token. The receiver of `Cat.EventProcessor` still accepts it for `ExpiredTokenGrace`, 1 hour by default, so a short outage does no harm. Only after a longer outage does the receiver dead letter it as `Unauthorized`. Resubmitting the dead letter does not help, because it keeps the expired token. Send the work again with a fresh token instead.
- **Protect the endpoints.** A failed row holds the whole message, and `LastError` can name your queues and topics.
- **Without code.** An operator can do the same with SQL. On SQL Server:

```sql
UPDATE dbo.CatOutbox SET FailedAt = NULL, AttemptCount = 0, NextAttemptAt = NULL WHERE FailedAt IS NOT NULL;
```

  On PostgreSQL:

```sql
UPDATE "CatOutbox" SET "FailedAt" = NULL, "AttemptCount" = 0, "NextAttemptAt" = NULL WHERE "FailedAt" IS NOT NULL;
```

### Run several instances

Only one instance of a service sends at a time. The sender holds a lease in the table `CatOutboxLease`. It takes or renews the lease at the start of every round, and renews it before a message when less than half of `LeaseDuration` is left. Another instance that finds the lease taken sends nothing in that round.

What to know:
- **Taking over.** An instance that stops gives the lease back, and another instance takes over in its next round. An instance that crashes keeps the lease until it runs out, after `LeaseDuration`, 2 minutes by default.
- **Keep half of `LeaseDuration` longer than one send.** A send starts with at least half of the lease left, 1 minute with the default of 2 minutes. The Service Bus SDK waits up to a minute for a try and retries a few times. When the lease runs out during a send, another instance starts, and the message of that send can go out twice. Raise `LeaseDuration` when your sends can take longer.
- **The clock of the database** decides when a lease runs out, so instances whose clocks drift apart cannot both hold it.
- **The first round saves through your context.** The table `CatOutboxLease` starts empty. In the first round ever, the EF Core store adds the lease row and calls `SaveChangesAsync` of your context, in a background scope with no user. An override of `SaveChanges` or an interceptor of yours, such as an audit that needs a user, must allow that save. When it throws, no round gets the lease and nothing is sent, and the error log of each round shows its exception. After the first round the store changes the row with its own statement, which runs no interceptor.
- **One sender per service.** All messages of a service go through one instance. Add instances for the work of your service, not for the outbox.
- **Speed.** The sender reads `BatchSize` messages, 50 by default, and sends them one after the other, so the order of a key holds. Each message costs a send to the bus and an update of its row, plus a renewal of the lease when half of it has passed. After a full batch in which every message went out, it reads the next batch at once. After a batch that was not full, or one with a failure, it waits `PollInterval`, 5 seconds by default, so it does not hammer a bus that is down. A burst therefore goes out as fast as the bus accepts one message after the other. A steady stream that keeps the batches just under full waits `PollInterval` every time, so raise `BatchSize` or lower `PollInterval` when the outbox table keeps growing.

### Count failed messages

The sender counts the messages it handled on the meter `Cat.Outbox`. The counter `cat.outbox.messages` has the tags `entity` and `status`, where the status is `sent`, `retried` or `failed`. Add the meter to your OpenTelemetry setup and alert when the `failed` count goes up:

```csharp
builder.Services.AddOpenTelemetry().WithMetrics(metrics => metrics.AddMeter(CatOutboxTelemetry.SourceName));
```

The counter only counts the messages the sender handled. When every round fails, such as after an upgrade without the new columns, or a send hangs, it counts nothing. The gauge `cat.outbox.round.age` on the same meter shows that case. It holds the seconds since the last round of the sender in this process that ended without an exception. A round in which another instance held the lease also counts as ended. Alert when it passes a few times `PollInterval`, such as 1 minute with the defaults. Only the process that runs the sender reports the gauge.

Neither of the two shows a backlog. A key that waits for a row that keeps failing, with `MaxAttempts` set to `null`, never counts as `failed`, and a sender that cannot keep up fails nothing at all. The gauge `cat.outbox.pending.age` shows both. It holds the age in seconds of the oldest pending message the sender knows at the end of its last round: the oldest message it read, or the oldest message it saw fail that still tries. It is 0 when nothing waits. Alert when it passes the time a message may take to arrive, such as 10 minutes. Then look at the rows that still try, see [Send a failed message again](#send-a-failed-message-again).

What to know:
- **The `retried` count** goes up at every failed try. A steady rise means a key that waits.
- **Only the instance with the lease** reports `cat.outbox.pending.age`. The other instances report nothing, so take the highest value over the instances.
- **After a restart** the sender only knows a row that still tries from its next try on, at most `MaxRetryDelay` later.
- **A store of your own** fills `CreatedAt` of each item that `GetPendingAsync` returns. The sender leaves an item without it out of the gauge.

The module needs no telemetry module for it. `AddCatTelemetry` of `Cat.Telemetry` adds the meter for you, through `CatTelemetryNames.Outbox`.

### Clean the outbox

The table grows by one row for every message. A row holds the whole message, with its body and its token, so it is bigger than an inbox row. The module does not delete rows by itself, so you run a job that does.

`ICatOutboxStore` of `Cat.Outbox.Abstractions` has a method for the sent rows and one for the failed rows:

```csharp
var deleted = await outboxStore.DeleteOlderThanAsync(DateTimeOffset.UtcNow.AddDays(-30), cancellationToken);
var deletedFailed = await outboxStore.DeleteFailedOlderThanAsync(DateTimeOffset.UtcNow.AddDays(-90), cancellationToken);
```

What to know:
- **Only sent rows.** `DeleteOlderThanAsync` deletes the rows with a `SentAt` before the time limit. A row that is pending or failed stays, however old it is.
- **Failed rows only when you decide.** Nothing deletes a failed row by itself. Call `DeleteFailedOlderThanAsync` after the time you give your support team to look. A failed row keeps its token, so this is also how you stop keeping it.
- **How long a row must live.** A sent row only helps you find a message that went missing. Keep it as long as you want that trace, and know that its token stays in the table for as long as the row does.
- **It runs at once.** The method deletes the rows right away and does not wait for a `SaveChanges`. Call it from a scope of its own, such as a job or a worker.
- **A big table.** The EF Core store deletes the oldest rows first, at most 1000 rows per statement, until none are left, and returns the total. So the first run after months does not run past the command timeout, and the inserts of your handlers wait only a moment. Each statement commits on its own, so a cleanup that stops halfway keeps its progress.
- **The indexes.** The table has an index that starts with `SentAt` and one on `FailedAt`, so neither cleanup scans the whole table.
- **Any offset.** The store turns the time into UTC first, so a local time such as `DateTimeOffset.Now.AddDays(-30)` works on PostgreSQL too.
- **Your own job.** You schedule the call. Any scheduler works, and `Cat.Scheduling` can run it, but the module does not need it.
- **Other stores.** A store of your own implements the method too.

### Keep the trace of the caller

A message that goes through the outbox keeps the trace of the code that sent it. When the message is stored, the store saves the W3C `traceparent` of the running activity in the column `TraceParent`. When the background service sends the message, the store puts that value on it as the property `Diagnostic-Id`. A receiver that reads `Diagnostic-Id` can continue the trace of the caller. The receiver of `Cat.EventProcessor` does that, see [Traces](../Cat.EventProcessor/README.md#traces).

What to know:
- **New column.** `CatOutbox` has the column `TraceParent`, `nvarchar(55)` and nullable. Add a migration for it. A row that is already stored has no trace and is sent as before.
- **No activity, no property.** A message stored with no running activity gets no `Diagnostic-Id`, and the Service Bus SDK puts its own on it.
- **Your own `Diagnostic-Id` wins.** The store never replaces a `Diagnostic-Id` that you put in the properties of the message.
- **Without the outbox.** `Cat.Messaging` leaves the trace to the Service Bus SDK, as before.

### Upgrade from 1.0.0-rc.2

The version after `1.0.0-rc.2` adds the failed state, the order scope and the lease. Do these steps when you upgrade.

**The tables.** `CatOutbox` gets the columns `AttemptCount`, `NextAttemptAt`, `FailedAt` and `LastError`, an index on `EntityName`, `SessionId` and `CreatedAt`, and an index on `FailedAt`. The index on `SentAt` and `CreatedAt` becomes an index on `SentAt`, `FailedAt` and `CreatedAt`, so the query for pending rows skips the failed rows. The new table `CatOutboxLease` holds the lease.
- Code first: add a migration.
- Database first on SQL Server: run `dotnet new cat-outbox-table --Database SqlServer --force` in the folder of the solution and deploy the SQL project. The SQL project writes the `ALTER` statements itself.
- Database first on PostgreSQL: run `dotnet new cat-outbox-table --Database PostgreSQL --force`. Run `Scripts/CatOutboxLease.sql` with `psql`, and run these statements on the existing table:

```sql
ALTER TABLE "CatOutbox" ADD COLUMN IF NOT EXISTS "AttemptCount" integer NOT NULL DEFAULT 0;
ALTER TABLE "CatOutbox" ADD COLUMN IF NOT EXISTS "NextAttemptAt" timestamp with time zone NULL;
ALTER TABLE "CatOutbox" ADD COLUMN IF NOT EXISTS "FailedAt" timestamp with time zone NULL;
ALTER TABLE "CatOutbox" ADD COLUMN IF NOT EXISTS "LastError" varchar(2000) NULL;
CREATE INDEX IF NOT EXISTS "IX_CatOutbox_EntityName_SessionId_CreatedAt" ON "CatOutbox" ("EntityName", "SessionId", "CreatedAt");
CREATE INDEX IF NOT EXISTS "IX_CatOutbox_FailedAt" ON "CatOutbox" ("FailedAt");
DROP INDEX IF EXISTS "IX_CatOutbox_SentAt_CreatedAt";
CREATE INDEX IF NOT EXISTS "IX_CatOutbox_SentAt_FailedAt_CreatedAt" ON "CatOutbox" ("SentAt", "FailedAt", "CreatedAt");
```

**The behavior.**
- A wrong setting stops the host when it starts. Before, the service started and stopped a moment later.
- The sender renews the lease when less than half of `LeaseDuration` is left, not before every message. Keep half of it longer than one send.
- The default `OrderScope` is `PerEntitySession`. Before, one failing message held back every message. Set `Global` to keep that.
- A message is marked as failed after 15 tries. Before, it was tried forever. Set `MaxAttempts` to `null` to keep that.

**A store of your own.** `ICatOutboxStore` changed, so a store you wrote no longer compiles. The compiler shows what is missing:
- `GetPendingAsync` gets the order scope and the current time. Leave out a row whose `NextAttemptAt` is later than now, and a row with an older pending row of the same key that failed at least once. Fill `AttemptCount` of the item, and fill `ReadError` instead of throwing when a row cannot be read.
- `RecordFailedAttemptAsync` and `MarkFailedAsync` record a failed try and a failed row.
- `GetFailedAsync`, `RetryFailedAsync`, `RetryAllFailedAsync` and `DeleteFailedOlderThanAsync` serve the failed rows. `GetFailedAsync` takes a `skip` before the cancellation token, so a call that passes the token by position needs `cancellationToken:`.
- `GetRetryingAsync` lists the pending rows with an `AttemptCount` above 0, oldest first, with a `skip`.
- `GetPendingAsync` fills `CreatedAt` of each item, for the gauge `cat.outbox.pending.age`.
- `TryAcquireLeaseAsync` and `ReleaseLeaseAsync` hold the lease. Without a lease that works, several instances send the same rows.

The EF Core store in `Cat.Outbox.EFCore` is the example to follow.

### Tests

Two kinds of test cover a handler that sends a message.

**The logic of the handler.** Give it a `FakeMessageSender` from `Cat.UnitTesting.Messaging`. It records what the handler published, and the outbox plays no part.

```csharp
var sender = new FakeMessageSender();
var handler = new PlaceOrderHandler(context, sender);

await handler.HandleAsync("ORD-1");

Assert.That(sender.Of<OrderPlaced>().Single().OrderNumber, Is.EqualTo("ORD-1"));
```

**The message is stored with the data.** Use the real sender and the real store on SQLite in memory. Register the messaging module, a transport, `AddCatOutboxEfCore` and `AddCatOutbox`, and run the handler in a scope. After its `SaveChanges`, read the table from a second scope.

```csharp
services.AddDbContext<OrdersContext>(options => options.UseSqlite(connection));
services.AddSingleton<ICatMessageTransport>(transport);
services.AddCatMessagingModule();
services.AddCatOutboxEfCore<OrdersContext>();
services.AddCatOutbox();

// Run the handler in a scope. Then, in a new scope:
Assert.That(await context.Orders.CountAsync(), Is.EqualTo(1));
Assert.That(await context.Set<CatOutboxMessage>().CountAsync(), Is.EqualTo(1));
Assert.That(transport.Sent, Is.Empty);
```

The transport stays empty because only the background sender calls it, and a test that builds the provider without a host never starts that sender. A handler that forgets its `SaveChanges` leaves the table empty, and this test finds it. Keep the connection open for the whole test, because SQLite in memory drops the database when the last connection closes. The tests of this module hold both examples in `OutboxHandlerTests`.

SQLite cannot sort by a `DateTimeOffset`, so `GetPendingAsync` throws there, and the cleanup compares one in a query, which SQLite cannot translate either. A test of the sender loop or the cleanup needs a real SQL Server or PostgreSQL.
<!-- region end: Usage-->

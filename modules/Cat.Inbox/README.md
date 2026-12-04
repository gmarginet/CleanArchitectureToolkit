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

# Cat.Inbox <!-- omit in toc -->

<!-- region start: Intro-->
Cat.Inbox skips work that was handled before. It claims the id of a message or call in the service database before the work, and marks it as handled in the same `SaveChanges` as the work, so a repeat finds the id and is skipped. A copy that comes while the work runs never runs it a second time. It serves a message from the bus and an inbound HTTP call, such as a webhook.

A payment provider sends a webhook at least once, and often twice. A handler that cannot run twice, such as one that books a refund in a ledger, needs to skip the second one. The module is split in an abstractions project, the EF Core store and the ASP.NET Core endpoint filter, so a service picks the parts it needs. A service with a webhook and no bus pulls in no event processor.
<!-- region end: Intro-->

## Table of contents <!-- omit in toc -->
- [NuGet packages](#nuget-packages)
- [Namespaces](#namespaces)
- [Dependencies](#dependencies)
- [Usage](#usage)
  - [Set up the store](#set-up-the-store)
  - [The mark follows the work](#the-mark-follows-the-work)
  - [Skip a repeated webhook](#skip-a-repeated-webhook)
  - [Skip a repeated bus message](#skip-a-repeated-bus-message)
  - [See the repeats](#see-the-repeats)
  - [Clean the inbox](#clean-the-inbox)
  - [Upgrade from 1.0.0-rc.2](#upgrade-from-100-rc2)
  - [Tests](#tests)

## NuGet packages
<!-- region start: NuGet-->
[![NuGet Version](https://img.shields.io/nuget/vpre/gmarginet.Cat.Inbox.Abstractions)](#nuget-packages)

| Package | Role | Targets | Install | Downloads |
|---------|------|---------|---------|-----------|
| [Cat.Inbox.Abstractions](https://www.nuget.org/packages/gmarginet.Cat.Inbox.Abstractions/) | Contracts | netstandard2.0 | `dotnet add package gmarginet.Cat.Inbox.Abstractions` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Inbox.Abstractions)](https://www.nuget.org/packages/gmarginet.Cat.Inbox.Abstractions/) |
| [Cat.Inbox.AspNetCore](https://www.nuget.org/packages/gmarginet.Cat.Inbox.AspNetCore/) | Endpoint filter for inbound HTTP calls | net10.0, net11.0 | `dotnet add package gmarginet.Cat.Inbox.AspNetCore` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Inbox.AspNetCore)](https://www.nuget.org/packages/gmarginet.Cat.Inbox.AspNetCore/) |
| [Cat.Inbox.EFCore](https://www.nuget.org/packages/gmarginet.Cat.Inbox.EFCore/) | Inbox storage for EF Core | net10.0, net11.0 | `dotnet add package gmarginet.Cat.Inbox.EFCore` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Inbox.EFCore)](https://www.nuget.org/packages/gmarginet.Cat.Inbox.EFCore/) |

<!-- region end: NuGet-->

## Namespaces
<!-- region start: Namespaces-->

| Namespace | What it holds |
|-----------|---------------|
| [Cat.Inbox.Abstractions](namespaces/Cat.Inbox.Abstractions/index.md) | The contract of the inbox store, the handling scope and the hold. |
| [Cat.Inbox.AspNetCore](namespaces/Cat.Inbox.AspNetCore/index.md) | The endpoint filter that skips an inbound HTTP call that was handled before. |
| [Cat.Inbox.EFCore](namespaces/Cat.Inbox.EFCore/index.md) | The inbox table and its store for EF Core. |

<!-- region end: Namespaces-->

## Dependencies
<!-- region start: Dependencies-->

Cat.Inbox has no dependencies on other CAT modules.

<!-- region end: Dependencies-->

## Usage
<!-- region start: Usage-->
### Set up the store

Map the table in the context that the handlers use, register the store and add a migration, so the `CatInbox` table exists.

```csharp
using Cat.Inbox.EFCore;
using Cat.Inbox.EFCore.Extensions;

public class OrdersDbContext : DbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.AddCatInbox();
    }
}

builder.Services.AddCatInboxEfCore<OrdersDbContext>();
```

The store is plain EF Core, so it works on SQL Server and on PostgreSQL with the same code. `ICatInboxStore` lives in `Cat.Inbox.Abstractions`, so you can register a store of your own.

How a row lives:
- **The claim.** Before the work, `ClaimAsync` inserts the row in a save of its own, marked as running, with the token of the copy in `ClaimedBy` and an expiry time in `ClaimExpiresAt`. A second copy fails on the key of the table, so the work never runs twice at the same moment. The store reads the row after a failed insert. Only when the row exists does a copy hold the claim. Otherwise the store throws the error of the database, so a short database error fails the handling and it is retried.
- **The mark.** `MarkHandled` changes the tracked row to handled without a save. The first save of the work commits the mark with it, also in a scope of its own, see [The mark follows the work](#the-mark-follows-the-work). `SavePendingAsync` saves the mark after a success when no save carried it, such as for a handler that only calls a payment API or sends a mail. It returns false when no inbox row was pending. It also saves the other pending changes of its context, such as an outbox row.
- **The token.** The mark and a release only touch a row that still carries the token of their own claim. When another copy took the claim over in the meantime, the save of the handler fails with a `DbUpdateConcurrencyException`, and its work is rolled back with it.
- **The release.** After a failed handling, also a cancelled one, `ReleaseAsync` sets the expiry to a fixed time long gone, so a retry takes the claim over at once. A row that the save of the handler already marked as handled goes back to running. A released row stays until the cleanup.
- **The take over.** `TakeOverAsync` takes a released row first, and then, by the rule the caller passes, a claim that ran out or a claim that still runs. It is one update, so only one copy gets the row.
- **Other changes first.** `ClaimAsync` throws an `InvalidOperationException` that names the pending changes when the context holds changes that are not saved yet. The save of the claim would write them before the work runs. Save them first, or put the inbox filter earlier.
- **A handler saves once.** Save the work in one `SaveChanges`, or in one transaction. The first save carries the mark, so after a crash the repeat skips whatever came later, such as the second of two commands. The store logs a warning with the message type for a save after the mark. A handler that saves part of its work and fails afterwards runs that part again on the retry, because the release puts the row back to running. The module opens no transaction for the handler, because the handler decides when to start one.

### The mark follows the work

The receiver of `Cat.EventProcessor` and the endpoint filter open `CatInboxHandling` before the claim. `MarkHandled` puts the mark in it, and an EF Core interceptor that `AddCatInboxEfCore` registers adds the mark to the first save of the work. That save can be in any scope of the handling, such as the fresh scope and context of a command of `ICatCommandProcessor`, or of the service request of a `MapCat` endpoint. The work and the mark then commit in one `SaveChanges`.

How it works:
- **One save carries it.** Only a save of the context type of `AddCatInboxEfCore<TDbContext>` carries the mark, once. A context that tracks the row itself, such as the one of the receiver, commits it with its own row. Any other context gets a stub of the row.
- **The token still counts.** The stub carries the token of the claim, so the save of the command fails with a `DbUpdateConcurrencyException` when another copy took the claim over. The work of the command rolls back with it.
- **A failed save.** A save that fails or is cancelled rolled the mark back, so the next save carries it. Every try of a retry of `Cat.Resilience` runs in a fresh scope, and the try that succeeds carries the mark.
- **A transaction of your own.** A save inside `BeginTransaction` carries the mark, but it only counts as saved at the commit. A rollback, or a dispose without a commit, puts it back to pending, so the next try carries it. A second save in the same transaction logs no warning, because it commits with the mark. While a `TransactionScope` is open, no save carries the mark, and the receiver saves it after the handling.
- **The hold.** While a `CatInboxHold` is open, no save carries the mark. `Cat.FluentWorkflows` opens one around every run and resume of a workflow, because its steps save more than once. The mark then goes out with the save of the saga instance, or with the save of the receiver after a plain workflow. Open a hold of your own around work that saves more than once and is safe to repeat.
- **After the handling.** The receiver and the endpoint filter close the handling at the end, so a task the handler didn't await never carries the mark.

The interceptor reaches the context through `ConfigureDbContext`, so it works with `AddDbContext`, `AddDbContextPool`, `AddDbContextFactory` and `AddPooledDbContextFactory`. A context that only configures itself in `OnConfiguring` needs one line there:

```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.UseSqlServer(connectionString).AddCatInboxInterceptor<OrdersDbContext>(loggerFactory);
}
```

The logger factory is optional. Without it the warning of a second save isn't logged. The line next to `AddCatInboxEfCore` does no harm.

`ExistsAsync` and `Add` stay for a handler of your own that checks the inbox by hand. `ExistsAsync` only counts a handled row, and `Add` adds a handled row without a claim. A store of your own implements every method of `ICatInboxStore`.

### Skip a repeated webhook

Put `WithCatInbox` on the endpoint. It needs `Cat.Inbox.AspNetCore`, and the namespace `Cat.Inbox.AspNetCore.Extensions`. The id of the call is the value of a header, or a value that you read from an argument the endpoint already bound.

```csharp
using Cat.Inbox.AspNetCore.Extensions;

// The provider sends its event id in a header.
app.MapPost("/webhooks/refund", HandleRefund).WithCatInbox(header: "webhook-id");

// The provider sends it in the body.
app.MapPost("/webhooks/refund", HandleRefund).WithCatInbox((RefundEvent e) => e.EventId);
```

What to know:
- **The claim before the work.** The filter claims the call in the inbox, in a save of its own, before the endpoint runs. After a success the mark rides on the first `SaveChanges` of the work, so the work and the mark commit together. An endpoint that saves nothing, such as one that only calls a payment API, still gets its mark, because the filter saves it after a success.
- **Any scope works.** The mark rides on the first save of the work, also when it runs in a scope of its own, such as a command of `ICatCommandProcessor` or the service request of a `MapCat` endpoint of `Cat.Minimal.Api`. See [The mark follows the work](#the-mark-follows-the-work).
- **A call that fails.** The filter releases the claim after an exception, a cancelled call, or a status of 400 or more, so the provider can send the call again and the retry runs. It also looks inside a typed union such as `Results<Ok, BadRequest>`, so a failure hidden in the union releases the claim too.
- **The answer to a repeat.** The filter skips the work and answers `200 OK` with no body. Pass another status per endpoint, such as `.WithCatInbox("webhook-id", StatusCodes.Status204NoContent)`. The inbox saves no answer of the first call, because a webhook provider only looks at the status.
- **Two copies at the same moment.** The second copy finds the claim of the first and answers `409 Conflict` with no body, so the provider sends it again later. The work runs once.
- **A crash during the work.** The claim stays until it runs out, after `claimDuration`, 5 minutes by default. Until then every repeat gets `409 Conflict`. The next repeat after that takes the claim over and runs the work. The clock of the database decides when a claim ran out, so instances whose clocks drift apart cannot both take it. An endpoint with slow work sets a longer claim, such as `.WithCatInbox("webhook-id", claimDuration: TimeSpan.FromMinutes(15))`, or a repeat runs the work while the first copy still runs.
- **The route in the key.** The key of the row is the method and the route of the endpoint, a bar and the id, such as `POST /webhooks/refund|evt_123`. A provider that sends one event with one id to two endpoints of the same service runs both. The `MessageType` column holds the route too.
- **A long key.** When the route and the id together pass 128 characters, the length of the column, the filter stores `sha256:` followed by the SHA-256 of the key in hex, 71 characters. A key that fits stays as it is. A hashed row cannot be read back, but its `MessageType` still shows the route.
- **A renamed route.** The key holds the route, so a repeat of a call that came in before a rename of the route runs the work again.
- **A call without an id.** It is handled without the inbox, as a bus message without an id is. The filter logs a warning with the route and where it looked for the id, so a wrong header name or a provider that sends no id shows up.
- **Changes before the filter.** The filter throws when the context of the request already holds changes that are not saved, such as from an earlier filter. Save them first, or put `WithCatInbox` earlier.
- **The argument overload.** The filter finds the argument by its type, so the endpoint needs exactly one argument of that type.
- **No signature check.** The module does not check the signature of a webhook. Use the SDK of the provider, and let the signature check run before the inbox, as the policy check runs before the inbox on the bus. The Standard Webhooks specification names the headers `webhook-id`, `webhook-timestamp` and `webhook-signature`. Many providers send an event id with every webhook.
- **A webhook that resumes a saga.** It needs no inbox. `ICatSagaDispatcher.ResumeAsync` of `Cat.Sagas` ignores an answer for a wait that is closed or an instance that is not waiting any more.

### Skip a repeated bus message

The receiver of `Cat.EventProcessor` uses the inbox for the message types that have `UseInbox` on. It finds the `ICatInboxStore` that you register, such as with `AddCatInboxEfCore`, and `Cat.EventProcessor` references only `Cat.Inbox.Abstractions`. See [The inbox](../Cat.EventProcessor/README.md#the-inbox) in the module readme of `Cat.EventProcessor`.

The receiver keys the row on the bare `MessageId` of the bus, which is unique per message and holds at most 128 characters. Its claim does not run out by time, because the bus tells the receiver when to take over.

### See the repeats

Every repeated call of an endpoint with `WithCatInbox` leaves a trace, so you see how often a provider sends a call twice, or that a wrong id makes the inbox skip real work. The filter logs it, and counts it on the meter `Cat.Inbox`, in the counter `cat.inbox.repeats` with the tags `route` and `outcome`. A first call is not counted.

| Outcome | When | Answer | Log |
|---|---|---|---|
| `skipped` | The call was handled before. | The repeat status | Debug |
| `busy` | Another copy handles the call right now. | `409 Conflict` | Information |
| `retried` | An earlier call failed and released its claim. | The endpoint runs | Debug |
| `taken_over` | The claim of an earlier copy ran out, after a crash or work that ran longer than `claimDuration`. | The endpoint runs | Warning |

- **The meter.** Add `CatInboxTelemetry.SourceName` of `Cat.Inbox.AspNetCore` to the metrics of the OpenTelemetry setup. `AddCatTelemetry` of `Cat.Telemetry` does it for you, through `CatTelemetryNames.Inbox`.
- **What to watch.** `taken_over` means a copy crashed or ran longer than its claim. Many `busy` answers mean the provider sends again quickly, or the work is slow.
- **The bus.** The receiver of `Cat.EventProcessor` reports the same outcomes as a tag on its own counter, see [Repeats of the inbox](../Cat.EventProcessor/README.md#repeats-of-the-inbox).

### Clean the inbox

The table grows by one row for every message of a type that has `UseInbox` on, and for every call of an endpoint with `WithCatInbox`. `Cat.Sagas` adds one row for every answer of a saga too. The module does not delete rows by itself, so you run a job that does.

`ICatInboxStore` has a method for it:

```csharp
var deleted = await inboxStore.DeleteOlderThanAsync(DateTimeOffset.UtcNow.AddDays(-30), cancellationToken);
```

What to know:
- **How long a row must live.** A row only matters while the bus or the provider can still deliver the same message again. For the bus, keep it at least as long as the time to live of the queue or subscription, and add a margin. A message that fails too often goes to the dead letter queue, so keep the rows longer when you resubmit dead lettered messages. For a webhook, keep it as long as the provider keeps sending a call again.
- **It runs at once, in batches.** The method deletes the oldest rows first, in batches of 1000, until a batch is not full, and returns the total. Each batch commits on its own, so a cleanup that stops halfway keeps its progress, and a batch never locks the whole table on SQL Server, so the inserts of the handlers keep running. It does not wait for a `SaveChanges`. Call it from a scope of its own, such as a job or a worker.
- **The index.** The table has an index on `HandledAt`, so the cleanup does not scan the whole table.
- **Any offset.** The store turns the time into UTC first, so a local time such as `DateTimeOffset.Now.AddDays(-30)` works on PostgreSQL too.
- **Released and stuck claims.** `HandledAt` holds the time of the claim while a row is not handled, so the cleanup also deletes old released claims and claims of a copy that crashed.
- **Your own job.** You schedule the call. Any scheduler works, and `Cat.Scheduling` can run it, but the module does not need it.
- **Other stores.** A store of your own implements the method too.

### Upgrade from 1.0.0-rc.2

The version after `1.0.0-rc.2` adds the claim, and the mark follows the work. It changes the table, the store and the key of a webhook row. Do these steps when you upgrade.

**The table.** `CatInbox` gets the columns `ClaimedBy` and `ClaimExpiresAt`, both nullable, and an index on `HandledAt`. The rows of before stay valid, as handled rows.
- Code first: add a migration to the context that calls `AddCatInbox`.
- Database first on SQL Server: run `dotnet new cat-inbox-table --Database SqlServer --force` in the folder of the solution and deploy the SQL project. The SQL project writes the `ALTER` statements itself.
- Database first on PostgreSQL: run `dotnet new cat-inbox-table --Database PostgreSQL --force`, and run these statements on the existing table:

```sql
ALTER TABLE "CatInbox" ADD COLUMN IF NOT EXISTS "ClaimedBy" varchar(64) NULL;
ALTER TABLE "CatInbox" ADD COLUMN IF NOT EXISTS "ClaimExpiresAt" timestamp with time zone NULL;
CREATE INDEX IF NOT EXISTS "IX_CatInbox_HandledAt" ON "CatInbox" ("HandledAt");
```

**The behavior.**
- **The key of a webhook.** The filter puts the route in front of the id. The rows of the old form no longer match, so a repeat of a call that was handled just before the deploy runs the work again. The rows of the receiver keep their form.
- **A copy at the same moment.** It used to fail on the key with an unhandled exception and an error log. It now gets `409 Conflict`, and the work runs once.
- **The error log is gone.** The filter no longer logs "did not save its inbox row" for an endpoint that saves nothing. It saves the mark itself.
- **The mark follows the work.** The first save of the work carries the mark, also in a scope of its own. You can replace `ICatCurrentScopeCommandProcessor` with `ICatCommandProcessor` in a handler that used it only for the inbox. A `MapCat` endpoint with `WithCatInbox` now saves the work and the mark together.
- **A second save logs a warning.** A handling that saves again after the mark went out logs a warning with the message type. Save the work once, or in one transaction.
- **A context that only uses `OnConfiguring`.** Add `AddCatInboxInterceptor<TDbContext>()` there, see [The mark follows the work](#the-mark-follows-the-work). Without it the context keeps the second save of the mark.

**A store of your own.** `ICatInboxStore` gets `ClaimAsync`, `TakeOverAsync`, `MarkHandled` and `ReleaseAsync`. An `ICatHandledMessages` of your own in `Cat.EventProcessor` changes too. See the module readme of `Cat.EventProcessor`.

### Tests

The store is plain EF Core, so a test runs it against SQLite in memory. Map the table with `AddCatInbox`, register the store with `AddCatInboxEfCore`, and deliver the same id twice, each time in a scope of its own, as the bus does.

```csharp
var connection = new SqliteConnection("DataSource=:memory:");
await connection.OpenAsync();

var services = new ServiceCollection();
services.AddDbContext<OrdersDbContext>(options => options.UseSqlite(connection));
services.AddCatInboxEfCore<OrdersDbContext>();
var provider = services.BuildServiceProvider();

using (var scope = provider.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<OrdersDbContext>().Database.EnsureCreatedAsync();
}

for (var delivery = 0; delivery < 2; delivery++)
{
    using var scope = provider.CreateScope();
    var handler = scope.ServiceProvider.GetRequiredService<RefundHandler>();

    await handler.HandleAsync("evt-1");
}

// The work ran once, and the table has one row.
```

Keep the connection open for the whole test, because SQLite in memory drops the database when the last connection closes. A test with an id that differs must run the work again. The tests of this module hold the example in `InboxHandlingTests`.

SQLite cannot translate the comparison of a `DateTimeOffset` in a query, so `DeleteOlderThanAsync` throws there, and so does the take over of a claim that ran out. A test of the cleanup or of a crash needs a real SQL Server or PostgreSQL. The claim, the mark, the release and a copy that gets `409 Conflict` work on SQLite.
<!-- region end: Usage-->

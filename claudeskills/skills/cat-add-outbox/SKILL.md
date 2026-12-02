---
name: cat-add-outbox
description: Turn the outbox on with Cat.Outbox, so a message is stored with the data change and sent after it commits, with the cleanup. Use when the developer needs a message that must not get lost with a database change, or says "add an outbox".
---

# Add an outbox

The outbox saves the message in the same transaction as the data change. A worker sends it after the commit.

## Before you start
1. Find the service. It is the folder with the `*.CoreService` project. When the solution holds more than one service, ask which one.
2. Read the chapters "Turn the outbox on", "When a message cannot be sent", "Send a failed message again", "Run several instances", "Count failed messages", "Clean the outbox", "Keep the trace of the caller" and "Tests" in the readme of `Cat.Outbox`, and the chapter "Use the outbox" in the readme of `Cat.Messaging`. The readme is `modules/Cat.Outbox/README.md` when the solution references the module as a project. Otherwise it is `README.md` in `~/.nuget/packages/gmarginet.cat.outbox/<version>/`, with the version from `CatVersion` in `Directory.Packages.Cat.props`. The readme is the truth. Follow it when it and this skill disagree.

## Steps
1. Check that the service has `Cat.Messaging` and an EF Core database. When it has no messaging, offer `cat-add-message` first.
2. Add the packages and turn the outbox on with the call of "Turn the outbox on", on the context of the service. Mind the namespaces: `AddCatOutbox()` on the `ModelBuilder` is in `Cat.Outbox.EFCore`, `AddCatOutboxEfCore` is in `Cat.Outbox.EFCore.Extensions`, and `AddCatOutbox(options)` on the services is in `Cat.Outbox.Extensions`.
3. Add the outbox tables, `CatOutbox` and `CatOutboxLease`. A code first service gets them through a migration. A database first service gets the two table files from `dotnet new cat-outbox-table --Database <SqlServer|PostgreSQL>`, run in the folder of the solution. Run `dotnet new list cat-` first. When it shows nothing, stop and show `dotnet new install gmarginet.Cat.Templates`, and run it only when the developer says yes. Say that nothing compares the table with the model of the outbox.
4. Send the messages through the sender as before. With the outbox on, the sender stores the message with the next `SaveChanges`. Check that the handler calls `SaveChanges`, because nothing is sent before it.
5. Add the cleanup, as "Clean the outbox" shows. The call alone does nothing until something runs it. Put it in a command handler that takes the time limit, as the demo does, and schedule it with `cat-add-job` or any scheduler the service has. The handler does not save, because the store deletes at once. Ask the developer how long a failed row may stay, and add `DeleteFailedOlderThanAsync` only when they want failed rows deleted.
6. Tell the developer how they learn that a message failed. Offer to add the meter `CatOutboxTelemetry.SourceName` to their telemetry, or say that `AddCatTelemetry` already adds it, as "Count failed messages" shows, with an alert on the `failed` count and on the gauges `cat.outbox.round.age` and `cat.outbox.pending.age`, and an admin endpoint with `GetFailedAsync`, `GetRetryingAsync` and `RetryFailedAsync`, as "Send a failed message again" shows. Add only what they want, and protect an endpoint like their other admin endpoints.
7. Ask the developer whether some errors of their transport can never pass, such as a message that is too large. Set `IsFinalError` only for those, as "When a message cannot be sent" shows.
8. Add a test that checks that the row exists after the save, as "Tests" shows.
9. Run `dotnet build` and `dotnet test`. Fix what fails.

## Rules
- The outbox gives at least once delivery. The receiver needs the inbox, see `cat-add-inbox`.
- Keep the defaults of `CatOutboxOptions` unless the developer has a reason. Change `OrderScope` or set `MaxAttempts` to `null` only when the developer needs a stricter order, and say what it costs, as "When a message cannot be sent" explains.
- A failed message is not sent again by itself. Somebody must look at it, so the developer needs an alert or a screen.
- Never publish a message and then fail the save, because the message would have gone without the data.
- A service with sagas also calls `AddCatSagasOutbox()` of `Cat.Sagas` when the outbox goes on. Without it the request of a saga is never saved and the saga waits forever. See the chapter "Use the outbox" in the readme of `Cat.Sagas`.
- After an upgrade of `Cat.Outbox`, add a migration or update the table files, as "Upgrade from 1.0.0-rc.2" shows.

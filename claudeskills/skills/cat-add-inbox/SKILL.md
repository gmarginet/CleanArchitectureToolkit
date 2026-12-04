---
name: cat-add-inbox
description: Skip a repeated webhook or bus message with Cat.Inbox, with the store and the cleanup. Use when the developer needs idempotent handling, duplicate messages or webhooks that arrive twice, or says "add an inbox".
---

# Add an inbox

The inbox remembers the messages that were handled, so one that arrives twice runs once.

## Before you start
1. Find the service. It is the folder with the `*.CoreService` project. When the solution holds more than one service, ask which one.
2. Read the chapters "Set up the store", "Skip a repeated webhook", "Skip a repeated bus message", "See the repeats", "Clean the inbox" and "Tests" in the readme of `Cat.Inbox`. The readme is `modules/Cat.Inbox/README.md` when the solution references the module as a project. Otherwise it is `README.md` in `~/.nuget/packages/gmarginet.cat.inbox.abstractions/<version>/`, with the version from `CatVersion` in `Directory.Packages.Cat.props`. The readme is the truth. Follow it when it and this skill disagree.

## Steps
1. Ask what repeats: a webhook from outside, or a bus message. The bus case has its own path through `Cat.EventProcessor`, see `cat-add-message-handler`, and its readme chapter "The inbox".
2. Add the packages and register the store with the call of "Set up the store". The store keeps its rows in the database of the service, in the table `CatInbox`.
3. Add the table. A code first service gets it through a migration. A database first service gets the table file from `dotnet new cat-inbox-table --Database <SqlServer|PostgreSQL>`, run in the folder of the solution. Run `dotnet new list cat-` first. When it shows nothing, stop and show `dotnet new install gmarginet.Cat.Templates`, and run it only when the developer says yes. Say that nothing compares the table with the model of the inbox.
4. For a webhook, wrap the handling as "Skip a repeated webhook" shows, with the id that the sender gives each delivery.
5. Add the cleanup, as "Clean the inbox" shows, so the table does not grow without end. The call alone does nothing until something runs it. Put it in a command handler that takes the time limit, as the demo does, and schedule it with `cat-add-job` or any scheduler the service has. The handler does not save, because the store deletes at once.
6. Tell the developer how they see the repeats. For a webhook, offer to add the meter `CatInboxTelemetry.SourceName` to their telemetry, or say that `AddCatTelemetry` already adds it, as "See the repeats" shows. Name the outcomes to watch: `taken_over` means the claim is shorter than the work, and many `busy` answers mean slow work. For a bus message, point to the counter of `Cat.EventProcessor`. Add only what they want.
7. Add a test that sends the same message twice and checks that the work ran once, as "Tests" shows.
8. Run `dotnet build` and `dotnet test`. Fix what fails.

## Rules
- The inbox claims the row before the work, and the mark of the row and the work commit together. The first save of the work carries the mark, also the save of a command of `ICatCommandProcessor` in a scope of its own, as "The mark follows the work" shows. A handler saves once or in one transaction. A second save logs a warning, and a crash before it skips that work on a repeat.
- A context that only configures itself, inside its own class, needs the line of "The mark follows the work". Check how the service registers its context.
- For a webhook with slow work, pass a `claimDuration` longer than the slowest work, as "Skip a repeated webhook" shows. A copy that comes while the work runs gets `409 Conflict`.
- After an upgrade of `Cat.Inbox`, add a migration or update the table file, as "Upgrade from 1.0.0-rc.2" shows.
- Use the id that the sender gives. Never invent an id on the receiving side, because a repeat would get a new one.

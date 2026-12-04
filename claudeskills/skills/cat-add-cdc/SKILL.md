---
name: cat-add-cdc
description: Map a SQL Server table to a message with change data capture using Cat.Sql.Cdc. Use when the developer wants to publish a message for every change of a table, or capture inserts, updates and deletes from SQL Server, or says "add CDC".
---

# Add change data capture

`Cat.Sql.Cdc` reads the change tables of SQL Server and hands each change to a sink, such as a message on the bus. It works on SQL Server only.

## Before you start
1. Find the service. It is the folder with the `*.CoreService` project. When the solution holds more than one service, ask which one.
2. Check the database. When the service uses PostgreSQL, stop. The module works on SQL Server only, and the readme says to use `Cat.Outbox` there. Offer `cat-add-outbox`.
3. Read the chapters "Enable change data capture", "Register the reader", "Settings", "Map a table to a message", "Send the changes to Cat.Messaging", "Delivery guarantees", "The first start", "A change that keeps failing" and "Health check and telemetry" in the readme of `Cat.Sql.Cdc`. The readme is `modules/Cat.Sql.Cdc/README.md` when the solution references the module as a project. Otherwise it is `README.md` in `~/.nuget/packages/gmarginet.cat.sql.cdc/<version>/`, with the version from `CatVersion` in `Directory.Packages.Cat.props`. The readme is the truth. Follow it when it and this skill disagree.

## Steps
1. Ask which table to capture and which message it becomes. A table without a mapping gives a general change message.
2. Capture needs the SQL Server Agent, or a managed service that runs the capture job. Tell the developer, and tell them that they run `sys.sp_cdc_enable_db` and `sys.sp_cdc_enable_table` once. The module never switches capture on. Write the script and let the developer run it.
3. Add the packages and register the reader with `AddCatSqlCdc`, the table with its capture instance name, and the sink. A feature may call `AddCatSqlCdc` for its own tables. The message sink needs `Cat.Messaging`, see `cat-add-message`. It sends past the outbox on purpose, also when the service has `Cat.Outbox`.
4. Ask whether the receiver checks a policy on the message type. When it does, register the sink with `options.Token = CatCdcMessageToken.System`, and check that the service registers an `ICatTokenProvider` that gives a system token. Without one the host does not start.
5. Run `dotnet new list cat-`. When it shows nothing, stop and show `dotnet new install gmarginet.Cat.Templates`, and run it only when the developer says yes. Then run `dotnet new cat-cdc-mapping -n <Table> -S <Service>`. It writes the typed message, the mapping and a test. Change the properties and the column names to the table, and register the mapping with `AddTable` as "Map a table to a message" shows. A mapped message inherits from the event message base.
6. Fill in the `CatSqlCdc` section of the settings. When the service keeps its connection string in `ConnectionStrings`, set `ConnectionStringName` to its name instead of copying it. Ask whether the table has had capture on for a while. When it has, and the developer does not want the old changes sent, set `StartAt` to `Newest`. The settings are checked at startup.
7. Where the position table comes from. A code first service lets the reader create the schema `catcdc` and its table, so the connection needs the rights to create a schema and to read the change tables. A database first service runs `dotnet new cat-cdcposition-table -S <Service>` in the folder of the solution, so the table is in the SQL project.
8. Add the health check with `AddCatSqlCdcHealthCheck`. A failure is `Degraded` by default, so the service keeps its traffic. Ask whether the host only runs workers and a failure should take it out. Only then ask for `Unhealthy`. Tell the developer to alert on the gauge `cat.sql.cdc.lag` and to add the meter `CatSqlCdcTelemetry.SourceName` to their telemetry, as "Health check and telemetry" shows.
9. The receiver needs the inbox, because delivery is at least once. See `cat-add-inbox`.
10. Run `dotnet build` and `dotnet test`. A real test needs SQL Server with the agent, so say if you did not run one.

## Rules
- The same change always gets the same message id, so a receiver can skip a repeat. Never replace it with a new id.
- Read "Gaps in the change tables" before the developer goes live. A reader that is down longer than the retention loses changes. It also says how to go on after a gap.
- To add a column to a captured table, follow "Change the schema of a captured table". Never disable and enable capture of a table that the reader reads, because that gives a gap.
- Keep `OnPoisonChange` on `Stop` unless the developer accepts lost changes. `Skip` also skips changes while the bus is down for long.
- A table without a mapping sends to the one topic `cat-sql-cdc-change`, shared with every other service. Prefer a mapping to a message of its own.

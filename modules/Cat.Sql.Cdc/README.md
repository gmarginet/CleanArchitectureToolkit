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

# Cat.Sql.Cdc <!-- omit in toc -->  

<!-- region start: Intro-->
Turn SQL Server change data capture into messages.  
A background service reads the change tables you pick, in order, and hands every change to a sink.  
The position is kept in your own database, so a restart carries on where it stopped.  
<!-- region end: Intro-->

## Table of contents <!-- omit in toc -->  
- [NuGet packages](#nuget-packages)
- [Namespaces](#namespaces)
- [Dependencies](#dependencies)
- [Usage](#usage)
  - [Enable change data capture](#enable-change-data-capture)
  - [Register the reader](#register-the-reader)
  - [Settings](#settings)
  - [Map a table to a message](#map-a-table-to-a-message)
  - [Send the changes to Cat.Messaging](#send-the-changes-to-catmessaging)
  - [Write your own sink](#write-your-own-sink)
  - [Delivery guarantees](#delivery-guarantees)
  - [The first start](#the-first-start)
  - [A change that keeps failing](#a-change-that-keeps-failing)
  - [Several instances](#several-instances)
  - [Gaps in the change tables](#gaps-in-the-change-tables)
  - [Change the schema of a captured table](#change-the-schema-of-a-captured-table)
  - [Health check and telemetry](#health-check-and-telemetry)

## NuGet packages
<!-- region start: NuGet-->
[![NuGet Version](https://img.shields.io/nuget/vpre/gmarginet.Cat.Sql.Cdc)](#nuget-packages)

| Package | Role | Targets | Install | Downloads |
|---------|------|---------|---------|-----------|
| [Cat.Sql.Cdc.Abstractions](https://www.nuget.org/packages/gmarginet.Cat.Sql.Cdc.Abstractions/) | Change type and sink contract | netstandard2.0 | `dotnet add package gmarginet.Cat.Sql.Cdc.Abstractions` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Sql.Cdc.Abstractions)](https://www.nuget.org/packages/gmarginet.Cat.Sql.Cdc.Abstractions/) |
| [Cat.Sql.Cdc](https://www.nuget.org/packages/gmarginet.Cat.Sql.Cdc/) | Reader, position store and health check | net10.0, net11.0 | `dotnet add package gmarginet.Cat.Sql.Cdc` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Sql.Cdc)](https://www.nuget.org/packages/gmarginet.Cat.Sql.Cdc/) |
| [Cat.Sql.Cdc.Messaging](https://www.nuget.org/packages/gmarginet.Cat.Sql.Cdc.Messaging/) | Sink that sends changes through Cat.Messaging | net10.0, net11.0 | `dotnet add package gmarginet.Cat.Sql.Cdc.Messaging` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Sql.Cdc.Messaging)](https://www.nuget.org/packages/gmarginet.Cat.Sql.Cdc.Messaging/) |

<!-- region end: NuGet-->

## Namespaces
<!-- region start: Namespaces-->

| Namespace | What it holds |
|-----------|---------------|
| [Cat.Sql.Cdc.Abstractions](namespaces/Cat.Sql.Cdc.Abstractions/index.md) | The change, its operation and the sink that receives it. |
| [Cat.Sql.Cdc](namespaces/Cat.Sql.Cdc/index.md) | The reader service, the settings, the table builder and the health check. |
| [Cat.Sql.Cdc.Messaging](namespaces/Cat.Sql.Cdc.Messaging/index.md) | The sink that publishes changes as event messages, and the default change message. |

<!-- region end: Namespaces-->

## Dependencies
<!-- region start: Dependencies-->

| Module | Why Cat.Sql.Cdc needs it |
|--------|--------------------------|
| [Cat.Messaging](../Cat.Messaging/README.md) | Only `Cat.Sql.Cdc.Messaging` needs it. Its sink sends changes through `ICatDirectMessageSender`. |

<!-- region end: Dependencies-->

## Usage
<!-- region start: Usage-->
Pick the projects you need. The core only knows the `ICatChangeSink` contract, so it works with any sink.  
`Cat.Sql.Cdc.Messaging` is one sink. You can write another.

### Enable change data capture
The module never switches change data capture on. You do that, once per table, with `sys.sp_cdc_enable_table`.  
The capture instance name is `<schema>_<table>` unless you set another one. You pass that name to the reader.

```sql
EXEC sys.sp_cdc_enable_db;

EXEC sys.sp_cdc_enable_table
    @source_schema = N'dbo',
    @source_name   = N'BookPrice',
    @role_name     = NULL,
    @supports_net_changes = 0;
```

Change data capture needs the SQL Server Agent, or a managed service that runs the capture job for you.  
The module works on SQL Server only. PostgreSQL has no change tables. A service on PostgreSQL that owns its data uses the outbox of `Cat.Outbox.EFCore` to hand its messages to the bus.  
More on this in the [Microsoft documentation](https://learn.microsoft.com/en-us/sql/relational-databases/track-changes/about-change-data-capture-sql-server).

### Register the reader
Register the reader, the tables and a sink.

```csharp
builder.Services.AddCatSqlCdc(builder.Configuration, cdc =>
{
    cdc.AddTable("dbo_BookPrice");
});

builder.Services.AddCatSqlCdcMessaging();
```

The reader is a hosted service with one loop per table.  
On the first start it creates the schema `catcdc` and the table `catcdc.Position` in your database when they are missing. The connection needs the rights to do that, and to read the change tables.

A database first service adds the table to its SQL project instead, so the deploy knows it and the service needs no right to create a schema. Run this in the folder of the solution:

```
dotnet new cat-cdcposition-table -S <ServiceName>
```

It writes `Tables/CatCdcPosition.sql` in the SQL project. Nothing compares the file with the table the module creates, so keep them in step by hand. With another `Schema`, change the name `catcdc` in the file.

Call `AddCatSqlCdc` as often as you like, such as once per feature. Every call adds its tables to the same reader.

```csharp
builder.Services.AddCatSqlCdc(builder.Configuration, cdc => cdc.AddTable("dbo_Order"));   // in the orders feature
builder.Services.AddCatSqlCdc(builder.Configuration, cdc => cdc.AddTable("dbo_Invoice")); // in the invoices feature
```

The settings are read on the first call. A capture instance that two calls add stops the host at startup, with the name of the table.

### Settings
The settings come from the section `CatSqlCdc`. They are checked at startup. A value that breaks the reader stops the host with a message that names the setting.

| Setting | Default | What it does |
|---------|---------|--------------|
| `ConnectionString` | none | The database that has change data capture enabled. Required, unless `ConnectionStringName` gives it. |
| `ConnectionStringName` | none | The name of a connection string in `ConnectionStrings`, such as `inventory`. It is used when `ConnectionString` is empty. |
| `Source` | the database name | Where the changes come from, such as the name of the service. It goes into `CatChange.Source`. |
| `StartAt` | `Oldest` | Where a table without a saved position starts. See [The first start](#the-first-start). |
| `PollInterval` | `00:00:01` | How long a loop waits when there was nothing to read. Longer than zero. |
| `BatchSize` | `1000` | The most changes one round reads. From 1 to 100,000. |
| `Schema` | `catcdc` | The schema of the position table. |
| `ClaimLease` | `00:00:30` | How long an instance owns a table before another one may take over. At least twice `PollInterval`. |
| `MaxAttempts` | `10` | How many times a change is tried before it counts as failing for good. At least 1. |
| `RetryDelay` | `00:00:01` | The wait after the first failed try of a change. It doubles with every try. Longer than zero. |
| `MaxRetryDelay` | `00:05:00` | The longest wait between two tries. At least `RetryDelay`. |
| `OnPoisonChange` | `Stop` | What to do with a change that still fails after `MaxAttempts`. See [A change that keeps failing](#a-change-that-keeps-failing). |
| `OnRetentionGap` | `Fail` | What to do when the change tables lost changes you did not read yet. See [Gaps in the change tables](#gaps-in-the-change-tables). |

```json
{
  "CatSqlCdc": {
    "ConnectionString": "Server=...;Database=Bookshop;...",
    "PollInterval": "00:00:02",
    "OnRetentionGap": "Fail"
  }
}
```

A service that keeps its connection string in `ConnectionStrings`, as Aspire does, names it instead:

```json
{
  "ConnectionStrings": { "bookshop": "Server=...;Database=Bookshop;..." },
  "CatSqlCdc": { "ConnectionStringName": "bookshop" }
}
```

The host does not start when neither gives a connection string, and the message names both keys.

### Map a table to a message
Without a mapping the sink gets the `CatChange` itself. `Cat.Sql.Cdc.Messaging` turns it into a `CatCdcChangeMessage` that holds the keys, the old values and the new values as dictionaries.  
Give a table a mapping to get a typed message instead.

```csharp
cdc.AddTable<BookPriceChanged>("dbo_BookPrice", t => t.Map(change => new BookPriceChanged
{
    MessageId = change.MessageId,
    Isbn = (string)change.Keys["Isbn"]!,
    OldPrice = (decimal?)change.Old?["Price"],
    NewPrice = (decimal?)change.New?["Price"]
}));
```

A `CatChange` holds:
- `Table`, `Operation` (`Insert`, `Update` or `Delete`) and `TransactionId`.
- `Source`, the setting `Source` or the name of the database. Two services can both have a table `dbo_Item`, so a receiver tells them apart by the source.
- `TransactionTime`. It uses the current UTC offset of the server, so it can be off by an hour around a daylight saving change.
- `Keys`, `Old` and `New`. An insert has no `Old`, a delete has no `New`.
- `Lsn` and `SequenceValue`, the position of the change in the log.
- `MessageId`, a stable id made from the position and the operation. The same change always gets the same id.

The columns of a change come as the .NET values of SQL Server. A `geography`, `geometry` or `hierarchyid` column comes as its raw bytes, because the module does not reference `Microsoft.SqlServer.Types`. In a message it becomes a base64 string. A receiver turns it back with `SqlGeography.Deserialize`, `SqlGeometry.Deserialize` or `SqlHierarchyId.Read` of `Microsoft.SqlServer.Types`. To leave such a column out, capture the table with `@captured_column_list`.

### Send the changes to Cat.Messaging
`AddCatSqlCdcMessaging` registers a sink that publishes every message as an event with `ICatDirectMessageSender`. Register `Cat.Messaging` too. A mapped message must inherit from `CatEventMessage`.  
The sink gives the message the `MessageId` of the change. A consumer that drops messages with an id it has seen gets exactly-once handling on top of the at-least-once delivery.

The sink sends straight to the transport and never through the outbox, also when `Cat.Outbox` is on in the same service. The change table and the position of the reader already do the work of an outbox: a send that fails is read again, with the same message id. An outbox would store every change a second time, and nothing would save it, because the reader runs outside the unit of work of a handler.

The messages carry no token by default. When a receiver checks a policy on the message type, send them with the token of the system:

```csharp
builder.Services.AddCatSqlCdcMessaging(options => options.Token = CatCdcMessageToken.System);
```

The sink then asks `ICatTokenProvider` for the system token at the moment of each send, so the token is fresh. The host does not start when no `ICatTokenProvider` is registered.

A table without a mapping sends `CatCdcChangeMessage`. Every such table, in every service, sends it to the one topic `cat-sql-cdc-change`. A subscriber gets the changes of all of them and tells them apart by `Source` and `Table`. Map a table to a message of your own to get a topic of its own.

### Write your own sink
Implement `ICatChangeSink` and register it as a singleton instead of `AddCatSqlCdcMessaging`.  
The reader runs one loop per table and calls the same sink from all of them. `SendAsync` runs at the same time for different tables, and one call at a time, in order, within one table. So make the sink thread safe, for example when it keeps a list or a connection.

```csharp
public class ConsoleSink : ICatChangeSink
{
    public Task SendAsync(CatChange change, object message, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"{change.Table} {change.Operation}");
        return Task.CompletedTask;
    }
}

builder.Services.AddSingleton<ICatChangeSink, ConsoleSink>();
```

### Delivery guarantees
The reader keeps its position in `catcdc.Position`, in the same database. It saves the position after each change the sink took.
- Delivery is at least once. A crash between the send and the save sends that one change again.
- Order is kept per table, in the order of the log.
- A failing change never moves the position, unless `OnPoisonChange` is `Skip`. The changes before it are saved, so they are not sent again.

### The first start
The first time a table is read, it has no saved position. `StartAt` says where it starts:
- `Oldest`, the default, starts at the oldest change that is still in the change table, so it sends every change it still has. That can be up to three days of changes with the default retention.
- `Newest` saves the newest change of that moment as the position, so it sends only the changes made after the first start. Use it when you add the module to a table that has had capture on for a while.

`StartAt` only counts for a table without a saved position. A restart or a deploy never skips a change.

### A change that keeps failing
A change fails when its mapping throws, such as a missing key, or when the sink throws, such as when the bus is down. The table stops at that change and tries it again after `RetryDelay`, then after twice that, up to `MaxRetryDelay`. The changes behind it wait.
- Each failed try logs a warning with the message id and the LSN of the change, and the health check reports the table as degraded.
- After `MaxAttempts` tries the log is an error, and the health check reports a failure, see [Health check and telemetry](#health-check-and-telemetry).
- With `OnPoisonChange` set to `Stop`, the default, the table keeps trying the change with the longest wait. It goes on by itself when the bus is back or a fixed mapping is deployed. No change is lost.
- With `OnPoisonChange` set to `Skip`, the reader logs an error, counts it as `skipped` and moves past the change. The change is lost. This also skips changes when the bus is down for longer than the tries take, about 8 minutes with the defaults.

### Several instances
Run as many instances of a service as you like. An instance claims a table with a lease on its row in `catcdc.Position`. Only the owner reads.  
The owner renews its claim with every saved change, and at least every half `ClaimLease`, also while it waits to try a failing change again. So a slow round or a long wait never hands the table to another instance.  
When the owner stops, it frees its tables, so another instance takes over at its next poll, from the last saved change. A rolling deploy does not pause the tables. A change that was sent but not saved when the owner stopped is sent again, with the same message id. When the owner dies, or cannot free a table within 5 seconds, another instance takes over after `ClaimLease`. A reader that lost its claim stops at once, so two instances never write the same position.

### Gaps in the change tables
SQL Server removes old changes with a cleanup job. If the reader was away longer than the retention, the changes it did not read are gone.
- `Fail` stops the loop of that table with a `CatCdcGapException`, and the health check reports a failure. You decide what to do. This is the default.
- `SkipToOldest` logs a warning, jumps to the oldest change that is left and goes on. You lose the changes in between.

To go on after `Fail` stopped a table, pick one:
- Set `OnRetentionGap` to `SkipToOldest` and restart the service. Set it back to `Fail` afterwards.
- Or move the position of the table to the oldest change that is left, and restart the service:

```sql
UPDATE catcdc.[Position]
SET LastLsn = sys.fn_cdc_get_min_lsn(N'dbo_BookPrice'), LastSequenceValue = NULL
WHERE CaptureInstance = N'dbo_BookPrice';
```

Either way the changes in the gap are lost. Find out what they were from the table itself, such as by its last update time, and fix the receivers by hand if needed.

### Change the schema of a captured table
A capture instance keeps the columns it had when you enabled it. A new column is not captured, and disabling and enabling capture again deletes the change table, which gives a gap. Use a second capture instance instead. SQL Server allows two per table.

1. Change the table, such as `ALTER TABLE dbo.BookPrice ADD Discount decimal(5,2) NULL;`.
2. Enable a second capture instance with a new name:

```sql
EXEC sys.sp_cdc_enable_table
    @source_schema    = N'dbo',
    @source_name      = N'BookPrice',
    @role_name        = NULL,
    @capture_instance = N'dbo_BookPrice_v2',
    @supports_net_changes = 0;
```

3. Switch the reader to the new instance with `AddTable("dbo_BookPrice_v2")`, map the new column, and deploy. The new instance has no position, so it starts at its oldest change.
4. When the reader has caught up on the new instance, disable the old one, and delete its row in `catcdc.Position`:

```sql
EXEC sys.sp_cdc_disable_table @source_schema = N'dbo', @source_name = N'BookPrice', @capture_instance = N'dbo_BookPrice';
DELETE FROM catcdc.[Position] WHERE CaptureInstance = N'dbo_BookPrice';
```

A change made while both instances existed can be sent twice, once from each. It gets the same message id both times, because the id is made from the LSN, the sequence value and the operation, not from the capture instance. So the bus or the inbox of the receiver drops the second one. `CatChange.Table` holds the new name, `dbo_BookPrice_v2`, so a receiver that reads `Table` of the default message must know both names.

### Health check and telemetry
Add the health check to see a stopped or failing table.

```csharp
builder.Services.AddHealthChecks().AddCatSqlCdcHealthCheck();
```

- A failure: a table stopped reading after a gap, or a change failed `MaxAttempts` times.
- `Degraded`: the last poll of a table failed. It recovers by itself.

A failure is `Degraded` by default. A problem in the reader then shows in the health report, and the API keeps its traffic. `Degraded` still answers `200`, so a gateway that leaves out an instance that answers `503`, such as the one of `Cat.Api.Gateway` on `/health`, keeps the instance.

Ask for `Unhealthy` when a failure should take the instance out, such as on a host that only runs workers. The check also takes a name, `cat-sql-cdc` by default, and tags:

```csharp
builder.Services.AddHealthChecks().AddCatSqlCdcHealthCheck(
    failureStatus: HealthStatus.Unhealthy,
    tags: ["ready"]);
```

A failed poll stays `Degraded`, whatever you ask for. To alert on a failure with the default, look at the status of the check by its name, and not only at the answer of `/health`.

**Upgrading.** Before `v1.0.0` a failure was always `Unhealthy`. Now it is `Degraded`, so `/health` answers `200` while a table has stopped. Pass `failureStatus: HealthStatus.Unhealthy` to get the old behavior back.

The module publishes metrics on the meter `Cat.Sql.Cdc`. Add `CatSqlCdcTelemetry.SourceName` to your OpenTelemetry setup to collect them. The names are constants on `CatSqlCdcTelemetry`.

| Instrument | Kind | Unit | Tags | What it measures |
|------------|------|------|------|------------------|
| `cat.sql.cdc.changes` | counter | none | `table`, `operation` | The changes handed to the sink. |
| `cat.sql.cdc.errors` | counter | none | `table`, `kind` | The errors. `kind` is `change` for a failed try of a change, `skipped` for a change that was skipped and lost, `gap` for lost changes and `poll` for any other failed round. |
| `cat.sql.cdc.lag` | gauge | `s` | `table` | How far the reader is behind: the age of the oldest change that is not sent yet. Zero when the reader has caught up, so a quiet table does not look late. Only the instance that owns the table reports it. |

Alert on `cat.sql.cdc.lag`, such as when it stays above 5 minutes, to see a table that is slow but does not fail. A table that waits on a failing change shows a growing lag too, and fails the health check after `MaxAttempts`. The lag uses the clock of the service against the commit time from the database, so keep the clocks in sync.
<!-- region end: Usage-->

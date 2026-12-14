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

# Cat.Dapper <!-- omit in toc -->  

<!-- region start: Intro-->
Cat.Dapper gives query and command handlers plain SQL with Dapper underneath. It is the choice for a fast read-only overview, for views and stored procedures, and for a database that already exists with its own tables.

A handler asks a session for the connection, runs a statement and returns a response, the same way the handlers of the other modules do. The session opens the connection on first use and disposes it with the scope.  
<!-- region end: Intro-->

## Table of contents <!-- omit in toc -->  
- [NuGet packages](#nuget-packages)
- [Namespaces](#namespaces)
- [Dependencies](#dependencies)
- [Usage](#usage)
  - [Register the module](#register-the-module)
  - [Write a query handler](#write-a-query-handler)
  - [Keep the SQL in .sql files](#keep-the-sql-in-sql-files)
  - [Write a command handler with a transaction](#write-a-command-handler-with-a-transaction)
  - [Use the outbox and the inbox](#use-the-outbox-and-the-inbox)
  - [Page a result](#page-a-result)
  - [Handle database errors](#handle-database-errors)
  - [Insert, update, delete and merge many rows](#insert-update-delete-and-merge-many-rows)
  - [Keep the SQL safe](#keep-the-sql-safe)
  - [Map columns to a result class](#map-columns-to-a-result-class)
  - [Test the handlers](#test-the-handlers)

## NuGet packages
<!-- region start: NuGet-->
[![NuGet Version](https://img.shields.io/nuget/vpre/gmarginet.Cat.Dapper)](#nuget-packages)

| Package | Role | Targets | Install | Downloads |
|---------|------|---------|---------|-----------|
| [Cat.Dapper.Abstractions](https://www.nuget.org/packages/gmarginet.Cat.Dapper.Abstractions/) | Contracts | netstandard2.0 | `dotnet add package gmarginet.Cat.Dapper.Abstractions` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Dapper.Abstractions)](https://www.nuget.org/packages/gmarginet.Cat.Dapper.Abstractions/) |
| [Cat.Dapper](https://www.nuget.org/packages/gmarginet.Cat.Dapper/) | Implementation | netstandard2.0 | `dotnet add package gmarginet.Cat.Dapper` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Dapper)](https://www.nuget.org/packages/gmarginet.Cat.Dapper/) |
| [Cat.Dapper.EFCore](https://www.nuget.org/packages/gmarginet.Cat.Dapper.EFCore/) | Optional bridge to Entity Framework Core | net10.0, net11.0 | `dotnet add package gmarginet.Cat.Dapper.EFCore` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Dapper.EFCore)](https://www.nuget.org/packages/gmarginet.Cat.Dapper.EFCore/) |
| [Cat.Dapper.MySql](https://www.nuget.org/packages/gmarginet.Cat.Dapper.MySql/) | MySQL support | netstandard2.0 | `dotnet add package gmarginet.Cat.Dapper.MySql` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Dapper.MySql)](https://www.nuget.org/packages/gmarginet.Cat.Dapper.MySql/) |
| [Cat.Dapper.PostgreSQL](https://www.nuget.org/packages/gmarginet.Cat.Dapper.PostgreSQL/) | PostgreSQL support | net10.0, net11.0 | `dotnet add package gmarginet.Cat.Dapper.PostgreSQL` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Dapper.PostgreSQL)](https://www.nuget.org/packages/gmarginet.Cat.Dapper.PostgreSQL/) |
| [Cat.Dapper.SqlFiles](https://www.nuget.org/packages/gmarginet.Cat.Dapper.SqlFiles/) | Optional source generator | netstandard2.0 | `dotnet add package gmarginet.Cat.Dapper.SqlFiles` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Dapper.SqlFiles)](https://www.nuget.org/packages/gmarginet.Cat.Dapper.SqlFiles/) |
| [Cat.Dapper.SqlServer](https://www.nuget.org/packages/gmarginet.Cat.Dapper.SqlServer/) | SQL Server support | netstandard2.0 | `dotnet add package gmarginet.Cat.Dapper.SqlServer` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.Dapper.SqlServer)](https://www.nuget.org/packages/gmarginet.Cat.Dapper.SqlServer/) |

<!-- region end: NuGet-->

## Namespaces
<!-- region start: Namespaces-->

| Namespace | What it holds |
|-----------|---------------|
| [Cat.Dapper.Abstractions](namespaces/Cat.Dapper.Abstractions/index.md) | The factory that creates connections and the session that holds one connection and its transaction. |
| [Cat.Dapper](namespaces/Cat.Dapper/index.md) | The session, the base classes for query and command handlers and the extension methods that run SQL with Dapper. |
| [Cat.Dapper.EFCore](namespaces/Cat.Dapper.EFCore/index.md) | One transaction for the work of a session and the rows of Entity Framework Core, such as those of the outbox and the inbox. |
| [Cat.Dapper.MySql](namespaces/Cat.Dapper.MySql/index.md) | The MySQL connection factory and a paging helper that returns an `ICatPagedList`. |
| [Cat.Dapper.PostgreSQL](namespaces/Cat.Dapper.PostgreSQL/index.md) | The PostgreSQL connection factory, a paging helper that returns an `ICatPagedList` and the bulk operations. |
| [Cat.Dapper.SqlFiles](namespaces/Cat.Dapper.SqlFiles/index.md) | The source generator that turns the `.sql` files next to a handler into constants of that handler. |
| [Cat.Dapper.SqlServer](namespaces/Cat.Dapper.SqlServer/index.md) | The SQL Server connection factory, a paging helper that returns an `ICatPagedList` and the bulk operations. |

<!-- region end: Namespaces-->

## Dependencies
<!-- region start: Dependencies-->

| Module | Why Cat.Dapper needs it |
|--------|-------------------------|
| [Cat.Queries](../Cat.Queries/README.md) | The query handler base class implements the handler interface of `Cat.Queries.Abstractions`. |
| [Cat.Commands](../Cat.Commands/README.md) | The command handler base classes implement the handler interfaces of `Cat.Commands.Abstractions`. |
| [Cat.Responses](../Cat.Responses/README.md) | Handlers return a response, the paging helper returns an `ICatPagedList`, and `ExecuteWithSessionAsync` commits on a succeeded response. |
| [Cat.Db.Errors](../Cat.Db.Errors/README.md) | `Cat.Dapper.SqlServer`, `Cat.Dapper.MySql` and `Cat.Dapper.PostgreSQL` use the error checks of their database, so the handler can tell a unique key violation from a deadlock. |

<!-- region end: Dependencies-->

## Usage
<!-- region start: Usage-->
### Register the module
Register the SQL Server factory with the connection string. This also registers the session, with a scoped lifetime, so every scope gets one connection.

```csharp
using Cat.Dapper.SqlServer.Extensions;

services.AddCatDapperSqlServer(connectionString);
```

Register the handlers the same way as for the other modules, with `AddCatQueriesModule` and `AddCatCommandsModule`. The Dapper module does not scan for handlers.

The core of a service only references the `Abstractions` project and the query and command abstractions. The infrastructure project holds the handlers and references `Cat.Dapper`. The session and the factory live in `Cat.Dapper.Abstractions`, so another module or a service can use them without Dapper.

On MySQL, use `Cat.Dapper.MySql` instead. It has the same helper with the name `AddCatDapperMySql`, and it uses the MySqlConnector driver. It has no bulk operations, so a MySQL developer writes the bulk code themselves.

```csharp
using Cat.Dapper.MySql.Extensions;

services.AddCatDapperMySql(connectionString);
```

On PostgreSQL, use `Cat.Dapper.PostgreSQL`. It has `AddCatDapperPostgreSQL` and uses the Npgsql driver. It targets `net10.0` and `net11.0`, because Npgsql has no `netstandard2.0` build. It has bulk operations, see [Insert, update, delete and merge many rows](#insert-update-delete-and-merge-many-rows). The paging helper uses `LIMIT` and `OFFSET`, the same as on MySQL.

```csharp
using Cat.Dapper.PostgreSQL.Extensions;

services.AddCatDapperPostgreSQL(connectionString);
```

Another database adds its own project next to these. It registers an `ICatDbConnectionFactory` and the neutral `Cat.Dapper` project stays the same. When a service already registers a factory, `AddCatDapperModule` keeps it.

`AddCatDapperSqlServer`, `AddCatDapperMySql` and `AddCatDapperPostgreSQL` never replace a factory. They throw an `InvalidOperationException` when one is already registered. With your own factory, call `AddCatDapperModule`. A setup that swaps the database, such as a test host with a test database, registers its own factory in place of that call.

### Write a query handler
Inherit `CatDapperQueryHandlerBase`. The `Session` property is the session of the scope. Keep the SQL in a constant of the handler class, with a raw string literal.

```csharp
using Cat.Dapper;

public class OrderOverviewQueryHandler : CatDapperQueryHandlerBase<OrderOverviewQuery, IReadOnlyList<OrderOverviewRow>>
{
    private const string Sql = """
        SELECT o.Id, o.Number, o.Total
        FROM Orders o
        WHERE o.UserId = @UserId
        ORDER BY o.Number DESC
        """;

    public OrderOverviewQueryHandler(ICatDbSession session) : base(session)
    {
    }

    public override async Task<ICatResponse<IReadOnlyList<OrderOverviewRow>>> HandleAsync(
        OrderOverviewQuery query, CancellationToken cancellationToken = default)
    {
        var rows = await Session.QueryAsync<OrderOverviewRow>(Sql, new { query.UserId }, cancellationToken);
        return CatResponse.Ok(rows);
    }
}
```

The handler never opens the connection. The extension methods of `CatDbSessionExtensions` do it when they need it.

| Method | Use it for |
|--------|------------|
| `QueryAsync<T>` | Every row of a query. |
| `QueryFirstOrDefaultAsync<T>` | The first row, or nothing. |
| `QuerySingleOrDefaultAsync<T>` | Zero or one row. It throws when there are more. |
| `ExecuteAsync` | An insert, update, delete or stored procedure. It returns the number of changed rows. |
| `ExecuteScalarAsync<T>` | One value, such as a count or a new id. |
| `PrepareAsync` | The open connection and the Dapper command, to call Dapper yourself, for example `QueryMultipleAsync`. |

The query handler returns the result class straight from Dapper. There is no extra mapping step.

Every method takes an optional `timeoutSeconds` argument, for a slow report or a stored procedure. Without it the command has your `SqlMapper.Settings.CommandTimeout` of Dapper, or else the default of the driver, mostly 30 seconds. 0 means no timeout. It comes after the `CancellationToken`, so pass it by name.

```csharp
await Session.ExecuteAsync(ReportSql, new { query.Month }, cancellationToken, timeoutSeconds: 300);
```

### Keep the SQL in .sql files
A constant in the handler class is one place for the SQL. A `.sql` file next to the handler is the other. It gets syntax highlighting and a database tool can open it. A source generator turns each file into a `const string`, so the handler uses it like the constant above. A missing or misspelled file is a compile error.

This is optional. A developer who wants no generated code keeps the SQL in constants and adds nothing.

1. Add the package `gmarginet.Cat.Dapper.SqlFiles` to the project of the handlers. It has no reference to `Cat.Dapper` and no cost at run time.
2. Add one line to the project file, so the generator sees the files:

```xml
<ItemGroup>
    <AdditionalFiles Include="**/*.sql" />
</ItemGroup>
```

3. Make the handler class `partial` and name the file after it, in the same folder:

```csharp
// OrderOverviewQueryHandler.sql sits next to this file
public partial class OrderOverviewQueryHandler : CatDapperQueryHandlerBase<OrderOverviewQuery, IReadOnlyList<OrderOverviewRow>>
{
    public OrderOverviewQueryHandler(ICatDbSession session) : base(session)
    {
    }

    public override async Task<ICatResponse<IReadOnlyList<OrderOverviewRow>>> HandleAsync(
        OrderOverviewQuery query, CancellationToken cancellationToken = default)
    {
        var rows = await Session.QueryAsync<OrderOverviewRow>(Sql, new { query.UserId }, cancellationToken);
        return CatResponse.Ok(rows);
    }
}
```

The rules:
- **Names.** `OrderOverviewQueryHandler.sql` gives the constant `Sql`. A suffix picks another statement: `OrderOverviewQueryHandler.Count.sql` gives `CountSql`.
- **Finding the class.** The generator looks for a class with the name of the file, declared in a source file in the same folder as the `.sql` file. The namespace does not matter. Two files with the same name in different folders each belong to the class of their own folder.
- **Visibility.** The constant is `private`, so only the handler sees its SQL.
- **Opt in.** The package does not pick up `.sql` files by itself, because a global rule would also catch files nobody meant, such as the database scripts of a service. That is why you add the `AdditionalFiles` line. Without it there are no constants, and the handler does not compile where it uses one.

A compile error names the file for each of these failures:

| Id | Failure |
|----|---------|
| `CATSQL001` | No class with the name of the file in the folder of the file. |
| `CATSQL002` | The class is not `partial`. |
| `CATSQL003` | The name of the file is not valid. Use `<Class>.sql` or `<Class>.<Name>.sql`, with valid C# names. |
| `CATSQL004` | The class already has a member with the name of the constant. |

### Write a command handler with a transaction
Inherit `CatDapperCommandHandlerBase`. A command that runs one statement needs no transaction. For more than one statement, start one on the session and commit it yourself. A transaction that is not committed rolls back when the scope ends.

```csharp
public class StockMoveCommandHandler : CatDapperCommandHandlerBase<StockMoveCommand>
{
    public StockMoveCommandHandler(ICatDbSession session) : base(session)
    {
    }

    public override async Task<ICatResponse> HandleAsync(StockMoveCommand command, CancellationToken cancellationToken = default)
    {
        var transaction = await Session.BeginTransactionAsync(cancellationToken: cancellationToken);

        var changed = await Session.ExecuteAsync(ReserveSql, new { command.Isbn, command.Quantity }, cancellationToken);
        if (changed == 0)
        {
            return CatResponse.Conflict(/* your error */);
        }

        await Session.ExecuteAsync(LogSql, new { command.Isbn, command.Quantity }, cancellationToken);
        transaction.Commit();
        return CatResponse.Ok();
    }
}
```

- `Session.Transaction` is the running transaction, or `null`. The extension methods use it for you.
- A second `BeginTransactionAsync` while one runs throws an `InvalidOperationException`.
- After `Commit` or `Rollback` the transaction is gone and a new one can start.

The session is not thread safe. Do not share it between tasks that run at the same time.

### Use the outbox and the inbox
The outbox and the inbox keep their rows in a `DbContext` of Entity Framework Core. A Dapper handler writes through the session. Without help its work is saved apart from those rows.

- **Outbox.** `ICatMessageSender` only adds the message to the context. Nothing saves that context, so the message is never stored and never sent, unless something calls `SaveChangesAsync` on it.
- **Inbox.** The mark of the inbox is saved with that context too, not with the work of the session.

The optional package `gmarginet.Cat.Dapper.EFCore` puts all of it in one transaction. Call `ExecuteWithSessionAsync` on the context that holds the outbox and inbox tables, and do the work inside it.

```csharp
using Cat.Dapper.EFCore;

// In the command handler. The context and the sender are injected next to the session.
public override Task<ICatResponse> HandleAsync(StockReserveCommand command, CancellationToken cancellationToken = default) =>
    _dbContext.ExecuteWithSessionAsync(Session, async token =>
    {
        var changed = await Session.ExecuteAsync(ReserveSql, new { command.Isbn, command.Quantity }, token);
        if (changed == 0)
        {
            return CatResponse.Conflict(/* your error */);
        }

        await _sender.PublishAsync(new StockReserved(command.Isbn), cancellationToken: token);
        return CatResponse.Ok();
    }, cancellationToken);
```

The helper starts a transaction on the context and hands it to the session. After a succeeded response it saves the context and commits, so the work, the message and the mark of the inbox are there together or not at all. A failed response or an exception rolls everything back. Do not call `SaveChangesAsync` or start a transaction yourself.

- **One call for each handler.** The context may not track anything at the call, or the helper throws. Load entities inside the block, or without tracking. After a call that saved something, a second call in the same scope throws.
- **Behind the inbox filter of an endpoint.** The context of the request tracks the claim of the inbox, so send a command from the endpoint and call the helper in its handler, which gets a context of its own.
- **Make the work safe to run twice.** The helper works with the retries of Entity Framework Core, such as `EnableRetryOnFailure`, which the Aspire integration for SQL Server turns on. A retry runs the whole block again. A connection that drops during a commit can also run it twice.
- **A write before the call** is not part of the transaction. The session runs on the connection of the context during the call, and on its own connection again after it.
- **Isolation level.** Pass `isolationLevel` when the default of the database is not enough.
- **A session of your own** works too when it implements `ICatDbTransactionReceiver`. With a context that you manage yourself, `Session.UseTransaction(transaction)` hands over its transaction until you dispose the result. Save the context before you commit, or the mark of the inbox is saved apart from the work.

#### Without the helper <!-- omit in toc -->
MySQL has no outbox or inbox stores, and a service that does not want the extra package can keep the two apart. Use this order:
1. Do the work on the session, and commit its transaction.
2. Send the message, and call `SaveChangesAsync` on the context of the outbox and the inbox.

```csharp
var transaction = await Session.BeginTransactionAsync(cancellationToken: cancellationToken);
await Session.ExecuteAsync(ReserveSql, new { command.Isbn, command.Quantity }, cancellationToken);
transaction.Commit();

// The sender and the context are injected next to the session.
await _sender.PublishAsync(new StockReserved(command.Isbn), cancellationToken: cancellationToken);
await _dbContext.SaveChangesAsync(cancellationToken);
```

- **The work, the message and the mark are not atomic.** A crash after the commit and before the save loses the message, and the inbox does not know the work was done.
- **Make the handler safe to run twice.** After such a crash a retry runs the work again.
- **Never save the context first.** The inbox would mark the work as done before it is committed.

### Page a result
`QueryPagedAsync` is in `Cat.Dapper.SqlServer`, `Cat.Dapper.PostgreSQL` and `Cat.Dapper.MySql`, with the same arguments. MySQL and PostgreSQL page with `LIMIT` and `OFFSET`, SQL Server with `OFFSET` and `FETCH`. A developer who changes the database changes a `using`. A project that uses two of these namespaces needs the namespace of one of them in the call. It returns an `ICatPagedList`, the same shape as the paging helper of `Cat.EFCore.Queries`, and it counts and reads the page in one round trip.

```csharp
using Cat.Dapper.SqlServer;

var page = await Session.QueryPagedAsync<OrderOverviewRow>(
    "SELECT o.Id, o.Number, o.Total FROM Orders o WHERE o.UserId = @UserId",
    "o.Number DESC",
    query.PageNumber,
    query.PageSize,
    new { query.UserId },
    cancellationToken);
```

- Give one `SELECT` statement without its own `ORDER BY`. The helper adds it from the second argument.
- A semicolon or a comment at the end is fine, which a `.sql` file often has. The helper removes them from its own copy of the SQL, and leaves text in quotes alone. A `.sql` constant keeps them.
- Make the order unique, for example end it with the id. Otherwise the pages have no stable order.
- Every column needs its own name, because the helper counts the rows with a derived table.
- The statement may start with `WITH`. The helper puts the named queries in front of the count query and of the page query, so the database runs them twice. `SEARCH` and `CYCLE` of PostgreSQL work too.
- A named query may only read. PostgreSQL allows `INSERT`, `UPDATE`, `DELETE` and `MERGE` there, and the helper throws an `ArgumentException` for them, because the write would run twice. A function that writes is not seen, so do not call one.
- A recursive query on SQL Server stops after 100 levels. The helper has no place for `OPTION (MAXRECURSION n)`, so write the two queries yourself for a deeper tree.
- A slow page takes `timeoutSeconds` too, passed by name.
- A page number past the end gives an empty page with the right total.
- A page number or size below 1 throws an `ArgumentOutOfRangeException`.
- **Limit the page size in the validator of the request.** The helper sets no largest size, so a handler that passes on the page size of a caller can read the whole table. You know the size of your rows, so you own the limit, for example with `InclusiveBetween(1, 100)` of [Cat.Validators](../Cat.Validators/README.md) on the page size of the request.

### Handle database errors
`Cat.Dapper.SqlServer` references `Cat.Db.Errors.SqlServer`, `Cat.Dapper.MySql` references `Cat.Db.Errors.MySql` and `Cat.Dapper.PostgreSQL` references `Cat.Db.Errors.PostgreSQL`, with the same check names. Ask the exception what happened, and do not write error numbers in the handler. See the [module readme of Cat.Db.Errors](../Cat.Db.Errors/README.md) for every check.

```csharp
using Cat.Db.Errors.SqlServer;

try
{
    await Session.ExecuteAsync(InsertSql, new { command.Isbn, command.Title }, cancellationToken);
}
catch (Exception exception) when (exception.IsUniqueViolation())
{
    return CatResponse.Conflict(/* your error */);
}
```

### Insert, update, delete and merge many rows
`Cat.Dapper.SqlServer` and `Cat.Dapper.PostgreSQL` have bulk operations on the session, with the same method names and arguments. They use the connection and the transaction of the session, so they take part in the transaction of a command handler. Change the `using` to change the database. MySQL has none, so write that SQL yourself. The result of a merge, `CatBulkMergeResult`, is in the namespace `Cat.Dapper` and is the same on both databases.

```csharp
using Cat.Dapper.SqlServer;

await Session.BulkInsertAsync(orders, "dbo.Orders", cancellationToken: cancellationToken);
await Session.BulkUpdateAsync(orders, "dbo.Orders", new[] { "Id" }, cancellationToken: cancellationToken);
await Session.BulkDeleteAsync(orders, "dbo.Orders", new[] { "Id" }, cancellationToken: cancellationToken);
await Session.BulkDeleteAsync(ids, "dbo.Orders", "Id", cancellationToken: cancellationToken);
var result = await Session.BulkMergeAsync(orders, "dbo.Orders", new[] { "Id" }, cancellationToken: cancellationToken);
// result.Inserted and result.Updated
```

Each call first reads the columns of the target table, in one extra round trip, and follows what the table says.

- **Rows.** A list of objects of the classes you already use with Dapper. A plain list of values deletes by one key column, and the `IDataReader` overload of insert copies from a reader on another connection. There is no `DataTable` overload.
- **Mapping.** A property belongs to the column that Dapper would read into it. So case does not matter, and `MatchNamesWithUnderscores` and a custom type map count, as in your queries. A property without a setter, such as one of an anonymous type, matches by name and follows `MatchNamesWithUnderscores`. A property that matches no column throws an `ArgumentException`, so a misspelled property fails loudly.
- **Column lists.** A list takes column names or property names. Use it on an insert or an update to leave out a property, such as a total that is no column. A merge has no list for its insert, so it needs a row class without that property.
- **Columns that the database fills.** An identity, a `serial`, a `rowversion` and a computed or generated column are never written. The helpers skip them, also when a list names them or the property has a value. The database numbers the new rows, so to copy rows with their ids, such as between two databases, write your own SQL. To leave out another column, such as one with a default, use a row class without it or a column list.
- **Names.** The table name is a string such as `dbo.Orders`, or `public.Orders` on PostgreSQL. The helpers wrap every name in brackets (double quotes on PostgreSQL) and refuse a name with a bracket or a quote. Use constants, never user input. PostgreSQL treats a quoted table name as case sensitive. The column names come from the table.
- **Insert.** Returns the number of copied rows. It does not return generated values such as an identity. The rows follow the rules of the table, as with a normal insert: constraints are checked and triggers run.
- **Insert on SQL Server.** Uses `SqlBulkCopy` straight into the table, with `CheckConstraints`, `FireTriggers` and `KeepNulls`. A null for a `NOT NULL` column with a default throws, so leave the column out of the list to get the default. An account with `SELECT` and `INSERT` on the table is enough.
- **Update, delete and merge.** The rows go into a temporary table on the connection. One statement joins that table to the target, and the table is dropped afterwards. The update returns the number of updated rows and the delete the number of deleted rows.
- **Update columns.** Give the key columns. Every other property is updated, unless you give a list of columns to update.
- **A `rowversion` as a key.** On SQL Server, add it to the key columns of an update or a delete, and only the rows that did not change since you read them are hit. Compare the returned count with the number of rows.
- **Merge.** Updates the rows that exist and inserts the rest. It never deletes rows that are missing from the list. Use a bulk delete for that. On an identity key the rows that match are updated, and the others are inserted with a number from the database. SQL Server uses one `MERGE` with `HOLDLOCK`.
- **On PostgreSQL.** Insert uses a binary `COPY`, and the rows stream to the server. Update and delete fill a temporary table with `COPY` that has the column types of the target, and then run one `UPDATE ... FROM` or `DELETE ... USING`. The temporary table drops on commit inside a transaction, and the module drops it itself without one.
- **Merge on PostgreSQL.** It is an `INSERT ... ON CONFLICT DO UPDATE`, so the key columns need a unique constraint or a unique index, and the given rows may not hold the same key twice. With a key that the database fills, one statement with `UPDATE` and `INSERT` does the work instead, and the same existing row twice throws an `InvalidOperationException`. On a partitioned table the counts of inserted and updated rows can be off when another transaction writes the same key.
- **Types on PostgreSQL.** A binary `COPY` is strict about types. The .NET type of a property must match the type of the column: `Guid` for `uuid`, `int` for `integer`, `long` for `bigint`, `decimal` for `numeric` and a `DateTime` of kind Utc for `timestamptz`. A `jsonb` column takes a `string` with the JSON. An enum is written as the number of its underlying type, so its column must have that type.
- **Transaction.** The helpers use the transaction of the session when one runs, and none otherwise. Without a transaction, a failure in the middle leaves the batches that were already written.
- **Batches and timeout.** `batchSize` and `timeoutSeconds` are optional arguments. A batch size of 0 sends all rows in one batch. On PostgreSQL a batch is one `COPY`.
- **Nothing to do.** An empty list returns 0 and sends nothing to the database.

### Keep the SQL safe
- Pass every value through the parameters object, and never build the SQL text from user input. Dapper sends the values as parameters.
- The methods take the SQL as a plain `string` and the parameters as an object. The module does not check for string concatenation, so review it yourself.
- The `sql` and `orderBy` arguments of `QueryPagedAsync` go into the SQL text as they are. Use constants for both.
- A list of values works with `WHERE Id IN @Ids` and an array or list in the parameters object.

### Map columns to a result class
The developer handles the mapping. The module has no helpers for it, because Dapper settings are global.

- **Column names.** Use an alias in the SQL when the name differs from the property, such as `o.Number AS OrderNumber`.
- **Result class names.** The module does not enforce a name. The demo uses the suffix `Row`.
- **UTC dates.** Dapper hands out a `DateTime` with the kind `Unspecified`. Write a type handler that sets the kind to `Utc`, or convert in the handler.
- **Static type handlers.** `SqlMapper.AddTypeHandler` changes Dapper for the whole process. Register it once at startup, and know that it affects every service in the same process, such as the tests.

### Test the handlers
The module has unit tests, and integration tests that run the bulk operations and the paging on a real SQL Server, PostgreSQL and MySQL, with the containers of [Cat.IntegrationTesting](../Cat.IntegrationTesting/README.md). Test your own SQL the same way, against a real database.

A handler can still be unit tested in the service that owns it. The core of the service only knows the query and command abstractions, so test the code that sends them with the fakes of `Cat.UnitTesting`.

Test a handler that calls `ExecuteWithSessionAsync` against a real database too. A substitute for `ICatDbSession` alone makes the helper throw, because it has to implement `ICatDbTransactionReceiver` as well. The in-memory provider of Entity Framework Core [throws on a transaction](https://learn.microsoft.com/ef/core/testing/testing-without-the-database#transactions) by default.
<!-- region end: Usage-->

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

# Cat.EFCore <!-- omit in toc -->  

<!-- region start: Intro-->
Set up Entity Framework Core entities the same way every time.  
Inherit from a base class, call one extension method in `OnModelCreating`, and get a time ordered Guid key, an identity sequence column, and optional temporal tables on SQL Server.  
<!-- region end: Intro-->

## Table of contents <!-- omit in toc -->  
- [NuGet packages](#nuget-packages)
- [Namespaces](#namespaces)
- [Dependencies](#dependencies)
- [Usage](#usage)

## NuGet packages
<!-- region start: NuGet-->
[![NuGet Version](https://img.shields.io/nuget/vpre/gmarginet.Cat.EFCore.Entities)](#nuget-packages)

| Package | Role | Targets | Install | Downloads |
|---------|------|---------|---------|-----------|
| [Cat.EFCore.Entities](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Entities/) | Common type of the entities and the base class of reference entities | netstandard2.0 | `dotnet add package gmarginet.Cat.EFCore.Entities` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.EFCore.Entities)](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Entities/) |
| [Cat.EFCore.Extensions](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Extensions/) | Provider neutral base of the model builder extensions | net10.0, net11.0 | `dotnet add package gmarginet.Cat.EFCore.Extensions` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.EFCore.Extensions)](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Extensions/) |
| [Cat.EFCore.Entities.SqlServer](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Entities.SqlServer/) | SQL Server entity base classes for regular and temporal tables | netstandard2.0, net11.0 | `dotnet add package gmarginet.Cat.EFCore.Entities.SqlServer` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.EFCore.Entities.SqlServer)](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Entities.SqlServer/) |
| [Cat.EFCore.Entities.PostgreSQL](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Entities.PostgreSQL/) | PostgreSQL entity base class | netstandard2.0, net11.0 | `dotnet add package gmarginet.Cat.EFCore.Entities.PostgreSQL` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.EFCore.Entities.PostgreSQL)](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Entities.PostgreSQL/) |
| [Cat.EFCore.Extensions.SqlServer](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Extensions.SqlServer/) | SQL Server model builder extensions, with temporal tables | net10.0, net11.0 | `dotnet add package gmarginet.Cat.EFCore.Extensions.SqlServer` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.EFCore.Extensions.SqlServer)](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Extensions.SqlServer/) |
| [Cat.EFCore.Extensions.PostgreSQL](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Extensions.PostgreSQL/) | PostgreSQL model builder extensions | net10.0, net11.0 | `dotnet add package gmarginet.Cat.EFCore.Extensions.PostgreSQL` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.EFCore.Extensions.PostgreSQL)](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Extensions.PostgreSQL/) |
| [Cat.EFCore.Queries](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Queries/) | Base query handler and paging | net10.0, net11.0 | `dotnet add package gmarginet.Cat.EFCore.Queries` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.EFCore.Queries)](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Queries/) |
| [Cat.EFCore.Commands](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Commands/) | Base command handlers | net10.0, net11.0 | `dotnet add package gmarginet.Cat.EFCore.Commands` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.EFCore.Commands)](https://www.nuget.org/packages/gmarginet.Cat.EFCore.Commands/) |

<!-- region end: NuGet-->

## Namespaces
<!-- region start: Namespaces-->

| Namespace | What it holds |
|-----------|---------------|
| [Cat.EFCore.Entities](namespaces/Cat.EFCore.Entities/index.md) | The common type of the entities and the base class of reference entities. |
| [Cat.EFCore.Extensions](namespaces/Cat.EFCore.Extensions/index.md) | The part of the table setup that every database shares. It references no provider package. |
| [Cat.EFCore.Entities.SqlServer](namespaces/Cat.EFCore.Entities.SqlServer/index.md) | The entity base classes for regular and temporal tables on SQL Server. |
| [Cat.EFCore.Entities.PostgreSQL](namespaces/Cat.EFCore.Entities.PostgreSQL/index.md) | The entity base class for PostgreSQL tables. |
| [Cat.EFCore.Extensions.SqlServer](namespaces/Cat.EFCore.Extensions.SqlServer/index.md) | Model builder extensions that configure the base classes on SQL Server, including temporal tables. |
| [Cat.EFCore.Extensions.PostgreSQL](namespaces/Cat.EFCore.Extensions.PostgreSQL/index.md) | Model builder extensions that configure the base classes on PostgreSQL. |
| [Cat.EFCore.Queries](namespaces/Cat.EFCore.Queries/index.md) | The base class for query handlers that read with EF Core, and a paging extension. |
| [Cat.EFCore.Commands](namespaces/Cat.EFCore.Commands/index.md) | The base classes for command handlers that change data with EF Core. |

<!-- region end: Namespaces-->

## Dependencies
<!-- region start: Dependencies-->

| Module | Why Cat.EFCore needs it |
|--------|-------------------------|
| [Cat.Queries](../Cat.Queries/README.md) | `Cat.EFCore.Queries` implements `ICatQueryHandler` in its base class. |
| [Cat.Commands](../Cat.Commands/README.md) | `Cat.EFCore.Commands` implements `ICatCommandHandler` in its base classes. |
| [Cat.Responses](../Cat.Responses/README.md) | `Cat.EFCore.Queries` returns an `ICatPagedList` from the paging extension. |

Every project references only what it needs, so you pick the projects you use. `Cat.EFCore.Entities` targets `netstandard2.0`. `Cat.EFCore.Entities.SqlServer` and `Cat.EFCore.Entities.PostgreSQL` target `netstandard2.0` and `net11.0`. None of the three has a reference to EF Core. The two database projects reference the [SequentialGuid](https://www.nuget.org/packages/SequentialGuid/) package, which creates the time ordered Guid of `CatEntityBase.Id`. The other projects target `net10.0` and `net11.0`, and use EF Core 10 on `net10.0` and EF Core 11 on `net11.0`.  
<!-- region end: Dependencies-->

## Usage
<!-- region start: Usage-->
Inherit your entities from the base class of your database. On SQL Server that is `CatSqlServerEntityBase`, or `CatTemporalEntityBase` for a temporal table. On PostgreSQL it is `CatPostgreSqlEntityBase`.

```csharp
public class Todo : CatSqlServerEntityBase
{
    public string Title { get; set; } = string.Empty;
    public Guid TodoOwnerId { get; set; }
}

public class TodoHistoryItem : CatTemporalEntityBase
{
    public string Title { get; set; } = string.Empty;
}

// The table belongs to another service that shares the database.
public class TodoOwner : CatReferenceEntityBase
{
    public string Name { get; set; } = string.Empty;
}
```

Configure them in `OnModelCreating`.

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.ConfigureCatEntity<Todo>("Todo", "todo");
    modelBuilder.ConfigureCatTemporalEntity<TodoHistoryItem>("TodoHistoryItem", "todo");
    modelBuilder.ConfigureCatReferenceEntity<TodoOwner>("TodoOwner", "identity");

    // A foreign key without a navigation, see the chapter about reference entities.
    modelBuilder.Entity<Todo>()
        .HasOne<TodoOwner>()
        .WithMany()
        .HasForeignKey(t => t.TodoOwnerId);
}
```

What you get:
- `CatSqlServerEntityBase`: a non-clustered Guid primary key on `Id`, and an identity column `SequenceId` with a unique clustered index.
- `CatTemporalEntityBase`: the same as above, in a [temporal table](https://learn.microsoft.com/en-us/sql/relational-databases/tables/temporal/overview?view=sql-server-ver17) with a history table.
- `CatPostgreSqlEntityBase`: a Guid primary key on `Id`, and an identity column `SequenceId` with a unique index.
- `CatReferenceEntityBase`: the primary key on `Id` (non-clustered on SQL Server), and the table is excluded from migrations.

`ConfigureCatEntity`, `ConfigureCatReferenceEntity` and `ConfigureCatTemporalEntity` live in `Cat.EFCore.Extensions.SqlServer`, because the keys, the identity column and the clustered index are SQL Server calls. Reference that project and add `using Cat.EFCore.Extensions.SqlServer;`. The namespaces have the same names as the projects. The SQL Server base classes live in `Cat.EFCore.Entities.SqlServer`.

`CatEntityBase` is the common type of these base classes. Use it where your code works with the entities of any database, such as in a generic constraint. You can't derive from it. `ConfigureCatEntity` of SQL Server only takes a SQL Server entity, and the one of PostgreSQL only a PostgreSQL entity, so one entity class serves one database.

`Cat.EFCore.Extensions` holds the shared part of the setup and references no provider package. A project of one database never pulls in the package of another.

### The id of an entity
The base class gives `Id` a value when you create the entity, so you can read it before the save. Each database sorts a Guid in its own way, and each base class follows the order of its database. New ids therefore land at the end of the index, not at random places.

- **SQL Server** sorts a `uniqueidentifier` on its last six bytes first ([compare GUID values](https://learn.microsoft.com/sql/connect/ado-net/sql/compare-guid-uniqueidentifier-values)). `CatSqlServerEntityBase` puts the time there. Such an id does not read as a UUID version 7 in its text form.
- **PostgreSQL** sorts a `uuid` from its first byte. `CatPostgreSqlEntityBase` uses a UUID version 7, which starts with the time.

An `Id` that is `Guid.Empty` still gets a value of the same kind when you add the entity.

### The order of `SequenceId`
Separate saves give `SequenceId` in the order of the saves. On SQL Server, entities added in one `SaveChanges` get their numbers in no useful order. EF Core sorts the rows of a batch by their key in the order of .NET, and the SQL Server id is not in that order. PostgreSQL is not affected.

When the order of such entities matters, such as the lines of an order, keep a property of your own:

```csharp
order.Lines.Add(new OrderLine { LineNumber = 1, Product = "A" });
order.Lines.Add(new OrderLine { LineNumber = 2, Product = "B" });
```

EF Core never generates `Id` as a database key, so a filled `Id` does not tell it that a row exists. A new child that you add to a collection or a navigation of a loaded entity is inserted. What to keep in mind:
- Add a new entity with `Add`. `Attach` on a graph with a new child saves nothing, and `Update` on a new entity throws.
- An existing entity that you read without tracking and put on a navigation of a tracked entity counts as new. The save then fails on its key. Set the foreign key instead, or attach the entity first.

### The schema
The methods without a schema parameter use the schema of the entity, then the default schema of the model, and then `dbo` on SQL Server or `public` on PostgreSQL. Call `HasDefaultSchema` before the Cat methods. A call after them leaves the table in `dbo` or `public`.

`ConfigureCatReferenceEntity` does not follow the default schema, because the table belongs to someone else. Pass its schema.

### Use PostgreSQL
`Cat.EFCore.Extensions.PostgreSQL` has the same method names as the SQL Server project, `ConfigureCatEntity` and `ConfigureCatReferenceEntity`, in the namespace `Cat.EFCore.Extensions.PostgreSQL`. Reference that project instead and change the `using`. Derive your entities from `CatPostgreSqlEntityBase` of `Cat.EFCore.Entities.PostgreSQL`. It uses the Npgsql provider and targets `net10.0` and `net11.0`.

The model has the same keys as on SQL Server. The differences:
- **No clustered index.** PostgreSQL stores a table as a heap, so the keys and the index on `SequenceId` have no clustered part.
- **The sequence column.** `SequenceId` is a `bigint` that is `GENERATED ALWAYS AS IDENTITY`. The database fills it, and an insert that gives a value fails. EF Core never writes it after the first save.
- **The schema.** The default schema is `public` and not `dbo`.
- **Temporal tables.** PostgreSQL has none, so there is no PostgreSQL version of `ConfigureCatTemporalEntity`.
- **The Guid** is stored as the native `uuid` type.

### Find an entity by id or sequence number
`FindByIdAsync` and `FindBySequenceIdAsync` are extension methods on `DbSet<TEntity>` in `Cat.EFCore.Extensions`. They work on every database. They read the primary key from the model. When the column you ask for is the key, they call `Find`. Otherwise they look in the change tracker first, and then query the database. Like `Find`, both return a tracked entity also when it is marked as deleted.

```csharp
using Cat.EFCore.Extensions;

var todo = await context.Todos.FindByIdAsync(id, cancellationToken);
var other = await context.Todos.FindBySequenceIdAsync(42, cancellationToken);
```

Use them instead of the built-in `Find`. An extension method cannot be called `Find`, because the built-in instance method wins, and `Find(guid)` is wrong on a model where the Guid is not the key.

### What are temporal tables
A temporal table is a SQL Server feature. It keeps the full history of your data, not only the current rows.

- SQL Server stores the current rows in the table itself.
- Every update or delete moves the old row to a history table.
- `ConfigureCatTemporalEntity` puts the history table in the schema `<schema>_history`, with the name of the table. `sales.Item` gets `sales_history.Item`, and `dbo.Item` gets `dbo_history.Item`. Pick another name with `e.ToTable(t => t.IsTemporal(tt => tt.UseHistoryTable("Name", "Schema")))` in the build action.
- Two period columns, `ValidFrom` and `ValidUntil`, say when a row version was valid. On `net11.0`, `CatTemporalEntityBase` has them as properties, so you can read them in a query. EF Core 10 only accepts a period column as a shadow property, so on `net10.0` the class has no such properties, and you read them in a query with `EF.Property<DateTime>(entity, "ValidFrom")`. `EF.Property` works only inside a query. EF Core and SQL Server set the values, so never set them yourself.
- **The period columns are in UTC.** SQL Server stores `ValidFrom` and `ValidUntil` in UTC, and they come back with `Kind` `Unspecified`, so `ToLocalTime()` on them gives a wrong result. Convert with `DateTime.SpecifyKind(value, DateTimeKind.Utc)` first, and then to the zone you show.
- You can query the data as it was at any point in time. A temporal query such as `TemporalAsOf` takes a time in UTC, so pass `DateTime.UtcNow` or a time you converted to UTC, never a local time. A local time is off by the offset of your zone.

  ```csharp
  var asOfYesterday = await context.Gadgets
      .TemporalAsOf(DateTime.UtcNow.AddDays(-1))
      .ToListAsync(cancellationToken);

  // On net10.0 the period columns are shadow properties. Read one in a query,
  var validFrom = await context.Gadgets
      .Where(g => g.Id == id)
      .Select(g => EF.Property<DateTime>(g, "ValidFrom"))
      .SingleAsync(cancellationToken);

  // or from a tracked entity.
  var tracked = context.Entry(gadget).Property<DateTime>("ValidFrom").CurrentValue;
  ```
- Only SQL Server supports them. Read the [overview of temporal tables](https://learn.microsoft.com/en-us/sql/relational-databases/tables/temporal/overview?view=sql-server-ver17) for the details.

### When to use `CatReferenceEntityBase`
Sharing tables between services is not a good practice. Microsoft advises that each service owns its data, and that other services reach it through an API or messaging ([data considerations for microservices](https://learn.microsoft.com/azure/architecture/microservices/design/data-considerations)). CAT offers reference entities for projects that want a shared database anyway.

A reference entity is only there to configure a database foreign key to a table you do not own.

- Several services share one database. Each service owns some of the tables.
- You map the table of another service in your own `DbContext` with `CatReferenceEntityBase`. Migrations never touch it, so the owner keeps control of the schema.
- Configure the key with `HasOne<TodoOwner>().WithMany().HasForeignKey(t => t.TodoOwnerId)`, and give your entity no navigation to the reference entity. A navigation lets EF Core write to a table you do not own.
- A reference entity never gets an id from EF Core, and EF Core never inserts one. When you add a navigation anyway and put a new object on it, the save throws an `InvalidOperationException` and writes nothing to the table of the owner. The same happens with a reference entity that you read without tracking and put on a navigation.
- To insert a row into the table of the owner on purpose, such as a test seed, use SQL.
- Only the owner changes the data.

Do not use it for your own tables. Use the base class of your database for those, even when the data is a short list of fixed values.

### Query handlers
Inherit from `CatEfQueryHandlerBase` and write only what is special about the query.

```csharp
public class BookGetQueryHandler(CatalogDbContext dbContext)
    : CatEfQueryHandlerBase<CatalogDbContext, BookGetQuery, Book>(dbContext)
{
    public override async Task<ICatResponse<Book>> HandleAsync(BookGetQuery query, CancellationToken cancellationToken = default)
    {
        var book = await Set<Book>()
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == query.BookId, cancellationToken);

        return book is null ? CatResponse.NotFound<Book>(/* your error */) : CatResponse.Ok(book);
    }
}
```

- The context type is any `DbContext`, so a scaffolded context of a database first service works.
- `Set<TEntity>()` does not track the entities. Override `TrackChanges` in a handler that needs tracking. The property decides it, whatever the context does by default.
- `ToPagedListAsync(pageNumber, pageSize)` on an `IQueryable` returns an `ICatPagedList`. Sort the query first. Sorting and filtering stay in your handler.
- **Limit the page size in the validator of the request.** `ToPagedListAsync` only refuses a page size below 1. A handler that passes on the page size of a caller reads the whole table for a huge one. You know the size of your rows, so you own the limit, for example with `InclusiveBetween(1, 100)` of [Cat.Validators](../Cat.Validators/README.md) on the page size of the request.

### Command handlers
Inherit from `CatEfCommandHandlerBase`. Use the version with a third type parameter when the command returns a result.

```csharp
public class BookSaveCommandHandler(CatalogDbContext dbContext)
    : CatEfCommandHandlerBase<CatalogDbContext, BookSaveCommand>(dbContext)
{
    public override async Task<ICatResponse> HandleAsync(BookSaveCommand command, CancellationToken cancellationToken = default)
    {
        DbContext.Books.Add(command.Book);
        await DbContext.SaveChangesAsync(cancellationToken);
        return CatResponse.Ok();
    }
}
```

- The base class only gives you `DbContext`. You decide when to start a transaction and when to call `SaveChanges`.
- `SaveChanges` is one transaction by itself. You only need your own transaction when you mix it with raw SQL or call it more than once.
- **A transaction with retries.** With retries on, EF Core throws an `InvalidOperationException` when you call `BeginTransactionAsync` outside an execution strategy ([Connection resiliency](https://learn.microsoft.com/ef/core/miscellaneous/connection-resiliency)). You can have retries on without turning them on yourself: `UseAzureSql` and `UseAzureSynapse` turn them on, and `ConfigureSqlEngine(c => c.EnableRetryOnFailureByDefault())` can do it from code you do not control. The Aspire client integration for SQL Server (`AddSqlServerDbContext`) retries 6 times by default, and `MaxRetryCount` of 0 turns that off ([the Aspire docs](https://aspire.dev/integrations/databases/efcore/sql-server/sql-server-connect/)). The Aspire integration for PostgreSQL has a `DisableRetry` setting, and its page does not state the default, so check it on your version. Wrap the transaction in the strategy:

  ```csharp
  var strategy = DbContext.Database.CreateExecutionStrategy();
  return await strategy.ExecuteAsync(async () =>
  {
      await using var transaction = await DbContext.Database.BeginTransactionAsync(cancellationToken);
      // ... the work and the calls to SaveChangesAsync
      await transaction.CommitAsync(cancellationToken);
      return CatResponse.Ok();
  });
  ```

  The whole block runs again on a retry, so a mail or an HTTP call does not belong inside it.
- You map database errors to responses yourself. `Cat.Db.Errors.SqlServer` has helpers such as `IsUniqueViolation`.
- Every command runs in its own scope with its own `DbContext`, so two commands never share a transaction.

### Database first
The table templates `cat-table` and `cat-service` write tables with the columns and indexes that the Cat model expects, also the unique index on `SequenceId`.

The database first variant of `cat-service` also brings the scaffold template `CodeTemplates/EFCore/EntityType.t4` for your database, in `ServiceName.Infrastructure`. EF Core uses it by itself when you run `dotnet ef dbcontext scaffold`.

- A table with a `uniqueidentifier` or `uuid` key `Id` and a `bigint` column `SequenceId` becomes a class that derives from `CatSqlServerEntityBase` or `CatPostgreSqlEntityBase`. The class has no `Id` and no `SequenceId` of its own, so a new entity gets its id in the constructor and `FindByIdAsync` works as in code first.
- Any other table is scaffolded as EF Core does by default.
- On SQL Server a temporal table with those columns derives from `CatTemporalEntityBase`. The class has no `ValidFrom` and `ValidUntil` either, and the scaffolded context keeps them as period columns. It works on `net10.0` and on `net11.0`. PostgreSQL has no temporal tables.
- The template is the default template of EF Core with two small changes. Compare it with the default of a new EF Core version when you update.

### Upgrade to a base class per database
This version has breaking changes.

- **Change the base class of every entity.** `CatEntityBase` is now abstract and you can't derive from it. Use `CatSqlServerEntityBase` of `Cat.EFCore.Entities.SqlServer`, or `CatPostgreSqlEntityBase` of the new package `Cat.EFCore.Entities.PostgreSQL`. `CatTemporalEntityBase` needs no change. The compiler shows every place. The base class needs no migration.
- **New SQL Server ids look different.** They are in the order of SQL Server and do not read as a UUID version 7. Existing rows keep their ids.
- **`SequenceId` has no useful order inside one save on SQL Server.** Entities added in one `SaveChanges` got their numbers in the order of the `Add` calls before. Now the order is the .NET order of their ids. Code that sorts such entities on `SequenceId` gets another order with no error. Keep a property of your own for the order.
- **`SequenceId` is a `long`.** An `int` identity stops taking inserts after 2,147,483,647 values, and rolled back inserts use values too. Code that puts `SequenceId` in an `int`, or passes an `int` variable to `FindBySequenceIdAsync`, no longer compiles. Change the column to `bigint`. In a migration, `AlterColumn<long>` does it. The table templates write a `bigint` column. On SQL Server it costs 4 bytes more per row, and 4 bytes more per row in every other index, because each one carries the clustered key. Row or page compression takes that cost away.
- **`Id` is never generated as a database key.** A new child of a loaded entity is now inserted. An existing entity that you read without tracking and put on a navigation of a tracked entity was updated before, and now fails on its key. This needs no migration.
- **Reference entities refuse an id on insert.** A new object on a navigation now fails the save with an `InvalidOperationException`, instead of overwriting a row of the owner or inserting an unknown one.
- **The history table moves.** Every temporal table moves its history table from the schema `History` to `<schema>_history`. Add a migration. It moves the table with a statement such as `ALTER SCHEMA dbo_history TRANSFER History.Item`, and a test on SQL Server shows that the history rows stay. To keep the old place, name it with `UseHistoryTable`.
- **The default schema counts.** When you call `HasDefaultSchema` before the Cat methods and have an entity without a `DbSet`, your next migration moves that table to the default schema.
- **`TrackChanges` set to `true` now tracks** on a context that does not track by default.
- **The lookups return a deleted entity** that is still tracked, as `Find` does.
- **An unknown entity type** now throws an `InvalidOperationException` that names the type.
- **PostgreSQL database first.** When you made a table from a template, add the index by hand: `CREATE UNIQUE INDEX IF NOT EXISTS "IX_<Table>_SequenceId" ON "<Table>" ("SequenceId");`.
- **Package references.** `Cat.EFCore.Entities` and `Cat.EFCore.Extensions` no longer bring `Scrutor`, and `Cat.EFCore.Entities` no longer brings `Microsoft.Extensions.DependencyInjection.Abstractions` or `SequentialGuid`. When your own code used one only through these packages, add the reference.
<!-- region end: Usage-->

<!-- region start: Header-->
<!-- Header template: @.claude\skills\cat-internal-create-header\header.template.md, RootPath: .. -->
<link href="../resources/styles/style.css" rel="stylesheet" />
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
            <img src='../resources/logo/CatLogo.svg' alt='' width='200' style='padding: 15px; float: right; background: #121314; border-radius: 10px'/>
        </td>
    </tr>
    <tr>
        <td colspan='6' markdown='1' style='padding-left: 0; padding-right: 0; padding-top: 15px; padding-bottom: 0; border: none; border-top: 1px dashed #494949; border-bottom: 1px dashed #494949;'>

&#124;&nbsp;&nbsp;&nbsp;[HOME](../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>
<!-- region end: Header-->

<!-- region start: TemplateSkill-->
<!-- Use the cat-internal-create-plan skill to update this plan.-->
<!-- region end: TemplateSkill-->

# Plans for `Cat.EFCore` <!-- omit in toc -->  

<!-- region start: FirstStableVersion-->
**First stable version:** reached
<!-- region end: FirstStableVersion-->

## Table of contents <!-- omit in toc -->  
<!-- region start: Phases-->
<!-- no toc -->
- [Phase 1](#phase-1)
- [Phase 2](#phase-2)
<!-- region end: Phases-->

<!-- region start: Phase 1-->
## Phase 1

**Kind:** fix

### Description
<!-- region start: PhaseDescription-->
Review of 2026-12-04 by the cat-internal-review-module skill.

#### Findings
- **A new entity that EF Core finds through a tracked entity is treated as one that exists.** `CatEntityBase` fills `Id` when the object is created, and neither `ConfigureCatEntity` turns off key generation, so EF Core reads a filled `Id` as a saved row. A new child added to the collection or the reference navigation of a loaded entity gets the state `Modified`, and `SaveChanges` throws a `DbUpdateConcurrencyException`. `Update` on a new entity throws the same. `Attach` on a graph with a new child saves nothing and gives no error. `CatEntityBase.cs:16`, `ModelBuilderExtensions.cs:22` of `Cat.EFCore.Extensions.SqlServer` and `:22` of `Cat.EFCore.Extensions.PostgreSQL`. No unit test and no integration test adds a child to a loaded entity. Confirmed by a run of a throwaway program outside the repository on a SQL Server 2022 container. The demo has the same shape in `BookSaveCommandHandler.cs:45`. Saving a new book without a price, which is allowed, and then saving it again with a price should fail. The demo itself was not run.
- **A reference entity object can overwrite the row of its owner.** A developer sets `ticket.Status = new Status { Id = statusId }` on a loaded entity to point at a row of another service. EF Core treats the new object as a changed row and updates every column. The table of the owner then holds the empty values of that object. `SaveChanges` succeeds. The module readme says to treat the entity as read-only, and excluding the table from migrations does not stop writes. `ModelBuilderExtensions.cs:113` to `:130` of `Cat.EFCore.Extensions.SqlServer` and `:111` to `:127` of `Cat.EFCore.Extensions.PostgreSQL`, module readme line 180. Confirmed by a run.
- **`TrackChanges` set to `true` does nothing on a context that does not track by default.** `Set<TEntity>()` then returns the plain set, which follows the context. A handler changes an entity, saves, and no row is written, with no error. The XML doc says the entities are tracked. The query handlers of the `cat-query` and `cat-service` templates also call `AsNoTracking()` after `Set<TEntity>()`, so an override has no effect there either. `CatEfQueryHandlerBase[TDbContext,TQuery,TQueryResult].cs:34` to `:49`, `ItemNameQueryHandler.cs:18`, `ExampleGetQueryHandler.cs:18`. Confirmed by a run.
- **On SQL Server the index on `Id` does not fill at the end.** SQL Server sorts a `uniqueidentifier` by its last six bytes first, and a UUID version 7 has its time in the first six. In a run with 20000 rows, the primary key index was 99 percent fragmented with `GuidV7.NewGuid()`, 98 percent with a random `Guid.NewGuid()` and 1 percent with `GuidV7.NewSqlGuid()` of the same package. The table itself stays in order, because it is clustered on `SequenceId`. The XML doc and the module readme promise the opposite. The unit test checks the order of the text form, which is not the order of SQL Server. PostgreSQL sorts the value in the order of its time. `CatEntityBase.cs:13` to `:16`, module readme line 129, `DbSetLookupTests.cs:105`. Confirmed by a run and by [Microsoft Learn](https://learn.microsoft.com/sql/connect/ado-net/sql/compare-guid-uniqueidentifier-values).
- **`HasDefaultSchema` is ignored when it comes after the Cat call.** `ConfigureCatEntity` writes `dbo` or `public` into the model as an explicit schema when the model has none yet. Plain EF Core applies a default schema in any order. A developer who calls `HasDefaultSchema` at the end of `OnModelCreating`, or for an entity without a `DbSet`, gets the table in `dbo` with no error. In a shared database it can then land next to the tables of another service. `ModelBuilderExtensions.cs:59` and `:81` of `Cat.EFCore.Extensions.SqlServer`, `:57` and `:79` of `Cat.EFCore.Extensions.PostgreSQL`, `TemporalModelBuilderExtensions.cs:27` and `:49`. Confirmed by a run on the SQL Server model. The PostgreSQL code is the same.
- **The PostgreSQL table scripts of the templates have no unique index on `SequenceId`.** Code first creates it, and the SQL Server table files have it. A database first service on PostgreSQL gets no index and no uniqueness, so `FindBySequenceIdAsync` and every lookup by sequence number reads the whole table. `items/table/ServiceName.Database/Scripts/ItemName.sql` and `service/ServiceName.Database/Scripts/ExampleItem.sql` in `templates/Cat.Templates/content/`. Confirmed in the files.
- **Two temporal tables with the same name cannot live in one database.** The history table is always `History.<TableName>`, without the schema. With `sales.Item` and `stock.Item`, in one service or in two services that share a database, creating the second one fails with "History table is already in use". The module readme and the XML docs do not warn and do not show how to pick another name. `TemporalModelBuilderExtensions.cs:74`, module readme line 130. Confirmed by a run.
- **The readme says two commands never share a transaction.** `ProcessInCurrentScopeAsync` of `Cat.Commands` runs the handler in the scope of the caller, with the same `DbContext`. A `SaveChanges` in that handler also saves what the caller tracked, and a transaction of the caller covers both. The demo uses it, and the `Cat.Inbox` readme tells a developer to use it. A `BeginTransactionAsync` in such a handler throws when the caller already has a transaction open. Module readme line 225, `CatCommandProcessor.cs:53` to `:62` of `Cat.Commands`, `Cat.Inbox` readme line 133. Confirmed in the code. The throw of the nested transaction is EF Core behavior and was not run.
- **Two projects reference packages they do not use.** `Cat.EFCore.Entities` references `Scrutor` and `Microsoft.Extensions.DependencyInjection.Abstractions`, and `Cat.EFCore.Extensions` references `Scrutor`. Every `DataModels` project of a developer gets them. The readme says every project references only what it needs. `Cat.EFCore.Entities.csproj:14` and `:15`, `Cat.EFCore.Extensions.csproj:16`, module readme line 85. Confirmed in the code.
- **The readme says the PostgreSQL extensions target `net10.0` only.** The project targets `net10.0` and `net11.0`, as the package table and the PostgreSQL chapter say. Module readme line 85. Confirmed in the project file.
- **The two lookups disagree on a deleted entity.** `FindByIdAsync` calls `FindAsync`, which returns a tracked entity that is marked as deleted. `FindBySequenceIdAsync` returns `null` for it. A handler that deletes an entity and looks it up again in the same context gets a different answer from each method. The comment in the code says that `Find` treats such an entity as gone. `DbSetLookupExtensions.cs:70` and `:79` to `:80`, module readme line 154. Confirmed by a probe of a second review run. The comment says the opposite, so a unit test belongs with the fix.
- **An entity that the model does not know gives a bare `Exception`.** The overloads without a table name throw `new Exception("EntityType unknown")`, without the name of the type. A developer cannot see which entity is missing, and cannot catch this error apart from others. SQL Server `ModelBuilderExtensions.cs:61`, PostgreSQL `ModelBuilderExtensions.cs:59`, `TemporalModelBuilderExtensions.cs:29`. Confirmed in the code.

#### Decided
- **A new entity found through a tracked one is inserted** (question 1, owner on 2026-12-04).
  - Both `ConfigureCatEntity` methods call `ValueGeneratedNever()` on `Id`. EF Core then no longer takes a filled `Id` as a sign of a saved row, so a new child added to a loaded entity is inserted.
  - They also set a value generator on `Id`, so an `Id` of `Guid.Empty` still gets a value on `Add`, as it does today. The generator uses the same call as the base class of its database (question 4): `GuidV7.NewSqlGuid()` on SQL Server and `GuidV7.NewGuid()` on PostgreSQL, so one table never mixes two Guid formats (owner on 2026-12-04). A unit test confirms that the generator still runs next to `ValueGeneratedNever()`.
  - The base class of each database keeps setting `Id` in its constructor (question 4), so a developer can read the id before the save.
  - An existing entity read with no tracking and put on a navigation of a tracked entity is inserted after the change, and the save fails on the key. Today it silently overwrites that row. The upgrade note names it.
  - `Attach` with a new child still saves nothing, and `Update` on a new entity still throws. The module readme says to add a new entity with `Add`.
  - Tests: unit tests on the model of both providers, and an integration test on SQL Server and PostgreSQL that adds a child to a loaded entity. The migration differ finds no change, so a developer needs no new migration.
- **A reference entity only configures a foreign key** (question 2, owner on 2026-12-04).
  - The chapter "When to use `CatReferenceEntityBase`" of the module readme says that sharing tables between services is not a good practice. Microsoft advises that each service owns its data, and that other services reach it through an API or messaging ([Data considerations for microservices](https://learn.microsoft.com/azure/architecture/microservices/design/data-considerations)). CAT offers reference entities for projects that want a shared database anyway.
  - The chapter says clearly that a reference entity is only there to configure a database foreign key to a table you do not own.
  - The usage example drops the navigation `TodoOwner` from `Todo` and configures the key with `HasOne<TodoOwner>().WithMany().HasForeignKey(t => t.TodoOwnerId)`. The readme says why: a navigation lets EF Core write to a table you do not own.
  - Both `ConfigureCatReferenceEntity` methods call `ValueGeneratedNever()` on `Id`, as a safety net. A developer who adds a navigation anyway and puts a new object on it gets an error on the primary key, instead of an `UPDATE` that overwrites the row of the owner. A reference entity read with no tracking and put on a navigation fails the same way.
  - The `cat-add-entity` skill follows the new example.
  - Tests: unit tests on the model of both providers, and an integration test on SQL Server and PostgreSQL that shows the foreign key is created and that a new object on a navigation fails the save. Upgrade note in the module readme.
- **`TrackChanges` asks for tracking** (question 3, owner on 2026-12-04).
  - `Set<TEntity>()` of `CatEfQueryHandlerBase` returns `AsTracking()` when `TrackChanges` is `true` and `AsNoTracking()` when it is `false`, so the XML doc holds on a context that does not track by default.
  - The query handlers of the `cat-query` and `cat-service` templates lose their extra `.AsNoTracking()` after `Set<T>()`, and so do the 4 query handlers of the demo CatalogService. The template pack gets a release.
  - Tests: a unit test with a context that uses `QueryTrackingBehavior.NoTracking`.
- **One base class per database, with the `Id` order of that database** (question 4, owner on 2026-12-04).
  - Why: SQL Server sorts a `uniqueidentifier` on its last six bytes first, so `GuidV7.NewGuid()` fragments the index on `Id` and the indexes of the foreign keys to it, as much as a random Guid. The decision of 2026-11-20 for one generator on both databases rested on the promise that the index fills at the end, which only holds on PostgreSQL.
  - `CatEntityBase` becomes `abstract`, with one `private protected` constructor that takes the `Id`. `Cat.EFCore.Entities` names `Cat.EFCore.Entities.SqlServer` and `Cat.EFCore.Entities.PostgreSQL` in `InternalsVisibleTo`, as `Cat.EFCore.Extensions` already does for its provider projects. A class of a developer that derives from `CatEntityBase` directly does not compile. `CatEntityBase` stays public as the common type of the lookups and the generic constraints.
  - `CatSqlServerEntityBase` in `Cat.EFCore.Entities.SqlServer` sets `Id` with `GuidV7.NewSqlGuid()`. `CatTemporalEntityBase` derives from it.
  - `CatPostgreSqlEntityBase` in a new project `Cat.EFCore.Entities.PostgreSQL` sets `Id` with `GuidV7.NewGuid()`. The project has the same target frameworks as `Cat.EFCore.Entities.SqlServer`, and gets its own package, tests and row in the module readme.
  - `ConfigureCatEntity` of SQL Server only takes a `CatSqlServerEntityBase`, and the one of PostgreSQL only a `CatPostgreSqlEntityBase`. A base class of the other database does not compile. One entity class can no longer serve both databases.
  - The XML docs and the module readme say which order each base class gives, and that a new SQL Server id no longer reads as a version 7 in its text form. Existing rows keep their ids.
  - It is a breaking change: every entity changes its base class. The compiler shows every place, and the upgrade note names it. The templates, the `cat-add-entity` skill, the demo, the unit tests and the integration tests follow.
  - Tests: the unit test that sorts the text of the ids is replaced by one that compares them as SQL Server does, and an integration test on each database checks that new ids land at the end of the index on `Id`.
- **The default schema of the model comes before `dbo` and `public`** (question 5, owner on 2026-12-04).
  - The overloads of `ConfigureCatEntity` and `ConfigureCatTemporalEntity` without a schema use `modelBuilder.Model.GetDefaultSchema()` before they fall back to `dbo` on SQL Server or `public` on PostgreSQL. A `HasDefaultSchema` call before the Cat calls then also works for an entity without a `DbSet`.
  - The XML docs and the module readme say to call `HasDefaultSchema` before the Cat calls. A call after them still leaves the table in `dbo` or `public`.
  - `ConfigureCatReferenceEntity` keeps its documented default, because the table belongs to someone else.
  - A developer who has an entity without a `DbSet` and set a default schema first gets a migration that moves that table to the default schema. The upgrade note names it.
  - Tests: unit tests on the model of both providers, for both orders and for an entity with and without a `DbSet`.
- **The template scripts get the index on `SequenceId`, and a test compares them with the model** (question 6, owner on 2026-12-04).
  - `Scripts/ExampleItem.sql` of the `cat-service` template and `Scripts/ItemName.sql` of the `cat-table` template get `CREATE UNIQUE INDEX IF NOT EXISTS "IX_<Table>_SequenceId" ON "<Table>" ("SequenceId");`, with the name that code first gives. It is a `CREATE` statement, so it fits the rule of 2026-12-01 for the scripts before `v1.0.0`, and running the script again adds the index to an existing table.
  - An integration test runs the table templates on PostgreSQL and SQL Server and compares the columns and indexes with what the Cat model creates, so the next difference between the templates and the model is found.
  - A developer who already made a script from the template adds the line by hand. The upgrade note names it. The template pack gets a release.
- **The history table goes to a history schema of its own schema** (question 7, owner on 2026-12-04).
  - `ConfigureCatTemporalEntity` puts the history table in the schema `<schema>_history`, with the name of the table: `sales.Item` gets `sales_history.Item`, and `dbo.BookPrice` gets `dbo_history.BookPrice`. Two history tables can then only meet when their main tables already have the same schema and name.
  - The XML docs and the module readme name the rule. A developer can still choose another name with `UseHistoryTable` in the build action.
  - Every existing temporal table moves its history table from `History` to the new schema, through a migration. An integration test migrates a temporal table with history rows and shows whether the rows survive. The upgrade note says what the test found.
  - The demo gets the migration for `BookPrice`. When the move loses the history, the demo starts with a new database, because it only holds demo data.
  - Tests: a unit test on the model for a table in `dbo` and one in another schema, and the integration test above.
- **The unused package references go** (question 10, owner on 2026-12-04).
  - `Cat.EFCore.Entities` drops `Scrutor` and `Microsoft.Extensions.DependencyInjection.Abstractions`, and `Cat.EFCore.Extensions` drops `Scrutor`. Neither uses them. `Cat.EFCore.Extensions` keeps the dependency injection abstractions through EF Core, for `DbSetLookupExtensions.cs:64`.
  - The demo and the templates don't use `Scrutor`. A build of the whole solution confirms it.
  - Upgrade note: a developer whose own code used `Scrutor` only through these packages adds the reference.
- **The readme drops the sentence about `net10.0` only** (question 11, owner on 2026-12-04). The module readme (line 85) says that `Cat.EFCore.Extensions.PostgreSQL` targets `net10.0` only, while the project and the package table (line 55) say `net10.0` and `net11.0`. The sentence goes, and the sentence before it already covers the project.
- **Both lookups follow `Find` for a deleted entity** (question 17, owner on 2026-12-04).
  - `FindByIdAsync` calls `Find`, which returns a tracked entity also when it's marked as deleted. `FindBySequenceIdAsync` walks the change tracker and returns `null` for it (`DbSetLookupExtensions.cs:80`), and the comment there wrongly says that `Find` does the same.
  - The change tracker path also returns the deleted entity. The comment and the XML docs of both methods say that they behave like `Find`.
  - Tests: a unit test per method for an entity marked as deleted, and one that pins what `Find` does, so a change in EF Core shows up.
- **An unknown entity type gives an error that names the fix** (question 18, owner on 2026-12-04).
  - The overloads without a table name throw a bare `Exception("EntityType unknown")` when the model doesn't know the type, in three places: `Cat.EFCore.Extensions.SqlServer` `ModelBuilderExtensions.cs:61`, `Cat.EFCore.Extensions.PostgreSQL` `ModelBuilderExtensions.cs:59` and `TemporalModelBuilderExtensions.cs:29`.
  - All three throw an `InvalidOperationException` with one shared message that names the type and the way out, such as: "The entity type `Order` is not in the model. Add a `DbSet<Order>` to the context, or call the overload with a table name."
  - Tests: a unit test per place.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

<!-- region start: Phase 2-->
## Phase 2

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
Review of 2026-12-04 by the cat-internal-review-module skill.

#### Findings
- **Database first gives no id, and no chapter says so.** The scaffolded entity has a plain `Id`, the context of the template says `ValueGeneratedNever()`, and the tables have no default. An insert where the developer does not set `Id` stores `Guid.Empty`, and the second such insert fails on the primary key. The time ordered Guid that the module promises is only there code first. The module readme, the readme of the service template and the `cat-add-entity` skill do not say to set it. `ServiceShortDbContext.cs:33`, `ExampleItem.cs` and the table files in `templates/Cat.Templates/content/`. Confirmed in the templates, not run against a database.
- **No chapter says that the period columns are in UTC.** SQL Server stores `ValidFrom` and `ValidUntil` in UTC, and reads the time of a temporal query as UTC. The module readme and the XML docs do not say so. A developer who passes a local time to `TemporalAsOf`, or shows `ValidFrom` as a local time, gets a result that is off by the offset. Module readme line 170, `CatTemporalEntityBase.cs:13` to `:23`. Confirmed in the docs and by [Microsoft Learn](https://learn.microsoft.com/ef/core/providers/sql-server/temporal-tables).
- **A page has no largest size.** `ToPagedListAsync` only refuses a page size below 1. A handler that passes on the page size of a caller reads the whole table for a huge one, and neither the readme nor the XML doc says to limit it. `QueryablePagingExtensions.cs:31` to `:41`, module readme line 204. Confirmed in the code.
- **`SequenceId` is always an `int`.** A table stops taking inserts after about 2.1 billion identity values, and rolled back inserts use values too. The readme does not name the limit, and there is no `long` choice. `CatEntityBase.cs:23`, `DbSetLookupExtensions.cs:45`. Confirmed in the code.
- **A lookup that is not by the key compiles an expression on every call.** `FindBySequenceIdAsync` calls `predicate.Compile()` each time. In a run, an answer from the change tracker took about 0.1 ms, against 0.004 ms for `FindByIdAsync`. `DbSetLookupExtensions.cs:74`. Confirmed by a run.
- **The module readme does not say how a transaction works with retries.** It says that the handler decides when to start a transaction. With `EnableRetryOnFailure`, EF Core throws an `InvalidOperationException` on `BeginTransactionAsync` outside of `CreateExecutionStrategy().ExecuteAsync`, as the Microsoft Learn page [Connection resiliency](https://learn.microsoft.com/ef/core/miscellaneous/connection-resiliency) says. The service template and the demo turn on no retries and use none of the Aspire EF Core integrations, so the scenario is a developer who turns them on. Whether those Aspire integrations turn retries on by default is not verified. Module readme lines 222 and 223.

#### Decided
- **Database first scaffolds onto the CAT base class** (question 12, owner on 2026-12-04).
  - The database first variant of the `cat-service` template ships a custom `CodeTemplates/EFCore/EntityType.t4`, one per database choice. EF Core uses the templates of that folder automatically when it scaffolds, since version 7 (checked on Microsoft Learn, "Custom Reverse Engineering Templates").
  - A table with the columns `Id` and `SequenceId` is scaffolded as a class that derives from `CatSqlServerEntityBase` or `CatPostgreSqlEntityBase` (question 4), without those two properties. Its constructor then sets `Id`, so database first gets the same ids and lookups as code first, with nothing to add per entity.
  - The scaffolded `ExampleItem` of the template follows. The readme of the service template, the module readme and the `cat-add-entity` skill say that the scaffold does this.
  - The T4 file comes from EF Core. It is compared with the default template of every new EF Core version, as the Microsoft Learn page "Updating templates" asks.
  - To check during the build: the folder must sit in the project the scaffold command of the template readme runs in, and whether a temporal table with the period columns can get `CatTemporalEntityBase` the same way.
  - Tests: an integration test that scaffolds from SQL Server and from PostgreSQL with the template, builds the result and saves two new entities. The template pack gets a release.
- **The docs say that the period columns are in UTC** (question 13, owner on 2026-12-04).
  - The temporal chapter of the module readme (line 168) and the XML docs of `ValidFrom` and `ValidUntil` (`CatTemporalEntityBase.cs`) say that SQL Server stores them in UTC, that they come back with `Kind` `Unspecified`, and that a temporal query such as `TemporalAsOf` takes a time in UTC.
  - The chapter shows a query with `DateTime.UtcNow`, and the shadow property way for `net10.0`.
- **The docs tell the developer to limit the page size, in `Cat.EFCore` and `Cat.Dapper`** (question 14, owner on 2026-12-04).
  - `ToPagedListAsync` (`QueryablePagingExtensions.cs`) and the paging helpers of `Cat.Dapper` (`SqlServerPagingExtensions.cs`, `PostgreSQLPagingExtensions.cs` and `MySqlPagingExtensions.cs`) only refuse a page size below 1. A handler that passes on the page size of a caller can read the whole table.
  - The XML docs of the four methods, the `Cat.EFCore` readme (line 204) and the chapter "Page a result" of the `Cat.Dapper` readme (line 253) say that the validator of the request sets the largest page size. They show a rule such as `InclusiveBetween(1, 100)` of `Cat.Validators`. The developer knows the size of the rows and owns the limit, so the module sets no limit itself.
  - The `Cat.Dapper` part is docs only, so it stays in this phase and gets no plan of its own.
- **`SequenceId` becomes a `long`, before v1.0.0** (question 15, owner on 2026-12-04).
  - Why: as an `int` identity, a table stops taking inserts after 2,147,483,647 values, rolled back inserts included. At rc.2 only the demo uses the base classes, so the change is cheap now and a migration of every table of every developer after v1.0.0.
  - `CatEntityBase.SequenceId` (`CatEntityBase.cs:23`) and the parameter of `FindBySequenceIdAsync` (`DbSetLookupExtensions.cs:45`) become `long`. Both databases make a `bigint` identity with the same configure methods.
  - The table templates use `bigint`: `Tables/ExampleItem.sql` and `Tables/ItemName.sql` for SQL Server, and the two PostgreSQL scripts in their `CREATE` statements, by the rule of 2026-12-01. The custom `EntityType.t4` of question 12 recognizes the `bigint` column.
  - The demo services Catalog, Order and Notification get a migration, or start with a new database as in question 7. The diagrams of the demo readme follow.
  - The cost on the database, checked on Microsoft Learn for SQL Server: 4 bytes more per row, and 4 bytes more per row in every other index, because each one carries the clustered key. That's about 5% more storage for a table with three other indexes, and nothing with row or page compression, because `bigint` then only uses the bytes it needs. No CPU cost you can measure. Microsoft names a `bigint` identity as a good clustered key. On PostgreSQL there is no clustered key, and a B-tree entry is padded to 8 bytes, so the cost is 0 to 4 bytes per row (from the PostgreSQL storage rules, not measured).
  - Breaking change, in the same upgrade note as questions 1 and 4: code that puts `SequenceId` in an `int` no longer compiles.
  - Tests: the unit tests and the integration tests on both databases use `long`, and an integration test inserts a row with an identity seed above 2,147,483,647.
- **The lookup passes a plain delegate next to the expression** (question 16, owner on 2026-12-04).
  - `FindBySequenceIdAsync` compiles the predicate on every call to walk the change tracker (`DbSetLookupExtensions.cs:74`), about 0.1 ms per call against 0.004 ms for `FindByIdAsync`.
  - The private `FindAsync` gets a plain lambda for the change tracker and keeps the expression for the database query. No public member changes. It touches the same lines as the fix of question 17, so the two can be built together.
  - Tests: the existing tests and those of question 17 cover it.
- **A chapter on transactions with retries** (question 19, owner on 2026-12-04).
  - The module readme (lines 222 and 223) says that the handler decides when to start a transaction. With retries on, `BeginTransactionAsync` outside `CreateExecutionStrategy().ExecuteAsync` throws an `InvalidOperationException` (Microsoft Learn, "Connection Resiliency").
  - A developer can have retries on without turning them on: `UseAzureSql` and `UseAzureSynapse` turn them on automatically, and `ConfigureSqlEngine(c => c.EnableRetryOnFailureByDefault())` can do it from code the developer doesn't control (both checked on Microsoft Learn).
  - A short chapter shows `CreateExecutionStrategy().ExecuteAsync` around the transaction, and says that the whole block runs again on a retry, so a mail or an HTTP call doesn't belong inside it.
  - It names `UseAzureSql` and the Aspire EF Core integrations as ways that turn retries on. Whether the Aspire integrations do so by default isn't verified: their docs moved from Microsoft Learn to aspire.dev. The chapter names the Aspire default only after a check during the build.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

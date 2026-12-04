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
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 1-->
#### Question 1
EF Core treats a new entity with a filled `Id` as a saved row, when it finds the entity through a tracked one. What do we do?
- **Turn off key generation and keep a generator for an empty `Id`.** Both `ConfigureCatEntity` methods call `ValueGeneratedNever()` on `Id` and add a value generator, the SQL Server one of EF Core and one for a UUID version 7 on PostgreSQL. A run on the SQL Server model shows that a new child becomes `Added`, an `Id` of `Guid.Empty` still gets a value on `Add`, and the migration differ finds no change. What stops working: an existing entity that is not tracked, such as one read with no tracking, and assigned to a navigation of a tracked entity is updated today and is inserted afterwards, which fails on the key. `Attach` with a new child still saves nothing and `Update` on a new entity still throws, so the readme says to add new entities with `Add`. An entity that a developer maps without `ConfigureCatEntity` stays as it is. `Cat.Sagas.EFCore` and the database first template already turn off key generation on their Guid keys, and no other module calls these methods. Costs two projects, unit tests, an integration test on SQL Server and PostgreSQL that adds a child to a loaded entity, a readme chapter and an upgrade note.
- **Remove the initializer of `CatEntityBase.Id`.** EF Core creates the id on `Add`, and on SQL Server in the order of SQL Server. New entities then work with `Add`, `Attach`, `Update` and through a navigation, and it also answers question 4 for new ids on SQL Server. Costs a breaking change that no compiler shows: `Id` is `Guid.Empty` until the entity is added, so code that reads it right after `new`, such as for an outbox message or a returned id, gets the wrong value. The `Cat.Commands` readme line 247 becomes false. An `Id` that the developer sets, such as `Id = command.OrderId` in `OrderCreateCommandHandler.cs:47` of the demo, still takes the `UPDATE` path through a navigation.
- **Only document it.** The readme says to add every new entity with `DbContext.Add`, and the demo handler changes. Costs a paragraph and one line, and a developer still meets the exception.

Recommendation: turn off key generation and keep a generator. It fixes the common case of a new child, keeps the id that a developer reads before the save, and needs no migration.
<!-- region end: Question 1-->

<!-- region start: Question 2-->
#### Question 2
A new reference entity object on a navigation updates the row of the owner with its empty values. What do we do?
- **Turn off key generation for reference entities.** Both `ConfigureCatReferenceEntity` methods call `ValueGeneratedNever()` on `Id`. A run shows that the save then fails on the primary key and the row of the owner stays as it was. What stops working: assigning a reference entity that was read with no tracking to a navigation updates the owner row today, and fails afterwards. `Update` on a graph still writes the reference row. The readme says to set the foreign key and not the navigation. Costs two projects, unit tests, an integration test on each database and an upgrade note.
- **Stop every write.** An interceptor throws when a reference entity is added, changed or deleted. It covers `Update` too. Costs a new public type that the developer registers on the context, and a developer who writes such a row on purpose, such as in a test seed, has to leave it out.
- **Only document it.** The readme says to set the foreign key and never to put a new object on the navigation. Costs a line, and a mistake still damages the data of another service with no error.

Recommendation: turn off key generation for reference entities. It turns silent damage into an error with one line per provider, and needs no registration.
<!-- region end: Question 2-->

<!-- region start: Question 3-->
#### Question 3
`TrackChanges` set to `true` does not track on a context that does not track by default. What do we do?
- **Ask for tracking.** `Set<TEntity>()` calls `AsTracking()` when `TrackChanges` is `true`, so the XML doc becomes true. The query templates lose their extra `AsNoTracking()`. Costs one line, a unit test with a no tracking context, two template files and a release of the template pack.
- **Only correct the text.** The XML doc and the readme say that `true` leaves the default of the context, and the templates lose their extra call. Costs a few lines, and such a developer still has to call `AsTracking()`.

Recommendation: ask for tracking. A developer who overrides the property wants tracking, and today the save is lost without a sign.
<!-- region end: Question 3-->

<!-- region start: Question 4-->
#### Question 4
On SQL Server the index on `Id` fragments like with a random Guid, while the docs promise that it fills at the end. What do we do?
- **Add a SQL Server base class and correct the docs.** `Cat.EFCore.Entities.SqlServer` gets a class, such as `CatSqlServerEntityBase`, that derives from `CatEntityBase` and sets `Id` with `GuidV7.NewSqlGuid()`. `CatTemporalEntityBase` derives from it. PostgreSQL stays as it is. A developer changes the base class of each entity, with no migration, because the column stays the same. Old rows stay fragmented until the index is rebuilt, and the text form of a new id no longer reads as version 7. Costs a new public type, a unit test that compares ids as SQL Server does, an integration test, the entity and service templates, the readme and the `cat-add-entity` skill.
- **Only correct the docs.** The XML doc and the readme say that the order helps on PostgreSQL, and that on SQL Server the table stays in order through `SequenceId` while the indexes on `Id` and on the foreign keys to it fragment. Costs a few lines, and every SQL Server developer keeps the fragmentation.
- **One generator setting.** `Cat.EFCore.Entities` gets a static setting for how `Id` is made, and a SQL Server developer sets it once at startup. Existing entities need no change. Costs a global static that tests share, and a developer who forgets it keeps the fragmentation.

Recommendation: add a SQL Server base class. It keeps the promise on SQL Server with no global state and no migration. The second option of question 1 would answer this question too, so answer that one first.
<!-- region end: Question 4-->

<!-- region start: Question 5-->
#### Question 5
`HasDefaultSchema` after the Cat call, or for an entity without a `DbSet`, leaves the table in `dbo` or `public`. What do we do?
- **Read the default schema of the model, and name the order.** The methods without a schema parameter fall back to `Model.GetDefaultSchema()` before `dbo` or `public`, and the readme says to call `HasDefaultSchema` first. `ConfigureCatReferenceEntity` keeps its documented default, because the table belongs to someone else. This fixes the entity without a `DbSet`. A call after the Cat call still gives `dbo`. A developer who has such an entity today gets a migration that moves the table. Costs both provider projects, unit tests and a readme line.
- **Name no schema when none is known.** EF Core then applies the default schema in any order, as it does without CAT. A run shows that the migration differ sees a change from `dbo` to no schema as a table rename, so every existing SQL Server service gets such a migration. Costs both provider projects, tests and an upgrade note.
- **Only document it.** The readme says to call `HasDefaultSchema` first and to give each entity a `DbSet`, or to pass the schema to the call. Costs two lines, and the mistake stays silent.

Recommendation: read the default schema and name the order. It fixes one of the two cases and adds no migration for a service that has no default schema.
<!-- region end: Question 5-->

<!-- region start: Question 6-->
#### Question 6
The PostgreSQL table scripts of the templates miss the unique index on `SequenceId`. What do we do?
- **Add the index to both scripts.** `CREATE UNIQUE INDEX IF NOT EXISTS "IX_<Table>_SequenceId"`, with the name that code first uses. Running the script again adds the index to an existing table. It is a `CREATE` statement, so it fits the rule of 2026-12-01 that the scripts only change their `CREATE` statements until `v1.0.0`. A developer who already made a script from the template adds the line by hand, so the readme names it. Costs two script files, an integration test that runs the table template on PostgreSQL and SQL Server and compares it with the model, and a release of the template pack.
- **Only document it.** The readme says to add the index. Costs a line, and every new table starts without it.

Recommendation: add the index to both scripts. Database first then gives the same table as code first.
<!-- region end: Question 6-->

<!-- region start: Question 7-->
#### Question 7
Two temporal tables with the same name in different schemas share one history table name. What do we do?
- **Document how to name the history table.** The readme and the XML doc say that the name has no schema, and show `e.ToTable(t => t.IsTemporal(tt => tt.UseHistoryTable("sales_Item", "History")))` in the build action. A run shows that it keeps the period columns. The default still collides, with a clear error when the table is created. Costs a readme paragraph, an XML doc and a unit test.
- **Put the schema in the default name.** A table outside `dbo` gets a history table such as `History.sales_Item`. Every such table of an existing service then gets a migration, and an integration test has to show that it keeps the history. Two services with the same schema and table name still share one table anyway. Costs code, tests and an upgrade note.
- **Add a parameter for the history table name.** `ConfigureCatTemporalEntity` gets a way to pass it. It needs no migration. Costs new overloads next to string parameters that are easy to mix up, tests and a readme line.

Recommendation: document how to name the history table. It works today, changes no model and the error cannot go unseen.
<!-- region end: Question 7-->

<!-- region start: Question 8-->
#### Question 8
The readme says that two commands never share a transaction, but `ProcessInCurrentScopeAsync` shares the context of the caller. What do we do?
- **Correct the sentence.** A command sent with `ProcessAsync` gets its own scope and context. One sent with `ProcessInCurrentScopeAsync` shares both, so its `SaveChanges` also saves what the caller tracked, and it must not start a transaction of its own when the caller has one open. Costs a few lines in the module readme.
- **Remove the sentence.** The readme links to the `Cat.Commands` readme for the scopes. Costs a line, and a developer has to follow the link to learn what the context does.

Recommendation: correct the sentence. A developer reading the handler chapter needs to know that the context can be shared.
<!-- region end: Question 8-->

<!-- region start: Question 10-->
#### Question 10
`Cat.EFCore.Entities` and `Cat.EFCore.Extensions` reference packages they do not use. What do we do?
- **Remove the references.** A developer whose code used `Scrutor` or the dependency injection abstractions only through these packages gets a compile error after the upgrade and adds the reference. Costs three lines in two project files, a build of the whole solution to find such use, and an upgrade note.
- **Keep them and correct the sentence.** The readme no longer says that every project references only what it needs. Costs a line, and every `DataModels` project keeps the extra packages.

Recommendation: remove the references. The entities are the core of the data model of a developer and should bring as little as possible.
<!-- region end: Question 10-->

<!-- region start: Question 11-->
#### Question 11
The readme says that `Cat.EFCore.Extensions.PostgreSQL` targets `net10.0` only. What do we do?
- **Remove the sentence.** The sentence before it already says that the other projects target `net10.0` and `net11.0`. Costs nothing else.
- **Replace it with the versions.** The readme names the Npgsql versions per target framework. Costs a line that has to follow every package update.

Recommendation: remove the sentence. The readme is then true with the least to keep up to date.
<!-- region end: Question 11-->

<!-- region start: Question 17-->
#### Question 17
`FindByIdAsync` returns a tracked entity that is marked as deleted, and `FindBySequenceIdAsync` returns `null` for it. What do we do?
- **Follow `Find` on both paths.** The change tracker path also returns the deleted entity, and the comment and the XML docs say that both behave like `Find`. Costs a line, a fix of the comment and a unit test that also pins down what `Find` does.
- **Return `null` on both paths.** `FindByIdAsync` checks the state of the entity that `Find` returns. Costs a line and a test, and it differs from `Find`, which the module readme names as the model.

Recommendation: follow `Find` on both paths. The module readme already says the lookups work like `Find`.
<!-- region end: Question 17-->

<!-- region start: Question 18-->
#### Question 18
An entity that the model does not know gives a bare `Exception("EntityType unknown")`. What do we do?
- **Throw an `InvalidOperationException` that names the type and the way out.** Such as: the entity type `Order` is not in the model, so add a `DbSet` for it or pass the table name. Costs three lines and a unit test.
- **Leave it.** Costs nothing. The error shows at startup, so it is found early.

Recommendation: throw an `InvalidOperationException` that names the type. It is the first error a developer meets with the overload without a table name.
<!-- region end: Question 18-->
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
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 12-->
#### Question 12
A database first service has to set `Id` itself, and nothing says so. What do we do?
- **Document it with a partial constructor.** The module readme, the readme of the service template and the `cat-add-entity` skill show a partial class next to the scaffolded entity, with a constructor that sets `Id`, with `GuidV7.NewGuid()` on PostgreSQL and `GuidV7.NewSqlGuid()` on SQL Server. A new scaffold keeps the file. The example entity of the template gets one. Costs docs, one template file per database choice, a build of a database first service from the template and a release of the template pack. The developer adds the file for each entity.
- **Let the database fill it.** The table templates give `Id` a default, and the scaffold maps it. The caller then no longer knows the id before the save, which the `Cat.Commands` readme recommends. The PostgreSQL function for an ordered Guid depends on the server version, which is something to check. Costs the table templates, an integration test on each database and a readme chapter.
- **Nothing.** The developer finds it at the first failing insert. Costs nothing.

Recommendation: document it with a partial constructor. It gives database first the same ids as code first and keeps the id known before the save.
<!-- region end: Question 12-->

<!-- region start: Question 13-->
#### Question 13
Nothing tells a developer that the period columns are in UTC. What do we do?
- **Say it in the readme and the XML docs.** The temporal chapter and the two properties name UTC, and the chapter shows a query with a time in UTC. Costs a few lines and a build of the generated pages.
- **Give the values a UTC kind.** `ConfigureCatTemporalEntity` marks the values it reads as UTC. Costs code, tests on both target frameworks and an integration test, and whether EF Core allows a conversion on a period column is something to check.
- **Nothing.** It is how SQL Server temporal tables work. Costs nothing.

Recommendation: say it in the readme and the XML docs. It costs the least and covers both the query and the display.
<!-- region end: Question 13-->

<!-- region start: Question 14-->
#### Question 14
`ToPagedListAsync` has no largest page size. What do we do?
- **Tell the developer to limit it.** The readme and the XML doc say that the validator of the request sets the largest page size. The developer knows the size of the rows and owns the limit. Costs two lines.
- **Add an optional largest size.** A parameter of `ToPagedListAsync` caps or refuses a bigger page. It changes the signature, so compiled callers have to build again. Costs code, tests and a readme line.
- **Nothing.** Costs nothing, and a developer who passes on the number of a caller can be asked for the whole table.

Recommendation: tell the developer to limit it. A fixed limit in the library would be wrong for some queries.
<!-- region end: Question 14-->

<!-- region start: Question 15-->
#### Question 15
`SequenceId` is an `int`, so a very large table reaches its limit. What do we do?
- **Document the limit.** The readme names about 2.1 billion values and says not to use `CatEntityBase` for a table that can pass that. Costs two lines.
- **Add a `long` choice.** A second base class with its own configure methods, lookups and table templates for both databases. Costs new public types in several projects, tests and integration tests on both databases.
- **Change `SequenceId` to `long`.** One base class for every size. It breaks code that reads the number as an `int`, and every existing table gets a migration that rebuilds its clustered index. Costs a big upgrade for every developer.
- **Nothing.** Most tables never come close. Costs nothing, and a developer who does finds out in production.

Recommendation: document the limit. Few tables need more, and a developer can then choose before the table grows.
<!-- region end: Question 15-->

<!-- region start: Question 16-->
#### Question 16
`FindBySequenceIdAsync` compiles an expression on every call. What do we do?
- **Pass a plain delegate next to the expression.** The check against the change tracker uses a lambda, and only the database query uses the expression. It changes no public member. Costs a few lines, and the existing tests cover it.
- **Cache the compiled lookup.** One compiled function per entity type takes the value as a parameter. Costs a static cache for a small gain over the first option.
- **Nothing.** The cost is about a tenth of a millisecond per call. Costs nothing, but a loop over many numbers pays it each time.

Recommendation: pass a plain delegate. It removes the cost with the smallest change.
<!-- region end: Question 16-->

<!-- region start: Question 19-->
#### Question 19
The module readme says the handler starts its own transaction, but not that this throws when retries are on. What do we do?
- **A short chapter on transactions with retries.** Show `CreateExecutionStrategy().ExecuteAsync` around the transaction, and say that the whole block runs again on a retry, side effects included. Costs a chapter with one example. To check first: whether the Aspire integrations turn retries on by default.
- **Leave it.** Costs nothing. EF Core throws at the first call with a clear message.

Recommendation: a short chapter. The module readme already tells a developer to start a transaction, so it should show the way that keeps working with retries.
<!-- region end: Question 19-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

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
- [Phase 2](#phase-2)
<!-- region end: Phases-->

<!-- region start: Phase 2-->
## Phase 2

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
Review of 2026-12-04 by the cat-internal-review-module skill.

#### Findings
- **Database first gives no id, and no chapter says so.** The scaffolded entity has a plain `Id`, the context of the template says `ValueGeneratedNever()`, and the tables have no default. An insert where the developer does not set `Id` stores `Guid.Empty`, and the second such insert fails on the primary key. The time ordered Guid that the module promises is only there code first. The module readme, the readme of the service template and the `cat-add-entity` skill do not say to set it. `ServiceShortDbContext.cs:33`, `ExampleItem.cs` and the table files in `templates/Cat.Templates/content/`. Confirmed in the templates, not run against a database.
- **No chapter says that the period columns are in UTC.** SQL Server stores `ValidFrom` and `ValidUntil` in UTC, and reads the time of a temporal query as UTC. The module readme and the XML docs do not say so. A developer who passes a local time to `TemporalAsOf`, or shows `ValidFrom` as a local time, gets a result that is off by the offset. Module readme line 187, `CatTemporalEntityBase.cs:12` to `:22`. Confirmed in the docs and by [Microsoft Learn](https://learn.microsoft.com/ef/core/providers/sql-server/temporal-tables).
- **A page has no largest size.** `ToPagedListAsync` only refuses a page size below 1. A handler that passes on the page size of a caller reads the whole table for a huge one, and neither the readme nor the XML doc says to limit it. `QueryablePagingExtensions.cs:31` to `:41`, module readme line 224. Confirmed in the code.
- **`SequenceId` is always an `int`.** A table stops taking inserts after about 2.1 billion identity values, and rolled back inserts use values too. The readme does not name the limit, and there is no `long` choice. `CatEntityBase.cs:30`, `DbSetLookupExtensions.cs:47`. Confirmed in the code.
- **A lookup that is not by the key compiles an expression on every call.** `FindBySequenceIdAsync` calls `predicate.Compile()` each time. In a run, an answer from the change tracker took about 0.1 ms, against 0.004 ms for `FindByIdAsync`. `DbSetLookupExtensions.cs:77`. Confirmed by a run.
- **The module readme does not say how a transaction works with retries.** It says that the handler decides when to start a transaction. With `EnableRetryOnFailure`, EF Core throws an `InvalidOperationException` on `BeginTransactionAsync` outside of `CreateExecutionStrategy().ExecuteAsync`, as the Microsoft Learn page [Connection resiliency](https://learn.microsoft.com/ef/core/miscellaneous/connection-resiliency) says. The service template and the demo turn on no retries and use none of the Aspire EF Core integrations, so the scenario is a developer who turns them on. Whether those Aspire integrations turn retries on by default is not verified. Module readme lines 242 and 243.

#### Decided
- **Database first scaffolds onto the CAT base class** (question 12, owner on 2026-12-04).
  - The database first variant of the `cat-service` template ships a custom `CodeTemplates/EFCore/EntityType.t4`, one per database choice. EF Core uses the templates of that folder automatically when it scaffolds, since version 7 (checked on Microsoft Learn, "Custom Reverse Engineering Templates").
  - A table with the columns `Id` and `SequenceId` is scaffolded as a class that derives from `CatSqlServerEntityBase` or `CatPostgreSqlEntityBase` (question 4), without those two properties. Its constructor then sets `Id`, so database first gets the same ids and lookups as code first, with nothing to add per entity.
  - The scaffolded `ExampleItem` of the template follows. The readme of the service template, the module readme and the `cat-add-entity` skill say that the scaffold does this.
  - The T4 file comes from EF Core. It is compared with the default template of every new EF Core version, as the Microsoft Learn page "Updating templates" asks.
  - To check during the build: the folder must sit in the project the scaffold command of the template readme runs in, and whether a temporal table with the period columns can get `CatTemporalEntityBase` the same way.
  - Tests: an integration test that scaffolds from SQL Server and from PostgreSQL with the template, builds the result and saves two new entities. The template pack gets a release.
- **The docs say that the period columns are in UTC** (question 13, owner on 2026-12-04).
  - The temporal chapter of the module readme (line 184) and the XML docs of `ValidFrom` and `ValidUntil` (`CatTemporalEntityBase.cs`) say that SQL Server stores them in UTC, that they come back with `Kind` `Unspecified`, and that a temporal query such as `TemporalAsOf` takes a time in UTC.
  - The chapter shows a query with `DateTime.UtcNow`, and the shadow property way for `net10.0`.
- **The docs tell the developer to limit the page size, in `Cat.EFCore` and `Cat.Dapper`** (question 14, owner on 2026-12-04).
  - `ToPagedListAsync` (`QueryablePagingExtensions.cs`) and the paging helpers of `Cat.Dapper` (`SqlServerPagingExtensions.cs`, `PostgreSQLPagingExtensions.cs` and `MySqlPagingExtensions.cs`) only refuse a page size below 1. A handler that passes on the page size of a caller can read the whole table.
  - The XML docs of the four methods, the `Cat.EFCore` readme (line 224) and the chapter "Page a result" of the `Cat.Dapper` readme (line 253) say that the validator of the request sets the largest page size. They show a rule such as `InclusiveBetween(1, 100)` of `Cat.Validators`. The developer knows the size of the rows and owns the limit, so the module sets no limit itself.
  - The `Cat.Dapper` part is docs only, so it stays in this phase and gets no plan of its own.
- **`SequenceId` becomes a `long`, before v1.0.0** (question 15, owner on 2026-12-04).
  - Why: as an `int` identity, a table stops taking inserts after 2,147,483,647 values, rolled back inserts included. At rc.2 only the demo uses the base classes, so the change is cheap now and a migration of every table of every developer after v1.0.0.
  - `CatEntityBase.SequenceId` (`CatEntityBase.cs:30`) and the parameter of `FindBySequenceIdAsync` (`DbSetLookupExtensions.cs:47`) become `long`. Both databases make a `bigint` identity with the same configure methods.
  - The table templates use `bigint`: `Tables/ExampleItem.sql` and `Tables/ItemName.sql` for SQL Server, and the two PostgreSQL scripts in their `CREATE` statements, by the rule of 2026-12-01. The custom `EntityType.t4` of question 12 recognizes the `bigint` column.
  - The demo services Catalog, Order and Notification get a migration, or start with a new database as in question 7. The diagrams of the demo readme follow.
  - The cost on the database, checked on Microsoft Learn for SQL Server: 4 bytes more per row, and 4 bytes more per row in every other index, because each one carries the clustered key. That's about 5% more storage for a table with three other indexes, and nothing with row or page compression, because `bigint` then only uses the bytes it needs. No CPU cost you can measure. Microsoft names a `bigint` identity as a good clustered key. On PostgreSQL there is no clustered key, and a B-tree entry is padded to 8 bytes, so the cost is 0 to 4 bytes per row (from the PostgreSQL storage rules, not measured).
  - Breaking change, in the same upgrade note as questions 1 and 4: code that puts `SequenceId` in an `int` no longer compiles.
  - Tests: the unit tests and the integration tests on both databases use `long`, and an integration test inserts a row with an identity seed above 2,147,483,647.
- **The lookup passes a plain delegate next to the expression** (question 16, owner on 2026-12-04).
  - `FindBySequenceIdAsync` compiles the predicate on every call to walk the change tracker (`DbSetLookupExtensions.cs:77`), about 0.1 ms per call against 0.004 ms for `FindByIdAsync`.
  - The private `FindAsync` gets a plain lambda for the change tracker and keeps the expression for the database query. No public member changes. It touches the same lines as the fix of question 17, so the two can be built together.
  - Tests: the existing tests and those of question 17 cover it.
- **A chapter on transactions with retries** (question 19, owner on 2026-12-04).
  - The module readme (lines 242 and 243) says that the handler decides when to start a transaction. With retries on, `BeginTransactionAsync` outside `CreateExecutionStrategy().ExecuteAsync` throws an `InvalidOperationException` (Microsoft Learn, "Connection Resiliency").
  - A developer can have retries on without turning them on: `UseAzureSql` and `UseAzureSynapse` turn them on automatically, and `ConfigureSqlEngine(c => c.EnableRetryOnFailureByDefault())` can do it from code the developer doesn't control (both checked on Microsoft Learn).
  - A short chapter shows `CreateExecutionStrategy().ExecuteAsync` around the transaction, and says that the whole block runs again on a retry, so a mail or an HTTP call doesn't belong inside it.
  - It names `UseAzureSql` and the Aspire EF Core integrations as ways that turn retries on. Whether the Aspire integrations do so by default isn't verified: their docs moved from Microsoft Learn to aspire.dev. The chapter names the Aspire default only after a check during the build.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

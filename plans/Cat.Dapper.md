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

# Plans for `Cat.Dapper` <!-- omit in toc -->  

<!-- region start: FirstStableVersion-->
**First stable version:** reached
<!-- region end: FirstStableVersion-->

## Table of contents <!-- omit in toc -->  
<!-- region start: Phases-->
<!-- no toc -->
- [Phase 3](#phase-3)
- [Phase 4](#phase-4)
<!-- region end: Phases-->

<!-- region start: Phase 3-->
## Phase 3

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
A Dapper handler gets a tested way to commit its work, its outbox message and its inbox mark in one transaction. The owner decided this on 2026-12-10.

#### Facts
- Today `ICatDbSession` only starts its own transaction, so it cannot take over one that Entity Framework Core started. `modules/Cat.Dapper/Cat.Dapper.Abstractions/ICatDbSession.cs:37`.
- The outbox and the inbox have stores for Entity Framework Core only, on SQL Server and PostgreSQL. `Cat.Dapper.MySql` has no counterpart for them.
- A probe on LocalDB of 2026-12-10 showed that a context can join the transaction of an ADO.NET connection with `SetDbConnection` and `UseTransactionAsync`. A commit and a rollback covered the work and the rows of the context. The probe used SQL Server, Entity Framework Core 10 and a context made by hand, and committed through the transaction object of Entity Framework Core. The outbox store and the inbox were not part of it.
- A probe on LocalDB of 2026-12-10 with Entity Framework Core 10 showed that a context with `EnableRetryOnFailure` refuses to save inside a transaction that the developer started, with `does not support user-initiated transactions`. Such a context has to run the whole work inside its execution strategy. The readme of `Cat.EFCore` says that the Aspire client integration for SQL Server retries by default, so a developer with Aspire meets this without turning retries on. `modules/Cat.EFCore/README.md:272`.
- A retry runs the whole work again. When the connection drops during a commit, the result is unknown, see [Connection resiliency](https://learn.microsoft.com/ef/core/miscellaneous/connection-resiliency#transaction-commit-failure-and-the-idempotency-issue).
- To check: a handler that calls `UseTransaction` itself, with an inbox and no `SaveChanges` inside the shared transaction, likely gets its mark saved after the handler, so it is not atomic. The helper always saves.
- After a failed response, the receiver and the endpoint filter of the inbox release the claim, so a rollback of the helper matches what happens today. `modules/Cat.EventProcessor/Cat.EventProcessor/CatMessageReceiver.cs:268`, `modules/Cat.Inbox/Cat.Inbox.AspNetCore/CatInboxEndpointFilter.cs:118`.
- The inbox keeps its claim row tracked in the context that claimed it, `modules/Cat.Inbox/Cat.Inbox.EFCore/EfCoreInboxStore.cs:76`. The receiver of messages sends a request through `ICatServiceRequestProcessor`, which opens its own scope, `modules/Cat.ServiceRequests/Cat.ServiceRequests/CatServiceRequestProcessor.cs:40`, so the context of that handler does not hold the row. An endpoint behind the inbox filter that uses the context of the request does, as a changed entity.
- The job claim store of `Cat.Scheduling` opens a scope for every call, so a job never meets its claim row. `modules/Cat.Scheduling/Cat.Scheduling.EFCore/EfCoreJobClaimStore.cs:45`.
- To check when built: nothing else of the toolkit leaves an entity in the context of a handler before it runs, such as the saga store of `Cat.Sagas`.
- When this is built, the module readme and `cat-add-dapper-handler` replace their safe order with the helper.
- A prototype of the helper of 2026-12-10 ran on LocalDB and PostgreSQL 17 with Entity Framework Core 10 on net10.0, with the outbox and inbox stores of the toolkit, and gave the same results on both. It used a stand-in session, simulated the failures with an interceptor, and claimed, marked and settled in the way of the receiver of messages. The receiver itself, the endpoint filter, the Aspire integrations, MySQL and net11.0 were not part of it.
- In the prototype a commit saved the Dapper row, the outbox message and the inbox mark together, also when Entity Framework Core had nothing of the work to save. A rollback, an exception and a retry before the commit left no partial or double rows. The context was usable afterwards.
- To check when built: the real session never disposes what it took over, and what it does with its own connection when it switches. The stand-in only showed one way, which keeps its own connection open.
- In the prototype a connection that dropped after the database committed made the retry run again, with two Dapper rows and two outbox messages. `ExecuteInTransactionAsync` with a `verifySucceeded` check gave one of each. It saves without accepting the changes, so the helper then has to call `ChangeTracker.AcceptAllChanges` after the commit. Without it the outbox message stayed unsaved in the context, the store warned that it was never saved, and a later save would add it again.
- In the prototype the context still tracked rows after the call. After a successful call that published, a second call threw. After a rolled back call, a later `SaveChanges` of the handler saved the outbox message of the work that was rolled back.
- The prototype used a check of its own on the result. The helper decides on the response instead, so the work and the receiver cannot disagree.
- The proof with the real receiver, the outbox and the inbox is part of the build, as its integration tests.

#### Integration tests
The way needs tests with the outbox and the inbox on SQL Server and PostgreSQL, for a commit and for a rollback.

#### Decided
- The session takes over the connection and the transaction of the context. Entity Framework Core starts and commits the transaction, so the inbox sees the commit, and `Cat.Dapper` stays free of Entity Framework Core. The owner decided this on 2026-12-10.
- A developer hands the transaction over with an extension on `ICatDbSession`, `UseTransaction`, backed by a new interface. A developer's own `ICatDbSession` keeps compiling, and the extension throws for one that does not implement the new interface. The owner decided this on 2026-12-10.
- A session that already opened its own connection switches to the new one when it has no transaction running, and throws when it has one. So a query before the shared transaction works. A write before the call is not part of that transaction, and the module readme says so. The owner decided this on 2026-12-10.
- A new bridge project, `Cat.Dapper.EFCore`, gives a developer one call, `ExecuteWithSessionAsync`, that runs the work inside the execution strategy of the context, so it works with and without retries. For each try it begins the transaction, hands it to the session, runs the work, saves, commits and releases the session. The owner decided this on 2026-12-10.
- The bridge project references `Cat.Dapper.Abstractions`, `Cat.Responses.Abstractions` and Entity Framework Core, not the outbox or the inbox, so it forces no other module on a developer. It targets `net10.0;net11.0`.
- The helper throws when the context already tracks something at the call, and clears the change tracker before each retry. Nothing is lost without an error, so a developer loads entities inside the block, or without tracking. The owner decided this on 2026-12-10.
- The module readme says that, and that the work has to be safe to run twice.
- The rule also holds behind the inbox filter, where the context of the request tracks the claim row. Such an endpoint sends a command, which gets a clean context, and the module readme says so. The helper stays free of the inbox. The owner decided this on 2026-12-10.
- Integration tests of the bridge project cover a forced retry on SQL Server and PostgreSQL. The inbox during a retry worked in the prototype.
- The work returns an `ICatResponse`, and the helper commits only when it succeeded. Otherwise it does not save, rolls back and still returns the response, so an inbox mark rolls back too. An exception also rolls back. There is no check argument, so a handler has one signal, the same one the receiver of messages settles the inbox on. Work that returns something else cannot use the helper. The owner decided this on 2026-12-10.
- The helper clears the change tracker after a rollback or an exception, so nothing that was rolled back is saved later. After a successful call it leaves the context as it is, so a second call in the same scope throws when the first one saved something. A handler has one call. The owner decided this on 2026-12-10.
- The helper does not check whether a commit that failed went through, so a connection that drops during a commit can run the work twice. The module readme already says that the work has to be safe to run twice. An overload can add a check later. The owner decided this on 2026-12-10.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 3-->

<!-- region start: Phase 4-->
## Phase 4

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
A developer pages a deep recursive query on SQL Server, because `QueryPagedAsync` takes SQL that ends with an `OPTION` clause.

#### Facts
Read on 2026-12-11.

- SQL Server stops a recursive query after 100 levels by default. The `MAXRECURSION` hint raises that, in the [`OPTION` clause](https://learn.microsoft.com/sql/t-sql/queries/hints-transact-sql-query?view=sql-server-ver17#arguments) at the end of the statement.
- `QueryPagedAsync` adds the order and the paging behind the SQL of the developer, and counts the rows with a derived table. So an `OPTION` clause ends up in the middle of both queries. `modules/Cat.Dapper/Cat.Dapper.SqlServer/SqlServerPagingExtensions.cs`.
- PostgreSQL has no counterpart. It has no `OPTION` clause, and its [documentation of recursive queries](https://www.postgresql.org/docs/17/queries-with.html) describes no depth limit. A query that never ends loops on.
- MySQL stops a recursive query after [1000 levels by default](https://dev.mysql.com/doc/refman/8.4/en/with.html), set by `cte_max_recursion_depth`. A `SET_VAR` hint [in a subquery is ignored with a warning](https://dev.mysql.com/doc/refman/8.4/en/optimizer-hints.html), and the count query puts the statement in a derived table. The two pages do not agree on whether this variable works in a hint at all. Not tried.

#### Decided
- The developer writes `OPTION (...)` at the end of the SQL, and the SQL Server helper moves it behind the paging, in the count query and in the page query. Other hints, such as `RECOMPILE`, work the same way. No signature changes, so the helpers of the three databases keep the same arguments. The owner decided this on 2026-12-11.

#### Notes for the build
- The SQL reader of the `WITH` split finds the clause. An `OPTION` inside brackets, quotes or a comment stays where it is.
- Integration tests page a recursive query deeper than 100 levels on SQL Server.
- The paging chapter of the module readme replaces the limit of 100 levels with the way to raise it.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 1-->
#### Question 1
How does a developer page a recursive query deeper than 1000 levels on MySQL?

- **Session setting:** the module readme says to run `SET SESSION cte_max_recursion_depth` on the session before the call. It costs a readme line and one integration test, and no code. The setting stays on the connection for the rest of the scope.
- **Move the hint:** the MySQL helper also puts a `SET_VAR` hint on the count query. It costs parsing and tests, and it only works when the variable is allowed in a hint, which needs a test first.
- **Name the limit only:** the readme says that MySQL stops at 1000 levels and gives no way around it. It costs nothing, and a developer has to find the setting alone.

Recommendation: Session setting. Both queries run on the one connection of the session, so the setting reaches them without any parsing.
<!-- region end: Question 1-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 4-->

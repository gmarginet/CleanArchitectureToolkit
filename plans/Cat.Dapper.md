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
- [Phase 1](#phase-1)
- [Phase 2](#phase-2)
- [Phase 3](#phase-3)
<!-- region end: Phases-->

<!-- region start: Phase 1-->
## Phase 1

**Kind:** fix

### Description
<!-- region start: PhaseDescription-->
Review of 2026-12-10 by the cat-internal-review-module skill.

#### Findings
Confirmed on SQL Server means a throwaway probe on LocalDB showed it. Docker was off during the review, so only finding 9 was run on PostgreSQL, later the same day, and no finding on MySQL. The paths start in `modules/Cat.Dapper/` unless they say otherwise.

1. `BulkInsertAsync` on SQL Server skips check constraints, foreign keys and triggers, stores a column default instead of a given null, and leaves the constraints untrusted. A database account with only `SELECT` and `INSERT` cannot use it on a table with a check or a trigger. `Cat.Dapper.SqlServer/SqlServerBulkExtensions.cs:286`. Confirmed on SQL Server.
2. The Dapper docs do not say that a Dapper handler stores no outbox message, or that its work and the inbox mark are saved apart. `modules/Cat.Dapper/README.md:219`, `claudeskills/skills/cat-add-dapper-handler/SKILL.md:21`, `modules/Cat.Outbox/Cat.Outbox.EFCore/EfCoreOutboxStore.cs:64`, `modules/Cat.Inbox/Cat.Inbox.EFCore/CatInboxInterceptor.cs:134`. Confirmed in the code.
3. `BulkInsertAsync` on SQL Server writes the value of a property into an identity column, so a new row gets id 0. Copying an identity column also needs `ALTER` on the table. `Cat.Dapper.SqlServer/SqlServerBulkExtensions.cs:286`, `modules/Cat.Dapper/README.md:307`. Confirmed on SQL Server.
4. `AddCatDapperSqlServer`, `AddCatDapperMySql` and `AddCatDapperPostgreSQL` replace a connection factory of the developer without a word. Line 21 of `Extensions/ServiceCollectionExtensions.cs` in `Cat.Dapper.SqlServer`, `Cat.Dapper.MySql` and `Cat.Dapper.PostgreSQL`, `modules/Cat.Dapper/README.md:128`. Confirmed.
5. The bulk operations cannot reach a column whose name differs from the property, and the module readme says they can. `Cat.Dapper/BulkColumns.cs:54`, `modules/Cat.Dapper/README.md:305` and line 306. Confirmed.
6. `BulkInsertAsync` on SQL Server matches column names with case, so a property `Id` does not reach a column `ID`. Merge does reach it. `Cat.Dapper.SqlServer/SqlServerBulkExtensions.cs:292`, `modules/Cat.Dapper/README.md:305`. Confirmed on SQL Server.
7. `BulkMergeAsync` inserts every property and has no column list, so it fails on a `rowversion` or identity column. The module readme says a column list can leave such a column out. `Cat.Dapper.SqlServer/SqlServerBulkExtensions.cs:238`, `Cat.Dapper.PostgreSQL/PostgreSQLBulkExtensions.cs:239`, `modules/Cat.Dapper/README.md:311`. Confirmed on SQL Server.
8. `QueryPagedAsync` fails on SQL that ends with a semicolon or a line comment, which a `.sql` file often does. Line 74 and 75 of the paging file in all three database projects, such as `Cat.Dapper.SqlServer/SqlServerPagingExtensions.cs:74`. Confirmed on SQL Server, the same code on the others.
9. `BulkMergeAsync` on PostgreSQL asks for the system column `xmax`, which a partitioned table refuses, so every merge into one fails. `Cat.Dapper.PostgreSQL/PostgreSQLBulkSql.cs:83`. Confirmed on PostgreSQL 17 with the statement alone, for an insert and for a conflict.
10. The skill `cat-add-dapper-handler` names a database option that the Dapper templates do not have, calls the SQL constant a property and does not name the database package to add. `claudeskills/skills/cat-add-dapper-handler/SKILL.md:16`, line 17 and line 26. Confirmed.
11. The module readme says the module has no tests of the SQL, names paging for two databases of three, and says a `DbContext` on the connection of the session shares the transaction without saying how. `modules/Cat.Dapper/README.md:249`, line 254 and line 332. Confirmed.
12. The PostgreSQL bulk operations choose the database type from the .NET type, so a `string` property cannot be written to a `jsonb` column. `Cat.Dapper.PostgreSQL/BulkRowSource.cs:93`. A probe of 2026-12-10 on PostgreSQL 17 with Npgsql 10.0.3 showed that `jsonb` fails with `unsupported jsonb version number`, that `json` and an enum type work, and that giving the type name `jsonb` to the writer fixes it.

#### Integration tests
A fix of bulk or paging code needs tests in `Cat.Dapper.SqlServer.IntegrationTests` and `Cat.Dapper.PostgreSQL.IntegrationTests`. A paging fix also needs `Cat.Dapper.MySql.IntegrationTests`.

#### Notes for the build
- Every bulk breaking change is named in its commit message, because the release notes are built from them.
- Check whether a `rowversion` or computed column that is not a key also has to stay out of the temporary table of update and merge. The decision on the copy options does not cover which columns it holds.
- The paging reader needs test cases for dollar quotes and nested block comments of PostgreSQL, and for backticks and backslash escapes of MySQL. The probe script of the split skipped them.
- The identity rule is about writes into the target table. The temporary table of update, delete and merge copies the identity property of the target, `Cat.Dapper.SqlServer/SqlServerBulkSql.cs:53`, so that copy keeps `KeepIdentity`. Without it the keys get new numbers and the join hits other rows without an error. One method does both copies today, `Cat.Dapper.SqlServer/SqlServerBulkExtensions.cs:286`.
- On PostgreSQL the temporary table has no identity, and its `COPY` still includes an identity key.
- A leading `WITH` fails in `QueryPagedAsync` on SQL Server, because the count query wraps the SQL in a derived table. A probe on LocalDB of 2026-12-10 confirmed it. The module readme says it with the rest of what paging takes.

#### Decided
- `BulkInsertAsync` on SQL Server copies into the target table with `CheckConstraints`, `FireTriggers` and `KeepNulls`, in both overloads. It then behaves like a normal insert, and an account with only `SELECT` and `INSERT` can use it also on a table with an identity column. The owner decided this on 2026-12-10.
- After an upgrade, inserts are slower, a bad row throws, triggers run, and a null for a `NOT NULL` column with a default throws. A column list without that column gives the default.
- The copy to the temporary table of update, delete and merge stays as it is.
- Integration tests cover constraints, triggers, null values and such an account. On PostgreSQL they confirm that `COPY` checks constraints and runs triggers.
- Microsoft Learn describes the same rule for [bulk imports](https://learn.microsoft.com/sql/t-sql/statements/bulk-insert-transact-sql#security): without these options, a table with a constraint or a trigger needs `ALTER TABLE`. A probe on LocalDB of 2026-12-10 confirmed the three options for such an account.
- The database always sets an identity column. A bulk operation never writes one, and a value in the property is not used. The owner decided this on 2026-12-10.
- On SQL Server, both overloads of the insert copy into the target table without `KeepIdentity`. A probe on LocalDB of 2026-12-10 showed that the database then numbers the rows, also when the identity column is mapped, for an account with only `SELECT` and `INSERT`.
- After an upgrade, a developer who copies rows with their ids, such as between two databases, gets new ids without an error, and writes own SQL to keep them. The module readme and the release notes say so.
- The PostgreSQL insert has to leave identity columns out of the `COPY`, because `COPY` [writes a given value](https://www.postgresql.org/docs/current/sql-copy.html) into an identity column. A test confirms this.
- `AddCatDapperSqlServer`, `AddCatDapperMySql` and `AddCatDapperPostgreSQL` throw when a connection factory is already registered. A developer with an own factory calls `AddCatDapperModule`. The XML docs and the module readme say so. The owner decided this on 2026-12-10.
- After an upgrade, a setup that registers a factory twice, such as a test host with a test database, stops at start and registers its own factory instead.
- The bulk operations follow the mapping rules that Dapper uses for queries, on SQL Server and PostgreSQL. Each call reads the column names of the target table and asks `SqlMapper.GetTypeMap` which property belongs to a column, so `MatchNamesWithUnderscores` and a custom type map count for both. No attributes and no new arguments. The owner decided this on 2026-12-10.
- Dapper only maps a property with a setter. For another one, such as a property of an anonymous type, the bulk operations match by name without case, and follow `MatchNamesWithUnderscores`. A probe of 2026-12-10 with Dapper 2.1.89 showed that the type map returns nothing for such a property.
- A column list accepts a column name or a property name. A column that differs only in case matches on every operation, also on the SQL Server insert.
- A bulk operation throws when a property it would write or use as a key matches no column of the target, so a misspelled property fails loudly. The owner decided this on 2026-12-10.
- For a row class with an extra property, such as a total, a developer leaves it out with the column list of the insert or the update. A merge inserts every property, so it needs a row class without it.
- A bulk insert, update or merge never writes a column that the database fills: identity, `rowversion` and computed or generated columns. The operation skips them by itself, from the column information it reads of the target table. There is no insert column list on merge. To leave out another column, such as one with a default, a developer uses a row class without it. The owner decided this on 2026-12-10.
- A merge on an identity key updates the rows that match and inserts the others, and the database numbers them.
- The PostgreSQL merge uses `INSERT ... ON CONFLICT`, so with an identity key left out of the insert no row would ever conflict. That case needs other SQL, `modules/Cat.Dapper/Cat.Dapper.PostgreSQL/PostgreSQLBulkSql.cs:80`.
- Integration tests cover each of these columns, and a merge on an identity key, on SQL Server and PostgreSQL.
- A semicolon at the end of the SQL is only removed in `QueryPagedAsync`, on all three databases. To reach it, paging also removes the comments at the end of its own copy of the SQL, and it leaves text in quotes alone. The owner decided this on 2026-12-10.
- `Cat.Dapper.SqlFiles` keeps the comments, so a constant is the text of its file. Comments such as `/*+` hold hints that run. The owner decided this on 2026-12-10.
- The PostgreSQL merge counts inserts and updates in another way on a partitioned table, and keeps `xmax` for other tables. The column read of the call tells whether the table is partitioned. On a partitioned table the counts can be off when another transaction writes the same key. An integration test covers it. The owner decided this on 2026-12-10.
- `cat-add-dapper-handler` is corrected: the Dapper templates have no database option, the generator makes a `const string`, and the database package is added too. The owner decided this on 2026-12-10.
- The module readme names the integration tests and `Cat.IntegrationTesting`, and its paging chapter adds PostgreSQL and says that paging takes one `SELECT` without its own `ORDER BY`. The sentence about sharing a transaction with Entity Framework Core goes, and phase 3 documents the tested way. The owner decided this on 2026-12-10.
- A PostgreSQL `serial` column counts as an identity column. The column read recognizes a column that gets its default from its own sequence, and a test covers it. The owner decided this on 2026-12-10.
- The module readme and `cat-add-dapper-handler` say what the outbox and the inbox do with a Dapper handler, and the safe order until phase 3 is built: commit the Dapper work first, then send and save the context, and make the handler safe to run twice. The work, the message and the mark are then not atomic. The owner decided on 2026-12-10 to also give a tested way to make them atomic, in phase 3.
- The PostgreSQL bulk operations take the type of a `jsonb` column from the column read, so a `string` property is written to it. No attributes and no new arguments. Integration tests cover insert, update and merge. The owner decided this on 2026-12-10.
- A `jsonb` column needs tests in `Cat.Dapper.PostgreSQL.IntegrationTests`. SQL Server keeps JSON in a text column, so it likely needs no counterpart, to check with a test.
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
Review of 2026-12-10 by the cat-internal-review-module skill.

#### Needs
- [Phase 1](#phase-1), for the reader of the paging helpers that the split extends.

#### Findings
1. The methods of `CatDbSessionExtensions` and `QueryPagedAsync` take no timeout, so a slow report or stored procedure stops at the default of the driver. The bulk operations do take one. `modules/Cat.Dapper/Cat.Dapper/CatDbSessionExtensions.cs:120`. Confirmed.

#### Integration tests
A timeout needs a test on each of the three databases.

#### Decided
- The methods of `CatDbSessionExtensions` and `QueryPagedAsync` get an optional `timeoutSeconds` argument, as the bulk operations have. The owner decided this on 2026-12-10.
- After an upgrade, an assembly built against the old version has to be compiled again. The commit message says so, because the release notes are built from it.
- `timeoutSeconds` goes after the `CancellationToken`, so no source code changes. The order differs from the bulk operations, and a developer passes the timeout by name. The owner decided this on 2026-12-10.
- `QueryPagedAsync` supports SQL with a leading `WITH`, on all three databases, with one statement and no extra argument. It splits the SQL itself and puts the `WITH` part in front of the count query and of the page query. The owner decided this on 2026-12-10.
- The split is after the first closing bracket at the outer level, behind the leading `WITH`, that is not followed by `,` or `AS`. A script of 2026-12-10 split this way with two named queries, a column list, a recursive query and brackets inside strings and comments. The same reader removes the comments and the semicolon at the end, and it knows the quoting of its database.
- PostgreSQL allows a `SEARCH` and a `CYCLE` clause between a named query and the rest, so the split skips `SEARCH` up to the name after `SET`, and `CYCLE` up to the name after `USING`. A probe of 2026-12-10 on PostgreSQL 17 showed that the split without this gives a syntax error, and that with it the count and the page query work, also with `TO` and `DEFAULT` and with a second named query after both clauses.
- Integration tests cover paging with `WITH` on the three databases, also a statement the split gets wrong, which the database has to refuse. The module readme drops the limit that phase 1 writes down.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 2-->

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
- When this is built, the module readme and `cat-add-dapper-handler` replace the safe order of phase 1 with the helper.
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

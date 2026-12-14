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
- [Phase 4](#phase-4)
<!-- region end: Phases-->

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
- On MySQL the module readme says to run `SET SESSION cte_max_recursion_depth` on the session before the call, for a query deeper than 1000 levels. Both queries run on the one connection of the session, so the helper stays as it is. The owner decided this on 2026-12-11.

#### Notes for the build
- The SQL reader of the `WITH` split finds the clause. An `OPTION` inside brackets, quotes or a comment stays where it is.
- Integration tests page a recursive query deeper than 100 levels on SQL Server, and deeper than 1000 levels on MySQL after the session setting.
- The module readme also says that the setting stays on the connection for the rest of the scope.
- The paging chapter of the module readme replaces the limit of 100 levels with the way to raise it.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 4-->

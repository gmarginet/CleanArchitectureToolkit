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

# Plans for `Cat.Upgrades` <!-- omit in toc -->  

<!-- region start: FirstStableVersion-->
**First stable version:** not reached
<!-- region end: FirstStableVersion-->

## Table of contents <!-- omit in toc -->  
<!-- region start: Phases-->
<!-- no toc -->
- [Phase 1](#phase-1)
- [Phase 2](#phase-2)
- [Phase 3](#phase-3)
- [Phase 4](#phase-4)
<!-- region end: Phases-->

<!-- region start: Phase 1-->
## Phase 1

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
Move the small major versions up: `SequentialGuid` 6.2.0 to 7.0.0 and `Scalar.AspNetCore` 2.21.0 to 3.5.0.

#### Decided
- The unused `Swashbuckle.AspNetCore.SwaggerUI` line is removed from `Directory.Packages.props`, and not upgraded.

#### Facts
Checked on 2026-12-10.

- `SequentialGuid` 7.0.0 drops its `net8.0`, `net9.0` and `net462` builds and adds `net472`. The `netstandard2.0` build stays.
- `Cat.EFCore.Entities.SqlServer` and `Cat.EFCore.Entities.PostgreSQL` reference it, so developers get the new major through the modules.
- A developer on .NET 8 or .NET 9 who calls `SequentialGuid` directly loses the APIs that only the modern builds have. Both versions reached end of support on November 10, 2026.
- `Scalar.AspNetCore` 3.0.0 drops .NET 8 and .NET 9. The changelog names no other major change. Only the demo services use it.
- `Directory.Packages.props` lists `Swashbuckle.AspNetCore.SwaggerUI` 10.3.1, and no project references it.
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
Move the AppHost of the demo and of the system template from Aspire 13.6.5 to 17, with `CommunityToolkit.Aspire.Hosting.SqlDatabaseProjects` 17.0.0.

#### Decided
- The demo and the system template move to Aspire 17. The AppHost then needs the Aspire CLI bundle, so a developer installs the Aspire CLI before the first run. The readmes name that step.
- This phase upgrades the versions only. It keeps `Aspire.AppHost.Sdk` and suppresses `ASPIRE012`. [Phase 4](#phase-4) moves off the SDK.

#### Facts
Read on 2026-12-10 on [aspire.dev](https://aspire.dev/whats-new/aspire-17/).

- Aspire 17.0 needs .NET 10 or later.
- C# AppHosts need the Aspire CLI bundle. A project that sets `AspireUseCliBundle` to anything but `true` fails with the error `ASPIRE013`, and the error cannot be suppressed.
- Both AppHosts run without the bundle today, on purpose, so `dotnet run` needs no extra tool. Their project files suppress `ASPIRE010` for it. Check whether `dotnet run` and the build on GitHub work without the CLI installed. The documentation did not say.
- `Aspire.AppHost.Sdk` is deprecated and gives the warning `ASPIRE012`. It still works. The new shape is `Microsoft.NET.Sdk` with `Aspire.Hosting.Dotnet` and `AddDotnetProject` in place of `AddProject`.
- A required parameter no longer accepts an empty value. The demo has the parameter `payment-provider-api-key`.
- The SQL Server dashboard REPL uses another `sqlcmd` path, and several default container images move up.
- The release notes of the Community Toolkit list no breaking change for SQL database projects.

#### Checks
- Both AppHosts start and every resource is healthy.
- A system from `cat-system` builds and starts.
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
Move to `Microsoft.Data.SqlClient` 8.0.0.

#### Decided
- The toolkit does not support out-of-support runtimes, such as .NET 8 and .NET 9.
- Every project asks for `Microsoft.Data.SqlClient` 8.0, with one version in `Directory.Packages.props`.
- The target frameworks stay, so the SQL Server projects keep `netstandard2.0`.
- The module readmes of the SQL Server projects say that they need .NET 10 or later, or a supported version of .NET Framework.

#### Facts
Read on 2026-12-10 on [Microsoft Learn](https://learn.microsoft.com/sql/connect/ado-net/microsoft-data-sql-client-release-notes).

- Version 8.0 needs .NET 10 or later on modern .NET. A .NET 8 or .NET 9 application restores and builds against it with no warning, and then fails at run time with `PlatformNotSupportedException`.
- .NET 8 and .NET 9 reached end of support on November 10, 2026. No readme of the toolkit says that it supports them. The module projects target `netstandard2.0` where they can.
- `Cat.Dapper.SqlServer`, `Cat.Db.Errors.SqlServer` and `Cat.IntegrationTesting.SqlServer` target `netstandard2.0` and reference the package. `Cat.Sql.Cdc` references it too.
- `MultiSubnetFailover` defaults to `true`, and the wait for a pooled connection counts against `Connect Timeout`.
- Version 8.0 is a Standard Term Support release, as 7.1 is. The [support lifecycle](https://learn.microsoft.com/sql/connect/ado-net/sqlclient-driver-support-lifecycle) ends 7.1 on February 26, 2027. The Long Term Support line is 6.1, until August 14, 2028.
- The version a module asks for is a minimum. A developer can reference a newer one in their application.
- EF Core SqlServer 11.0.1 needs 7.1.2 or later.
- PostgreSQL code does not use this package, so there is no counterpart to plan.

#### Checks
- Run the SQL Server integration tests with `dotnet cake --target=IntegrationTest`. They also have to prove that 8.0 works with EF Core 10 and EF Core 11.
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
Move the AppHost of the demo and of the system template off the deprecated `Aspire.AppHost.Sdk`.

#### Needs
- [Phase 2](#phase-2), which moves both AppHosts to Aspire 17.

#### Facts
Read on 2026-12-10 on [aspire.dev](https://aspire.dev/diagnostics/aspire012/).

- The new shape is `Microsoft.NET.Sdk` with a reference to `Aspire.Hosting.AppHost` and `Aspire.Hosting.Dotnet`.
- C# services move from `AddProject` to `AddDotnetProject`.
- The new shape no longer generates the `Projects` classes by itself. `AddSqlProject` reads that class for the Inventory database. Check that the SQL project still works before the rest of the change.
- The suppression of `ASPIRE012` from phase 2 goes with this phase.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 4-->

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

# Plans for `Cat.EventProcessor` <!-- omit in toc -->  

<!-- region start: FirstStableVersion-->
**First stable version:** reached
<!-- region end: FirstStableVersion-->

## Table of contents <!-- omit in toc -->  
<!-- region start: Phases-->
<!-- no toc -->
- [Phase 1](#phase-1)
<!-- region end: Phases-->

<!-- region start: Phase 1-->
## Phase 1

**Kind:** fix

### Description
<!-- region start: PhaseDescription-->
A problem in a background loop must not cut the API traffic of a service by default. The phase covers the health checks of `Cat.EventProcessor`, `Cat.Sql.Cdc` and `Cat.Scheduling`.

The reason: a gateway that leaves out an instance that answers `503`, such as the one of `Cat.Api.Gateway` on `/health`, drops the instance when one check is `Unhealthy`. `Degraded` still answers `200`.

#### Decided
The owner decided this on 2026-12-03.
- `AddCatEventProcessorHealthCheck`, `AddCatSqlCdcHealthCheck` and `AddCatSchedulingHealthCheck` get optional `failureStatus` and `tags` parameters.
- The checks of `Cat.EventProcessor` and `Cat.Sql.Cdc` report `Degraded` by default, as the check of the scheduler does. A developer can ask for `Unhealthy`, such as for a host that only runs workers.
- The module readmes get upgrade notes.
- The skills `cat-add-cdc`, `cat-add-message-handler` and `cat-add-job` follow.

#### Today

| Check | `Unhealthy` | `Degraded` |
|---|---|---|
| `Cat.EventProcessor` | A listener stopped, or a queue or subscription is missing or cannot be read | An error in the last minute |
| `Cat.Sql.Cdc` | A table stopped reading, or waits on a change that keeps failing | The last poll of a table failed |
| `Cat.Scheduling` | Never | A job is late, or the store cannot be read |

The three extension methods only take a `name`.

#### Facts to keep in mind
- A `failureStatus` of a registration applies only when a check throws or returns `context.Registration.FailureStatus`. It does not change a result that a check returns itself. See [Create health checks](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-11.0#create-health-checks) on Microsoft Learn. All three checks return their status themselves, so the checks change too.
- `AddCheck` reports `Unhealthy` for a `failureStatus` of `null`. The new default has to be passed to it.
- The unit tests of `Cat.EventProcessor` and `Cat.Sql.Cdc` call a check with an empty `HealthCheckContext`, which has no registration. They need one when a check reads it.

#### What changes
- **Code:** the three checks and their three extension methods. The XML docs of the scheduler say that its check is never `Unhealthy`.
- **Module readmes:** the health check chapters of the three modules, and an upgrade note in each. A developer who relies on `Unhealthy` today gets `200` after the upgrade and has to ask for it.
- **Unit tests:** the tests of the three checks. New tests cover the default, `Unhealthy` on request and the tags.
- **Developer skills:** `cat-add-cdc` names a health check. To check: what `cat-add-message-handler` and `cat-add-job` need, because they name none today. A changed skill needs a new version of the plugin.
- **Templates:** to check: `ServiceName.Api/Extensions/MessageHandlerExtensions.cs` of the service template calls `AddCatEventProcessorHealthCheck` and gets the new default.
- **Demo:** the services that add these checks get the new default.
- **Database:** no database code changes, so there is no PostgreSQL part and no integration test.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 1-->
#### Question 1
Which results of a check follow `failureStatus`?

- **Only the real failures:** the results that are `Unhealthy` today follow it, and the passing problems stay `Degraded`. Asking for `Unhealthy` gives back the behavior of today. The two kinds of result have to stay apart in the code and the readme.
- **Every result that is not healthy:** one rule that is easy to explain. With `Unhealthy`, one error in the last minute or one failed poll also takes the instance out.

Recommendation: Only the real failures. A passing problem that heals by itself should not cut traffic.
<!-- region end: Question 1-->
<!-- region start: Question 2-->
#### Question 2
What does `failureStatus` do in the check of the scheduler? It is never `Unhealthy` today, because the store is shared and every instance would answer `503` at once.

- **Late jobs only:** a late job follows `failureStatus`, and a store that cannot be read stays `Degraded`. A developer can get an `Unhealthy` check on a host that only runs workers. On an API host, asking for it can take every instance out at once.
- **Late jobs and the store:** both follow `failureStatus`. It is one rule, but a short database problem then takes every instance out.
- **Nothing becomes unhealthy:** the check takes the parameter but caps it at `Degraded`. It is safe, but a parameter that ignores a value surprises a developer.

Recommendation: Late jobs only. The default stays safe, and a developer who asks for `Unhealthy` gets it for the problem the check is made for.
<!-- region end: Question 2-->
<!-- region start: Question 3-->
#### Question 3
Do health checks that CAT gets later follow the same shape, with `name`, `failureStatus` and `tags`? Today there are only these three.

- **Write it down as a rule:** add it to the review checklist, so a new check is held to it. It costs one line to keep up to date.
- **Decide per check:** no rule to maintain, but a later check can come out different.

Recommendation: Write it down as a rule. A developer then expects the same parameters on every check.
<!-- region end: Question 3-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

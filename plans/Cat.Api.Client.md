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

# Plans for `Cat.Api.Client` <!-- omit in toc -->  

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
A call to another service keeps the meaning of its status, so a failure that never goes away is not tried again.

#### Findings
Found on 2026-12-10 by reading the code. No call was run. The paths start in `modules/`.

1. `CatApiCall` turns every status other than 400, 401, 403, 404 and 409 into `InternalServerError`. `Cat.Api.Client/Cat.Api.Client/CatApiCall.cs`, `Cat.Api.Client/README.md:261`.
2. The default retry rules try an `InternalServerError` again, a job does too, and the message receiver abandons the message, so the bus delivers it again. `Cat.Resilience/Cat.Resilience.Commands/CatRetryRule.cs:14`, `Cat.Scheduling/Cat.Scheduling/CatJobRunner.cs:119`, `Cat.EventProcessor/Cat.EventProcessor/CatFailureTable.cs:79`. So a status that never goes away, such as 422, is handled as a cause that may go away.
3. The toolkit answers such statuses itself. The API gateway answers 413 for a body that is too large, `Cat.Api.Gateway/Cat.Api.Gateway/Middleware/RequestLimitsMiddleware.cs:28`, and a minimal API endpoint that reads a body can answer 415, `Cat.Minimal.Api/Cat.Minimal.Api/CatEndpointRouteBuilderExtensions.cs:455`.
4. The rate limiter of the API gateway answers 429, `Cat.Api.Gateway/Cat.Api.Gateway/CatApiGatewayExtensions.cs:170`. Today that call is tried again only because of finding 1, and a fix has to keep it that way.

#### Notes for the build
- New response types are planned apart, in [Cat.Responses](./Cat.Responses.md#phase-1). That phase maps a new type in `CatApiCall` too.
- The commit message names the change, because a developer who retries or tests on `InternalServerError` sees another type after an upgrade.
- Unit tests in `tests/Cat.Api.Client.Tests/CatApiCallTests.cs` cover each status. The module has no database code, so it needs no integration tests.
- The table in the module readme and the XML docs of `CatApiCall` say the same as the code.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 1-->
#### Question 1
What does the client make of a 4xx status that has no response type, such as 413, 415 or 422?

- **`BadRequest`, except 408 and 429, which stay `InternalServerError`.** Such a failure is not tried again, and a message goes to the dead letter queue at once. A 408 and a 429 are still tried again. A service that passes the response on answers 400, also when the cause is a mistake between the two services.
- **Keep every one of them `InternalServerError`, and write down why.** No change for anyone. A call that can never succeed is tried again.

Recommendation: the first. A 4xx says that the same request fails again, and 408 and 429 are the exceptions that say to try later.
<!-- region end: Question 1-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

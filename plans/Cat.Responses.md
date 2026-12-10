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

# Plans for `Cat.Responses` <!-- omit in toc -->  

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

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
A handler can say more than the response types of today, mainly that the caller has to try again later. `CatResponseType` has `BadRequest`, `NotFound`, `Conflict`, `Unauthorized`, `Forbidden` and `InternalServerError` as failures. The success types look complete.

#### Facts
Read in the code on 2026-12-10. The paths start in `modules/`.

- A handler that knows that something it depends on is down, or that a quota is used up, can only answer `InternalServerError` or a type that does not fit.
- A new type that no other module knows is handled as a failure that never goes away: the receiver dead letters the message, the retry rules do not try it again, and a job stops. `Cat.EventProcessor/Cat.EventProcessor/CatFailureTable.cs:79`, `Cat.Resilience/Cat.Resilience.Commands/CatRetryRule.cs:14`, `Cat.Scheduling/Cat.Scheduling/CatJobRunner.cs:119`.
- A `switch` of a developer on the type that throws for an unknown one throws for a new type. `ToHttpStatusCode` of `Cat.Minimal.Api` is written that way.

#### Notes for the build
A new type is handled in each of these places, in one phase:
- `CatResponseType` and the factories of `CatResponse`, with a value, without one and in `CatResponse.List`.
- `ToHttpStatusCode` and `ToTitle` in `Cat.Minimal.Api/Cat.Minimal.Api/Extensions/CatResponseTypeExtensions.cs`, and the OpenAPI responses.
- `CatApiCall` of `Cat.Api.Client`, so the type survives a call between services. What it does with other statuses is in [Cat.Api.Client](./Cat.Api.Client.md#phase-1).
- The retry rules of `Cat.Resilience` for commands and queries, `CatFailureTable` and `CatJobRunner`.
- `CatIs` and `CachedQueryResponse` of `Cat.Caching`, to check. The cache throws for an outcome it does not know.
- The module readmes of Responses, Minimal.Api, Api.Client, Commands, Queries, ServiceRequests, Resilience, Scheduling and EventProcessor, and the skills in `claudeskills/`.
- The commit message names the new types, because a `switch` of a developer can throw for them.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 1-->
#### Question 1
Which failure types are added?

- **`ServiceUnavailable` (503) and `TooManyRequests` (429).** Both say to try again later, which no type says today. Every place of the build notes changes.
- **Those two and `UnprocessableContent` (422).** Common in other APIs. A developer then has two ways to say that a request is not valid.
- **None.** No work. A handler keeps using `InternalServerError`.

Recommendation: the first. Each of the two changes what a caller does, and 422 only adds a choice.
<!-- region end: Question 1-->
<!-- region start: Question 2-->
#### Question 2
Are the new types tried again by default?

- **Yes.** The retry rules and a job try them again, and the receiver abandons the message. A caller gets at least what an `InternalServerError` gets today. A bus delivers an abandoned message again soon, so a quota can be hit until the message goes to the dead letter queue.
- **No, a developer opts in.** Nothing hammers a service that asks for a pause. A message is dead lettered at the first answer, which is worse than today.

Recommendation: the first. Losing a message to the dead letter queue for a short outage is the worse surprise.
<!-- region end: Question 2-->
<!-- region start: Question 3-->
#### Question 3
Does a response carry how long to wait?

- **Not now.** The response stays as it is. The HTTP answer has no `Retry-After` header, and a caller picks its own pause.
- **Yes, an optional retry after time.** The minimal API sets the header and the client reads it. A new member on the response, and the retries have to respect it.

Recommendation: the first. It can be added later, and it touches far more than a type.
<!-- region end: Question 3-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

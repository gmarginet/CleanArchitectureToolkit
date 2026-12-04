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

# Plans for `Cat.ServiceRequests` <!-- omit in toc -->  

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
The owner decided this phase on 2026-12-04, in a check of every registration that connects two modules.

#### Why
- `AddCatValidatorsModule` of `Cat.Validators` registers the validators. Only the validation decorator of `Cat.ServiceRequests.Decorators.Validation` runs them before a handler, and a developer adds it with `AddCatServiceRequestsModuleValidationDecorator`.
- A developer who writes `TodoSaveRequestValidator : ICatValidator<TodoSaveRequest>` and forgets the decorator gets every request in the handler unchecked, and nothing says so.
- The `cat-service` template (`Program.cs:35` and `:70`) and every demo service register both, so only a service set up by hand can miss it.
- `Cat.ServiceRequests` doesn't reference `Cat.Validators`, and a developer may validate by hand, so a validator without the decorator isn't always a mistake.

#### Decided
- **A warning on the first request of a type** (owner on 2026-12-04).
  - `Cat.ServiceRequests` logs a warning once per request type when a validator for that type is registered and no validation decorator runs. Example: "`TodoSaveRequest` has a validator, but no validation decorator runs it".
  - Without a reference, the check finds `ICatValidator<>` and the validation decorator by type name. A unit test pins both names, so a rename fails the build of CAT.
  - It's a warning and not an error, because validating by hand is a fair choice. The module readme says how to read it.
- **The `Cat.Validators` readme names the decorator up front** (owner on 2026-12-04). The chapter "Register the module" (line 103) says that service requests need the validation decorator too, instead of only at the end (line 486).

#### Documents
- The `Cat.ServiceRequests` readme: the validation decorator and the warning.
- The `Cat.Validators` readme: the chapter "Register the module".

#### Tests
- Unit tests: a validator without the decorator logs the warning once, a validator with the decorator logs nothing, and a request without a validator logs nothing.
- A unit test that pins the two type names.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 1-->

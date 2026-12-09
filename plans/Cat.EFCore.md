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
- [Phase 3](#phase-3)
<!-- region end: Phases-->

<!-- region start: Phase 3-->
## Phase 3

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
The database first scaffold template (`CodeTemplates/EFCore/EntityType.t4`, built in the old phase 2) does not recognize a temporal table. It scaffolds it as a plain table, and the module readme and the `cat-add-entity` skill tell the developer to derive it from `CatTemporalEntityBase` by hand. A re-scaffold with `--force` then drops that edit.

#### Decided
- The SQL Server template recognizes a temporal table and derives the entity from `CatTemporalEntityBase` (owner on 2026-12-09).
- SQL Server only. PostgreSQL has no temporal tables, so `EntityType.PostgreSQL.t4` stays as it is.
- Tests: the scaffold integration test on SQL Server gets a temporal table, checks the base class and saves an entity.
- Afterwards the module readme (`### Database first`), the readme of the service template and the `cat-add-entity` skill lose the by hand note.

#### Facts to check
- `CatTemporalEntityBase` has the period properties `ValidFrom` and `ValidUntil` on `net11.0` only. On `net10.0` they are shadow properties.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 20-->
#### Question 20
How does the template skip the period columns on `net10.0`, where the base class has no `ValidFrom` and `ValidUntil` properties but the scaffold still finds both columns?
- Skip them when the entity is temporal, on both frameworks. The scaffolded context keeps them as period properties in its `ToTable` call. This costs nothing extra to write, and the scaffolded class never holds them.
- Keep them as properties on `net10.0`. This duplicates what the base class gives on `net11.0` and does not compile there.

Recommendation: skip them when the entity is temporal. It is the same class on both frameworks. Check that the scaffolded context compiles with the base class on `net10.0`.
<!-- region end: Question 20-->

<!-- region start: Question 21-->
#### Question 21
How does the template see that a table is temporal?
- Read the annotation that the SQL Server provider puts on the entity type, such as `SqlServer:IsTemporal`. It follows what the provider scaffolds, so no extra query is needed.
- Check the period column names `ValidFrom` and `ValidUntil` only. This guesses, and a table with such columns that is not temporal gets the wrong base class.

Recommendation: read the annotation. Confirm the exact annotation name against a scaffold during the build.
<!-- region end: Question 21-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 3-->

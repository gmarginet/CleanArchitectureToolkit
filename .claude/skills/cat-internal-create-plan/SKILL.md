---
name: cat-internal-create-plan
description: Create, build and update a plan in plans/, with its phases and open questions. Use when a plan is created, a phase is built, the owner answers an open question, or after the plan template changed.
argument-hint: "[create|build|answer|update] [plan name]"
---

# Plans

A plan describes what we are going to build in phases, with the open questions per phase. This skill creates plans, keeps them up to date and builds their phases.

Load the `cat-internal-template-concepts` skill first. It explains regions, templates and placeholders.

## Files
- [plan.template.md](plan.template.md): the start of every new plan. Copy it as it is and replace the placeholders.
- [plan.parts.template.md](plan.parts.template.md): the small templates, such as a phase and a question. Read it when you add one of them.
- The header comes from the `cat-internal-create-header` skill.

## Creating a plan
1. Check that no plan exists yet. Check the name against the folders in `modules/`, the files in `plans/` and the repo overview table of the readme.
2. Read the sources, see [Where the facts come from](#where-the-facts-come-from). Search them for the module name and its idea.
3. Copy `plan.template.md` to `plans/<PlanName>.md`. The plan file is named after the plan, such as `Cat.Localizations.md` or `Cat.Demo.md`.
4. Replace `[[PlanName]]`.
5. Fill the `Header` region by following the `cat-internal-create-header` skill.
6. Add phase 1 with the `Phase` template, at the end of the file, and its `PhaseListLine` in the `Phases` region. Put what you found in the `PhaseDescription` region and the unknowns in numbered open questions.
7. Link the plan from the readme, see [Where a module plan is linked](#where-a-module-plan-is-linked).
8. Run the `cat-internal-verify-docs` skill.

## Which plans exist
- `Cat.Demo.md` is the plan of the demo, when the demo has planned work. A tooling item gets a plan named after it, such as `Cat.Templates.md`, when it has planned work.
- Every future module has a plan named after the module, such as `Cat.Localizations.md`. An existing module gets one too when it has future work.

## Rules for the content
- `Decided` in a phase description holds only what the owner decided, or what the existing docs state. Name the document when it comes from one. Everything else is an open question. Never invent a decision.
- Facts in the description come from documents and code that you read. Do not add facts you did not check. Mark a guess as something to check.
- One decision per open question, answerable in a sentence. Put the blocking questions first.
- When a question or a sub question offers options, write the options as a list. Ask the question first, then give one bullet per option, each with a short label and what it costs. Never run the options together in a sentence. Always end with a line that starts with "Recommendation:", which names the option Claude recommends and says why. Claude always has one when it offers options. The owner still decides.
- A phase that depends on another phase or plan names it in a `#### Needs` chapter of its description. Every need that points to a phase of another plan links to that phase, such as `Cat.Localizations.md#phase-1`, also when the plan has only one phase. A phase that does not exist yet is created first. List only what is not built yet. Something that is already built is not a need, and a need goes when its phase is built and removed. A phase without needs has no `Needs` chapter. Write only the needs that exist. The `Phases` column of the readme ranks the phases by these needs, see the `cat-internal-create-readme` skill.
- Open questions live only in the plan. When Claude adds, answers or moves questions, the reply names the plan and the question numbers, such as "Cat.Dapper.md: closed 4, new sub question 7.1". It never repeats the text or the options of a question.
- A phase with SQL Server code also plans its PostgreSQL counterpart. When PostgreSQL has no such feature, the phase says so. When that is not clear, it is an open question.
- A phase with database code names the integration tests it needs in `integrationtests/`, for each database it supports.
- A plan never says a module "will" exist in a certain version or on a date. It only says what is decided.
- Follow the style rules in CLAUDE.md.

## Where the facts come from
Read these before you write, and search them for the module name:
- the readme: the application architecture, the service project structure and the module tables,
- the other plans in `plans/`,
- the readmes of the existing modules that the plan touches,
- the demo code in `demo/` and `demo/README.md`, with the Roslyn tools for symbols and references.

## Where a module plan is linked
Every plan is linked from the readme, and from nowhere else. A plan without a row is the exception, see the last point.
- Every plan has a row in the repo overview table of the readme. The plan file is the name of the row plus `.md`, such as `Cat.Demo.md` for the row `Cat.Demo`.
- An item that is not built yet has the New badge. A built item with a plan has the Bug Fixing badge when a phase has the kind `fix`. Otherwise it has the Building badge, or the Extending badge when its first stable version is reached (see the `FirstStableVersion` region). The `cat-internal-create-readme` skill covers the table and the badges.
- A change to a plan, an answered open question and a finished build can change the lines of the `Phases` column in the repo overview. Recalculate them with the `cat-internal-create-readme` skill.
- When a future module is started with the `cat-internal-create-module` skill, its row changes from New to Building and gets a Readme badge and a Read more link to the module readme.
- Keep the plan until the module has done everything in it and the owner agrees that it can go. When the plan goes, remove its link from the readme too.
- A module readme never links to the plan. Only the readme does. A module readme grows until it holds everything about how the module works and how to use it, so the plan can be removed.
- The `cat-internal-verify-docs` skill checks that every plan has exactly one row in the repo overview.
- One exception: a plan that covers the whole repository and not one item has no row. The owner decides this. The plan says so with the line `<!-- no overview row-->` in its `TemplateSkill` region, and the readme does not link it. Its phases have no priority number. The plan is built first, and every phase in the repo overview waits until it is built. Other plans link to its phases in a `Needs` chapter as usual.

## Keeping the other documents in step
Use this when an answer or a decision changes more than one plan, and when a module is renamed, merged or dropped.
1. Search every plan, the readme, `demo/README.md` and the module readmes for the module name and for the topic. Use `git grep --untracked -l`, without the generated `namespaces` pages.
2. Fix what no longer matches. A single decision often touches several plans, for example who owns the outbox or where an interface lives.
3. When a module is renamed, merged or dropped: rename or delete the plan file with `git mv` or `git rm`, fix the README tables, fix the links in the other plans and say so in the plan that took over.
4. Run the `cat-internal-verify-docs` skill.

## Phases
- Every plan has at least one phase. Every phase gets its own chapter and number.
- A new phase is always added at the end of the file.
- When Claude adds a phase, it also adds its `PhaseListLine` to the `Phases` region.
- Removing a phase removes its line in the `Phases` region.
- Every phase has a kind, in the line `**Kind:**` below its heading:
  - `fix`: the phase fixes a bug or an issue, such as a GitHub issue or a finding of a review.
  - `feature`: the phase adds or changes what the item does.
  - A phase that holds both is split into a fix phase and a feature phase.
  - A fix phase makes the status Bug Fixing, and ranks above the feature phases, see the `cat-internal-create-readme` skill.
  - When the kind is not clear, it is an open question.

## Building a phase
- When the owner asks Claude to build the next phase of a plan, Claude first double-checks that everything is clear and answered in that phase.
- If not, Claude creates one or more open questions for the phase and does not start the build.
- When new questions come in view during the build, Claude adds them to the phase it is building.
- When the phase is fully built, Claude does the following in this order:
  1. Update the README of the module or demo the plan belongs to, using the `cat-internal-create-module-readme` or `cat-internal-create-demo-readme` skill, so it incorporates all the info from the phase description.
  2. Search the other markdown files for mentions of what the phase changed (`git grep --untracked -l`, without the generated `namespaces` pages) and update the READMEs and plans that are now out of date.
  3. Remove the phase.
  4. Recalculate the lines of the `Phases` column in the readme with the `cat-internal-create-readme` skill. The line of the removed phase goes, or the docs check fails on its anchor.
- If no phases are left after removing a phase that was built, Claude can ask if it can remove the plan file.

## Regions
- `Header`: The header of the plan, filled by the `cat-internal-create-header` skill.
- `TemplateSkill`: Points to this skill. The text in it is how Claude finds every plan that was made with this template.
- `FirstStableVersion`: One line that says whether the item has reached its first stable version. It is `**First stable version:** not reached` or `**First stable version:** reached`.
  - A new plan for a module that already exists in `modules/` says `reached`. The module was built and released before, so its plan holds new work on a stable module. The owner decided this on 2026-12-01.
  - Any other new plan says `not reached`, such as the plan of a future module.
  - Only the owner decides that the first stable version of a future module is reached. Claude never changes the line on its own.
  - It drives the status badge in the repo overview when the plan has no fix phase: `not reached` gives Building, `reached` gives Extending. The `cat-internal-verify-docs` skill checks it.
  - When the plan goes, the item becomes Stable, see the `cat-internal-create-readme` skill.
- `Phases`: A list of all the phases of the plan.
  - The region starts with the line `<!-- no toc -->`. It comes from the template. Always copy it into a plan and never remove it. It stops editor plugins from generating a full table of contents when the owner edits the file.
  - Use the `PhaseListLine` template to add a line to the list.
- `PhaseDescription`: A detailed description of what we are going to build and how it is going to be used.
  - It can start as a short idea and grow into a full description as questions get answered.
  - A big phase can use sub chapters, but that is not required.
- `PhaseOpenQuestions`: A list of open questions about the building of the phase.
  - To add a question, use the `OpenQuestion` template.
  - The owner answers a question by creating a new chapter at the end of the question region, with a title like the `AnswerTitle` template.
  - When Claude processes the answer there are 3 possible outcomes:
    - A. The answer closes the question.
    - B. The answer is not clear enough and results in a sub question.
    - C. The owner asks to move this to another phase.
  - Follow [answer-flow.md](answer-flow.md) to continue.

## Answer process flow
Read [answer-flow.md](answer-flow.md) when you process an answer to an open question.


## Updating plans after the template changed
Use this when the owner changes `plan.template.md` or `plan.parts.template.md` and asks to update the plans.
1. Find the plans with `git grep --untracked -l "cat-internal-create-plan skill to update this plan"`. Skip the `.claude` folder.
2. Work out from the change what differs between the old and the new template. Apply that change to each plan with an edit.
3. Never change the content of a phase, such as its description or its questions.
4. For the header, follow the `cat-internal-create-header` skill.
5. Run the `cat-internal-verify-docs` skill.

## Placeholders
- [[PlanName]]: The name of the plan.
  - For a module plan that is the module name, for the demo plan that is Cat.Demo, and so on.
  - The plan file is named after the plan, such as `Cat.Localizations.md` or `Cat.Demo.md`.
- [[PhaseKind]]: The kind of a phase, `feature` or `fix`. See [Phases](#phases).
- [[PhaseNumber]]: The number of a phase.
  - It is a unique number within the plan file.
  - This number never changes, so even if a phase gets deleted after it gets built, all following phases keep their number.
  - The first phase of a plan gets number 1.
  - A new phase gets the highest phase number in the file plus 1.
- [[QuestionNumber]]: The number of a question.
  - It is a unique number within the plan file.
  - This number never changes, so even if a question gets deleted after it is answered, all other questions keep their number.
  - The first question of a plan gets number 1.
  - A new question gets the highest question number in the file plus 1.
- [[Question]]: The actual question. When it offers options, they follow as a list, see [Rules for the content](#rules-for-the-content).
- [[SubQuestionNumber]]: The number of a sub question.
  - It is the number of the question the sub question belongs to, concatenated with a dot and then a number that is unique within the question it belongs to.
  - That number never changes, so even if a question gets deleted after it is answered, all other questions keep their number.
  - A new sub question gets the highest sub question number within its question plus 1.

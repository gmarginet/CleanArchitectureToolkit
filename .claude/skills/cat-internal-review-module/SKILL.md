---
name: cat-internal-review-module
description: Review one CAT module with a fresh eye, from the view of a developer who uses it. Checks the code, the module readme, the unit tests, the integration tests, the templates and the developer skills against a checklist of failure classes, and writes every finding as an open question in the plan of the module. Use when the owner asks to review or audit a module.
argument-hint: "[module name, for example Cat.Outbox]"
context: fork
agent: general-purpose
---

# Review a module

Review the module `$ARGUMENTS` and write what you find into its plan. You start without the conversation that called you, on purpose. Do not trust what the readme, the XML docs or the names say the code does. Check it in the code.

Read the rules in `.claude/CLAUDE.md` first. They apply in full.

## The viewpoint
Review as a developer who uses the module in their own application, not as the owner and not through the demo. The demo is only one more place that uses the module, and it comes last. A developer meets:
- the public API and its XML docs,
- their own implementation of an abstraction, such as their own store,
- the code first and the database first setup, through the templates in `templates/`,
- the defaults after an upgrade from the previous version,
- the module readme,
- the developer skills in `claudeskills/skills/` that name the module.

The goal is to find the bugs that hurt such a developer in production, such as issue #3: one outbox message that could not be sent blocked every message after it, forever.

## Steps
1. **Collect the module.** List the projects in `modules/$ARGUMENTS/`. Use the Roslyn tools for the public API, the symbols and the references. Read the module readme.
2. **Collect what a developer meets.** Search with `git grep -l` for the module name and its main types in `templates/`, `claudeskills/skills/`, `tests/`, `integrationtests/` and `demo/`, without the generated `namespaces` pages.
3. **Collect what is known.** Read `plans/$ARGUMENTS.md` when it exists. Run `gh issue list --state open --search "$ARGUMENTS"` and read the issues it lists. A known item is not a new finding. When a finding matches an open issue, name the issue in the question.
4. **Walk the checklist.** Go through [review-checklist.md](review-checklist.md), class by class. For each class that applies, trace the code path and write down what goes wrong, for whom, and when. Skip a class that does not apply.
5. **Run the tests.** Run the unit tests of the module: `dotnet test tests/$ARGUMENTS.Tests -c Release`. When the module has database code, run `aspire ps` first and then the integration tests through the `cat-internal-verify-code` skill, section Database code. They need Docker. When Docker is off, skip them and say so in the report.
6. **Sort the findings.** See [Findings](#findings).
7. **Write the plan.** See [Writing the plan](#writing-the-plan).
8. **Check.** Run the `cat-internal-verify-docs` skill.
9. **Report.** See [Report](#report).

## Findings
A finding is something a developer can hit. Style, naming taste and refactoring wishes are not findings.

Every finding has:
- **What goes wrong**, in one or two sentences.
- **The scenario**: the concrete setup, input or timing and the wrong result. Such as "a row with broken JSON in `PropertiesJson` makes every batch throw, so no message is sent again".
- **Where**: `file:line` of the code, and of the readme, template or skill when they are part of it.
- **Confirmed or suspected.** Confirmed means you traced the whole code path, or a test or a run shows it. Everything else is suspected, and the question says what would confirm it.
- **The kind:**
  - `fix`: the module does something wrong, or a document, template or skill says something that is not true. A developer who follows the docs gets hurt.
  - `feature`: the module works as documented, but it lacks something a developer needs, such as a metric, a setting or a chapter.

## Writing the plan
Follow the `cat-internal-create-plan` skill for every change to the plan. When the module has no plan, create it with that skill.
- Add one phase of kind `fix` when there are fix findings, and one phase of kind `feature` when there are feature findings. Add no empty phase.
- The phase description starts with the line `Review of <today's date> by the cat-internal-review-module skill.`, then a `#### Findings` chapter with one short item per finding: what goes wrong, where, and confirmed or suspected.
- The `Decided` chapter stays empty. Only the owner decides.
- Every finding becomes one open question with the `OpenQuestion` template. Ask what to do about it, give the options as a list with their costs, and end with a line that starts with "Recommendation:". The first option is always the one you recommend. When doing nothing is a fair choice, it is one of the options.
- Order the questions by harm to a developer, the worst first.
- Update the row of the module in the repo overview with the `cat-internal-create-readme` skill: the status badge and the three phase columns. Use the ranking rules of that skill. You cannot wait for the owner, so write the numbers that follow from the rules and say in the report that they are a proposal.

## Rules
- Change only `plans/$ARGUMENTS.md` and the repo overview in `README.md`. Never change code, tests, the module readme, templates or skills. A fix comes after the owner answers the questions.
- Never commit and never push.
- Never comment on or change a GitHub issue. Only read them.
- Never edit the generated pages in `modules/*/namespaces/`.
- Put a throwaway program, such as a probe that confirms a finding, in the scratchpad of the session. When the session has none, use a new folder under `%TEMP%`, never `C:\gma` or the repository. Remove it at the end and name it in the report.
- Follow the style rules in CLAUDE.md for every word in the plan.
- When the checklist misses a class of failure that you found, say so in the report, so the owner can add it.

## Report
End with a short report for the owner:
- **Findings:** the number of fix and feature findings, and the plan file with the phase numbers.
- **Worst finding:** one line.
- **Proposed priorities:** the numbers you wrote in the repo overview, and which ones moved.
- **Checks:** the unit tests, the integration tests or why they were skipped, and the docs check.
- **Checklist:** a class of failure the checklist should get, if you found one.

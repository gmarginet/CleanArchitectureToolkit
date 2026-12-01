---
name: cat-internal-verify-docs
description: Fast local check of all markdown, with no web requests. Links, anchors, letter case, code fences, tables, the repo overview, skill rows and forbidden punctuation. Use at the end of a task that changed markdown, a heading or a file name, and after every rename or move.
argument-hint: "[folder or file to limit the check]"
---

# Docs check

A local check of all markdown. It takes a few seconds and sends no requests. The `cat-internal-verify-site` skill is the slow crawl of the published site and runs only when the owner asks. This one runs whenever docs or file names change.

## Run

```
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/skills/cat-internal-verify-docs/check-docs.ps1
```

- Add `-Path <file or folder>` to limit the check, for example `-Path plans`.
- Add `-IncludeGenerated` to include the generated pages in `modules/*/namespaces`. They are skipped by default, because they are generated and large.
- The exit code is 1 when there is an error. Warnings do not change it.
- Do not use `-Path` on the final run before you hand work over. A change in one file can break a link in another.

## What it checks
Errors, which you must fix:
- A relative link, image, `src` or `href` that points to a file or folder that does not exist.
- A path with the wrong letter case. The published site runs on Linux, where case matters, and Windows hides the mistake.
- A link in the `Needs` chapter of a plan to another plan, without a phase anchor such as `#phase-1`.
- A link to an anchor that no heading of the target markdown file has. Anchors follow the GitHub rules: lowercase, punctuation removed, spaces become hyphens, and a repeated heading gets `-1`, `-2`.
- A code fence that is never closed.
- A plan in `plans/` that has lost the line `<!-- no toc -->` of its `Phases` region.
- A Markdown table starts on the line right below a heading or a line of text, with no empty line between them. The published site shows it as plain text.
- A Markdown table that touches an HTML comment, on the line right above or right below it. The published site does not render such a table. Put an empty line between them. Template files are skipped, so the row templates in `*.parts.template.md` are fine.
- A `Header` region that differs from the header template of the `cat-internal-create-header` skill, or that has no comment line with its `RootPath`. Template files (`*.template.md`) are skipped.
- A repo overview table in the readme that does not match the repository. Every module folder and every plan has a row, except a plan with the line `<!-- no overview row-->`. A row that is not built has the New badge. Every status badge links to the anchor of the row. The name is plain text. The description cell starts with an anchor, `<a id="cat-name"></a>`, in front of the type badge, and the type badge links to that anchor. A built row with a plan has the Bug Fixing badge when a phase says `**Kind:** fix`, else the Building badge, or the Extending badge when the plan says `**First stable version:** reached`. Every phase of a plan has the line `**Kind:** feature` or `**Kind:** fix`. A built row without a plan has the Stable badge. A built row has a Readme badge after the status badge and a Read more link at the end of the description, both to the readme. A row that is not built has neither. Every plan has that line, and a plan that is not built says `not reached`. The rows are in order: modules, the demo, then tooling, each sorted by name. A Stable row has empty phase cells. Every other row has one line for each phase of its plan in the three phase columns, ordered by priority: C the priority, `[A](./plans/File.md#phase-A)` the phase with its link, and B the number of open questions. C is a whole number that is unique in the table.
- A missing or repeated `<!-- region start: RepoOverview-->` or `<!-- region end: RepoOverview-->` marker in the readme.
- A skill folder without `SKILL.md`, with a `name` that differs from the folder, or without a table row in `.claude/skills/README.md`.

Warnings, which you should fix unless there is a reason:
- A long dash, `--` or an ellipsis in text. Code spans and code blocks are skipped. CLAUDE.md and template files are skipped.

## What it does not check
- External links. Use `cat-internal-verify-site` for those, when the owner asks.
- Anchors of the Jekyll site. The check follows the GitHub rules. Jekyll can generate a different id for a heading with unusual characters.
- Whether the text is true or reads well.
- Mermaid syntax. Render it to be sure.

## After a rename or move
1. Use `git mv`.
2. Run `git grep` for the old name and fix every reference.
3. Run this check. It finds what the search missed, such as a link with a changed anchor.

## Fixing findings
- Fix the link or the heading, whichever is wrong. Do not delete a link only to make the check pass.
- A heading that changed breaks every link to its anchor. Search for the old anchor with `git grep`.
- Never edit the generated pages in `modules/*/namespaces` by hand.

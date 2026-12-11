# Clean Architecture Toolkit (`CLAUDE.md`)

Clean Architecture Toolkit is a clean, modular architecture foundation for .NET applications embracing SOLID principles for maintainability, testability, and scalability.

## 🛠️ Essential Commands
All workflows use Cake. Run these from the root of the repository:
- **Clean:** `dotnet cake --target=Clean`
- **Build:** `dotnet cake --target=Build`
- **Test:** `dotnet cake --target=Test`
- **Pack:** `dotnet cake --target=Pack`
- **Publish:** `dotnet cake --target=Publish`
- **Namespace docs:** `dotnet cake --target=Build --configuration=Debug`. The default configuration is `Release`, and the namespace pages are only generated in `Debug`. Use this when you change code, XML docs, the generator or the template.

The `Test` target always runs the `Release` build, so `--configuration=Debug` only makes sense for `Build`. A `dotnet build` of a single project in `Debug` fails in the documentation step, so build through Cake or the solution.

## 🌿 Git Workflow
- Commit directly to the branch that is currently checked out. After `v1.0.0-rc.2` the owner works on `development`. `master` holds the last release, and a ruleset on GitHub blocks direct pushes to it.
- `master` only changes through a pull request. A release is a pull request from `development` to `master`, merged with a merge commit, followed by a tag on `master`. An urgent fix starts on a `bugfix` branch from `master`, and a second pull request merges `master` back into `development`. `.github/RELEASING.md` describes it.
- Never create a branch on your own. The owner creates `development`, the `bugfix` branches and any other branch before starting work.
- Do not push unless asked.
- Commit one topic per commit, and only when asked. Do not mix renames, new content and tooling in one commit.
- Always use the `cat-internal-commit` skill to commit, never a bare `git commit`. It splits the changes into logical commits.

## Tools & Capabilities
- **Roslyn MCP Connected:** Use `cwm-roslyn-navigator` tools for deep codebase indexing, finding references, tracking hierarchies, and listing symbols.
- Avoid reading entire large source files directly via standard shell tools; query the Roslyn MCP server instead to optimize token usage.

## Working with the owner
- The owner decides design. Propose options with their costs and a recommendation with the reason, and do not decide on your own. Write down only what the owner decided. Open points go in the plan as open questions.
- CAT is a toolbox. A developer picks the modules and the projects they want, and a module never forces another one on them.
- The demo is only a showcase of one way to work with the modules. The modules are mainly used in other projects. Build, review and fix a module, and plan its changes, for the developers who use it there.
  - Check what a developer meets: their own implementation of an abstraction, code first and database first (the templates in `templates/`), the defaults after an upgrade, the developer skills in `claudeskills/` and the module readme.
  - The demo comes last, as one more place that uses the module.
- A module splits into an `Abstractions` project, the implementation and optional parts such as decorators. The core of a service only references abstractions.
- Modules never depend on Aspire or on the demo `ServiceDefaults`.
- Sharing the `Contracts` project of a service is the developer's choice, not a rule.
- Module projects target `netstandard2.0` as much as possible. A project that needs more, such as one that uses ASP.NET Core or EF Core, targets `net10.0;net11.0`, the LTS release and the latest stable release. The demo targets `net11.0`. Check this when you add a project.
- Package versions that follow the release of .NET (EF Core, ASP.NET Core, `Microsoft.Extensions.*`, `System.Text.Json`) come per target framework from `Directory.Packages.props`. `netstandard2.0` and `net10.0` use the 10.0 versions, `net11.0` uses the 11.0 versions. Add a package to both groups when a project for both frameworks needs it.
- A test project targets `net10.0;net11.0` when every project it references does. `dotnet cake --target=Test` runs both. Only a `net11.0` build writes the namespaces pages.
- A shared abstraction lives in the `Abstractions` project of the module that owns it, such as `ICatUser` in `Cat.Users.Abstractions`.
- SQL Server code in a module gets a PostgreSQL counterpart with the same API, such as `Cat.Dapper.SqlServer` and `Cat.Dapper.PostgreSQL`. Plan both together. A feature that PostgreSQL does not have, such as temporal tables, stays SQL Server only, and the plan says why.
- Every PostgreSQL script in `templates/`, such as the one of `cat-outbox-table`, upgrades an existing database by itself: `CREATE TABLE IF NOT EXISTS`, then `ALTER TABLE ... ADD COLUMN IF NOT EXISTS` for each column added later, and `IF NOT EXISTS` for an index or a table. The scripts are plain SQL that a developer runs again with `psql`. The SQL Server files need no `ALTER`, because the SQL project writes it at deploy. Until `v1.0.0` a change only goes into the `CREATE` statements, because only the demo uses the scripts. The owner decided this on 2026-12-01, for issue #3.
- Database code in a module gets an integration test on a real database in `integrationtests/`, with the containers of `Cat.IntegrationTesting`. Check this when you plan or add database code. Code that only holds a `DbContext` or a session needs none. Run them with `dotnet cake --target=IntegrationTest`. It needs Docker.
- A health check of a module takes a `name`, a `failureStatus` and `tags`. `failureStatus` is a `HealthStatus` that is not nullable. A problem in the background reports `Degraded` by default. The owner decided this on 2026-12-04.
- End a task with a short report, and leave out a part that is empty:
  - **Done:** one line per change, grouped by topic. Name the files or commits, do not repeat the diff.
  - **Checks:** one line per check with its result, such as `docs check: 0 errors`.
  - **Open:** only what needs the owner, such as a decision, a push or a manual step.
  - No background or explanations the owner did not ask for.

## Environment Constraints
- Change a file with the Edit or Write tool. Never with `sed`, `awk`, a shell redirect or `Set-Content`. A hook denies `sed` and `awk`.
- Search with Grep, Glob, Read or the Roslyn MCP tools.
- For bulk text work over many files, write a Python script in the scratchpad and run it with `python`. Read and write as UTF-8 with `newline='\n'`, except for `*.ps1`, `*.cmd` and `*.bat`.
- Use PowerShell 7 or the .NET CLI for Windows tasks, such as processes, git, dotnet and Cake.
- The helper scripts of the owner in `C:\gma\Nas\personal\_scripts` stay PowerShell on `powershell.exe` 5.1.
- Keep the line endings of a file. `.gitattributes` stores text as LF, and only `*.ps1`, `*.cmd` and `*.bat` are CRLF. Git may warn that LF will be replaced by CRLF in the working copy. Change only the lines you mean to change, and check with `git diff --stat` that the diff is not the whole file.
- Rename and move with `git mv`. Search the old name with `git grep` and fix every reference in the same change.
- Never name a PowerShell helper function like an alias, such as `R`, `Rd` or `Rm`. The alias wins and runs instead of the function, and it can delete real files.

## 🚀 Running the AppHost
- Start, check and stop it with the `cat-internal-run-apphost` skill, never by hand.
- Never kill dotnet, dcp or container processes, and never run `docker rm -f`. It hangs Docker Desktop.
- Never build `Debug` while the AppHost runs. Run `aspire ps` first.

## 📁 Repository Structure
- `demo/`: Showcases module usage examples.
- `resources/`: Assets (logos, icons, schemas, styles).
- `tests/`: Module unit tests (one project per module).
- Demo service tests live in the service folder in `demo/`, as `ServiceName.CoreService.Tests`. `dotnet cake --target=Test` runs every `*.Tests.csproj` under `tests/` and `demo/`.
- `tools/`: Tooling projects (e.g., XML doc markdown generators).
- `templates/`: The `dotnet new` template pack `gmarginet.Cat.Templates`. A change here publishes the pack, so it counts as code.
- `modules/`: Contains the individual module-folders.
- `claudeskills/` and `.claude-plugin/`: The plugin `cat` with the skills for developers, and the marketplace `cat-toolkit`. See `claudeskills/README.md`.
- `plans/`: Plans for the demo, the tooling and the modules.

## 📦 Module Folder Blueprint
Each module directory contains its C# projects, an auto-generated `namespaces/` markdown folder, and a local `README.md`.

### Generated Files
- Never edit the files in `modules/*/namespaces/` by hand or with a script (sed and the like). They are generated.
- To change them, change the XML docs, the generator (`tools/Cat.DefaultDocumentationPlugin/`) or the template, then follow the `cat-internal-verify-code` skill. Only a `Debug` build regenerates them.

## 🚀 Release
- A release happens only when the owner pushes a `v` tag, such as `v1.0.0-rc.1`. `.github/workflows/build.yml` then publishes the NuGet packages, with the version from MinVer and the tag. `.github/RELEASING.md` describes it.
- A push to `master` or `development` runs the tests and publishes nothing. `.github/workflows/pages.yml` builds the GitHub Pages site from the markdown after a push to `master` or `development`. The released docs at the root come from `master`, and a preview under `/next/` comes from `development`.
- A commit message with `skip-ci` skips the build workflow for a push to `master` or `development`. A tag ignores it.
- An alpha or rc tag may sit on `development`. A stable tag may only sit on `master`, and the workflow fails for a stable tag that is not part of `master`.
- Never push, and never create or push a tag, unless asked.

## 🧩 Skills
Use the skill for the task and do not do its steps by hand.

- Prefix `cat-internal-` is for skills for the owner of the toolkit. Prefix `cat-` is for skills for developers who use the toolkit.
- When you add, rename, change or remove a skill in `.claude/skills/`, update its table row in `.claude/skills/README.md` and in the table below in the same change.
- Skills for developers live in `claudeskills/skills/`, as one plugin, and never in `.claude/skills/`. When you add, change or remove one, update its row in `claudeskills/README.md` in the same change. They stay out of `.claude/skills/README.md` and the table below, which are for the owner. A name of the toolkit in a skill must be in the generated `namespaces` pages, and `cat-internal-verify-docs` checks it.
- Plans: put only decisions the owner made in the description of a phase, and everything else is an open question. Remove a plan only when the owner agrees.
- The demo readme describes only what exists. Plans for the demo go in `plans/Cat.Demo.md`, which exists only while the demo has planned work.
- Template files: load `cat-internal-template-concepts` first. Never remove a region marker, and edit only inside a region.

| Task | Skill |
|---|---|
| Commit | `cat-internal-commit` |
| Plans | `cat-internal-create-plan` |
| Readme, repo overview table | `cat-internal-create-readme` |
| Module readme | `cat-internal-create-module-readme` |
| Demo readme, demo drawing | `cat-internal-create-demo-readme` |
| New module | `cat-internal-create-module` |
| Review of a module, findings into its plan | `cat-internal-review-module` |
| Demo project or folder | `cat-internal-create-demo-unit` |
| Header of a template file | `cat-internal-create-header` |
| New template | `cat-internal-create-template` |
| Excalidraw drawing (architecture, flow) | `cat-internal-create-excalidraw` |
| Mermaid diagram (ERD, UML, sequence) | `cat-internal-create-mermaid` |
| Start, check or stop the AppHost, for a live test or the emulator tests | `cat-internal-run-apphost` |
| After changes to code, XML docs or the generator | `cat-internal-verify-code` |
| After changes to markdown, a heading or a file name, and after every rename or move | `cat-internal-verify-docs` |
| Link check of the published site. Claude cannot start it, the owner runs `/cat-internal-verify-site` | `cat-internal-verify-site` |

## ✍️ Documentation & Comment Style
When writing, modifying, or generating code comments, XML documentation, or markdown files, strictly adhere to these natural language rules:

- **Tone:** Use a human-centric, plain, conversational, and direct tone. Write as an empathetic peer, avoiding overly technical jargon unless absolutely necessary.
- **Punctuation:** NEVER use long dashes (`—` or `--`), ellipses (`...`), or decorative markdown wrappers. Stick to standard sentences.
- **Structure:** Write in the active voice with short, punchy sentences. Use concise bullet fragments instead of sprawling text walls.
- **XML Docs:** Keep C# XML `<summary>` tags descriptive but grounded. Do not write generic preambles like *"This method is used to"*. Start immediately with the action (e.g., *"Calculates the module layout boundaries."*).
- **Readme:** "the readme" is `README.md` in the root of the repository. Never write "root readme". The other readmes always get a qualifier: a module readme (`modules/<ModuleName>/README.md`) or the demo readme (`demo/README.md`).
- **Words for people:** Use the same word for the same person in every skill, template, plan, readme and XML doc.
  - **Owner:** the person who owns the toolkit and decides the design. Never "author".
  - **Claude:** the assistant.
  - **Developer:** a person who uses the toolkit modules in their own application.
  - **User:** a person who uses an application built with the toolkit, such as the demo app. Never use "user" for a developer.
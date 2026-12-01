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
<!-- no overview row-->
<!-- region end: TemplateSkill-->

# Plans for `Cat.Release` <!-- omit in toc -->  

<!-- region start: FirstStableVersion-->
**First stable version:** not reached
<!-- region end: FirstStableVersion-->

## Table of contents <!-- omit in toc -->  
<!-- region start: Phases-->
<!-- no toc -->
- [Phase 3](#phase-3)
- [Phase 4](#phase-4)
<!-- region end: Phases-->

<!-- region start: Phase 3-->
## Phase 3

**Kind:** feature

### Description
<!-- region start: PhaseDescription-->
Work on a `development` branch, so the code on `master` is always the code of the last release. Until the first stable version, that is the last release candidate.

#### Decided
- The owner wants to start using the `development` branch after the tag `v1.0.0-rc.2`, not after the first stable version.
- The owner creates the branch. Claude never creates a branch on its own.
- A release goes through a pull request from `development` to `master`. The owner tags `master` after the merge.
- An urgent fix starts on a `bugfix` branch from `master`, because `development` holds unfinished work.
  - A pull request merges the fix into `master`, and the owner tags the patch release.
  - A second pull request merges `master` back into `development`, so the tags and the fix are on both lines.
- The release pull request is merged with a merge commit, not a squash. The release notes are built from `git log --no-merges`, so they need the single commits.
- A push to `development` runs the tests and publishes nothing, as a push to `master` does.
- The GitHub Pages site is built from `master`, so it matches what developers can install.
- Feature work on `development` stays as direct commits, with no pull request for every change.
- Direct pushes to `master` are blocked with a GitHub ruleset. `master` only changes through a pull request with a green build, and the owner is the one exception who can bypass it in an emergency. The ruleset is set on GitHub, not by a workflow. It is set when the `development` branch starts, after `v1.0.0-rc.2`, so a fix before the first stable version also needs a pull request. A tag is a different ref, so the release tag is not blocked.
- An alpha or rc tag may sit on `development`, such as `v1.2.0-rc.1`. It publishes a pre-release to nuget.org and leaves `master` alone.
- A stable tag may only sit on `master`. The `release` job of `build.yml` gets a step that checks that the tagged commit is part of `master`, for example with `git merge-base --is-ancestor` against `origin/master`, and fails for a stable tag that is not. A ruleset cannot limit a tag to a branch, so the workflow does it. The check can only fail after the tag is pushed. A wrong stable tag is deleted and set again.

#### Built
- `build.yml` runs for a push and a pull request on `master` and `development`, and has the step "Check that a stable tag sits on master" in the release job. `pages.yml` still builds from `master` only.
- `CLAUDE.md` and `.github/RELEASING.md` describe the branches, the release by pull request, the urgent fix and the ruleset.
- The `development` branch and the ruleset "Protect master" exist since 2026-11-25. Claude made them with the GitHub CLI at the request of the owner. The ruleset requires a pull request with no approvals, the checks "Run the integration tests" and "Publish CAT nuget packages", and blocks force pushes and deletions. The repository admin can bypass it.
- Pull request #2 from `development` to `master` was merged on 2026-11-25 with the ruleset in place and both checks green.

#### Left
- Test the stable tag check with a real run, and test that the trusted publishing policy on nuget.org accepts a tag on `development`. The policy is bound to the workflow file `build.yml`, which is an assumption, and a pre-release tag on `development` is the test.
- When the phase is done, update the readme of the repository if it should describe the branches. Then remove this phase, and the plan when the owner agrees.

#### Facts to keep in mind
- MinVer needs the tags to be reachable from the branch it builds, so `development` must contain the merges back from `master`.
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
Show the docs of the `development` branch on the GitHub Pages site, next to the docs of the last release, so a visitor can see the work that is not released yet.

#### Decided
- The released docs stay the default. The site root is still built from `master`, as phase 3 decided, so it matches what developers can install. The owner decided this on 2026-12-01.
- The docs of `development` are a preview on the same site, under a path of their own. `pages.yml` runs on a push to `master` and to `development`, checks out both branches, builds `master` at the root and `development` under the preview path, and deploys both as one Pages artifact. A repository has only one Pages site, so a second site or a second repository is not needed.
- Every page of the preview shows a banner that says it describes work that is not released yet, with a link to the same page of the released docs.
- The GitHub links of the theme on the preview point to the `development` branch.
- A version switch in the theme, `jekyll-theme/_layouts/default.html`, next to the GitHub button, leads from a page of one side to the same page of the other side. The markdown files and the header template do not change, so the view on GitHub stays as it is.
- The switch links to the same path on the other side, without a script. When that page does not exist, such as a module that is only on `development`, the own 404 page of question 5 catches it. The owner chose this on 2026-12-01, because the site needs that 404 page anyway. It replaces the earlier choice of a script that checks first.
- Question 1: the preview lives under `/next/`, such as `cat.marginet.be/next/modules/Cat.Messaging/`. The owner chose this on 2026-12-01.
- Question 2: every page of the preview has a `noindex` tag, so a search finds only the released docs. The theme writes it only when it builds the preview. The owner chose this on 2026-12-01.
- Question 3: GoatCounter counts the page views of the preview, as on the released docs. The path `/next/` keeps them apart in the dashboard, and the footer shows the privacy line on the preview too. Nothing changes in the theme for it. The owner chose this on 2026-12-01.
- Question 4: only the switch on the site leads to the preview. The readme gets no link to it. A reader on GitHub can switch the branch there. The owner chose this on 2026-12-01.
- Question 5: the site gets an own `404.html` in the style of the site, with links to the home page of the released docs and of the preview. GitHub Pages serves only the `404.html` at the root of the site, also for a missing page under `/next/`, so one page serves both sides. It is built from `master`. It catches an old link, a typo and a click on the switch for a page that the other side does not have. The owner chose this on 2026-12-01.
- Question 6: the skill `cat-internal-verify-site` crawls the released docs and the preview. The link of the switch gets a marker, such as a `data-version-switch` attribute. `check-links.mjs` still follows it to reach `/next/`, but does not report a 404 behind it, because that 404 is on purpose. A real broken link in the preview is reported while the work is still on `development`. The skill says so. The owner chose this on 2026-12-01.

#### Built
- `pages.yml` runs on a push to `master` and `development`. It checks out both branches, builds `master` into `_site` and `development` into `_site/next` with `_config.preview.yml` on top, and deploys both as one artifact.
- `_config.yml` has `preview_path: /next`. `_config.preview.yml` sets `cat_preview` and `github_branch: development`.
- The theme shows the switch next to the GitHub button, and on the preview the banner, the `noindex` tag and the GitHub link to `development`. The switch and the link in the banner carry `data-version-switch`.
- `404.html` in the root of the repository, with links to both home pages and no switch.
- `check-links.mjs` follows a switch link and lists a 404 behind it apart, not as broken. The skill `cat-internal-verify-site` says so.
- `jekyll-theme/README.md`, `CLAUDE.md` and `.github/RELEASING.md` describe the preview.
- The environment `github-pages` allows a deployment from `master` and `development` since 2026-12-01. Claude added `development` with the GitHub CLI at the request of the owner.

#### Left
- A push to `development` runs the new `pages.yml`. A push to `master` runs the old one until the next release pull request, and that build drops the preview. The released docs get the switch and the 404 page with that merge too.
- Check the first run: both builds, the banner, the switch both ways, the 404 page under `/next/` and the `noindex` tag. The site was not built locally, because Docker was off and no Ruby was installed.
- Then the owner runs `/cat-internal-verify-site`.

#### Facts to keep in mind
- A build of both branches runs Jekyll twice, so a build takes about twice as long.
- `check-links.mjs` starts at `https://cat.marginet.be/` and follows every link on the same domain, so it reaches the preview through the switch by itself.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 4-->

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
- `build.yml` runs for a push and a pull request on `master` and `development`, and has the step "Check that a stable tag sits on master" in the release job. `pages.yml` builds the released docs from `master` at the root, and a preview of `development` under `/next/`. `jekyll-theme/README.md` describes it.
- `CLAUDE.md` and `.github/RELEASING.md` describe the branches, the release by pull request, the urgent fix and the ruleset.
- The `development` branch and the ruleset "Protect master" exist since 2026-11-25. Claude made them with the GitHub CLI at the request of the owner. The ruleset requires a pull request with no approvals, the checks "Run the integration tests" and "Publish CAT nuget packages", and blocks force pushes and deletions. The repository admin can bypass it.
- Pull request #2 from `development` to `master` was merged on 2026-11-25 with the ruleset in place and both checks green.

#### Left
- Test the stable tag check with a real run, and test that the trusted publishing policy on nuget.org accepts a tag on `development`. The policy is bound to the workflow file `build.yml`, which is an assumption, and a pre-release tag on `development` is the test.
- Test a real unlist and the yellow warning at the quota. Both are untested, because no old versions are left to unlist.
- List `Fixes #3` in the body of the next release pull request from `development` to `master`. The fix is on `development`, and the issue stays open until that merge. See the chapter "Issues" in `.github/RELEASING.md`.
- After `v1.0.0-rc.3` is published, deprecate all versions of `gmarginet.Cat.EventProcessor.Inbox` on nuget.org, with the reason Legacy and `gmarginet.Cat.EventProcessor` as the alternate package (owner on 2026-12-04). The package folded into `Cat.EventProcessor`, and an earlier version of the alternate can't replace it. Microsoft Learn describes this on the web page of nuget.org, so the owner does it by hand.
- When the phase is done, update the readme of the repository if it should describe the branches. Then remove this phase, and the plan when the owner agrees.

#### Facts to keep in mind
- MinVer needs the tags to be reachable from the branch it builds, so `development` must contain the merges back from `master`.
<!-- region end: PhaseDescription-->

### Open Questions
<!-- region start: PhaseOpenQuestions-->
<!-- region start: Question 1-->
#### Question 1
How do we get enough old versions to test the real unlist and the quota warning? nuget.org allows about 250 unlist calls per hour, and a published version can be unlisted but never deleted.

- **Extra alphas:** tag a few alphas only for this test, then unlist them. The test can run soon, but those versions stay on nuget.org and the run uses up the quota for an hour.
- **Normal releases:** wait until the alphas of normal work pile up, and let the next rc tag unlist them. It adds no extra versions, but the test comes late, and a small backlog never reaches the quota.
- **Skip the quota warning:** test only the real unlist with the next rc tag that follows an alpha. It costs nothing, but the warning stays unproven until a real run hits the quota.

Recommendation: Normal releases. The proof tag can be the first of those alphas, and nothing is published only for a test. The quota warning stays unproven until the backlog is big enough.
<!-- region end: Question 1-->
<!-- region end: PhaseOpenQuestions-->
<!-- region end: Phase 3-->

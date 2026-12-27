---
applyTo: "**"
---

# Pull requests and issues

Read this before you open, update or review a pull request, open an issue or publish a release.

## Most important

### The title says what the pull request changes
<!-- since 2026-12-10 -->

Start with a verb. Don't repeat the wording of the bug report. When the scope changes, update the title and description in the same step. A reviewer flags a title that doesn't match the diff, and suggests a better one.

Why: the title becomes the squash-merge commit message and the line in the release notes. Turn on the repository setting that uses the pull request title for squash merges.

Example: `Reconnect After the Server Closes an Idle Connection`, not `App loses connection sometimes`.

### Link every fixed issue
<!-- since 2026-11-13 -->

Before you open a pull request, and after its scope changes, search the open issues. List each one that the pull request really fixes on its own line, `- Fixes #N`. A partial fix gets `Related to #N`. For another repository, write `Fixes <owner>/<repo>#N`.

Never put fix, close or resolve right before the number of an issue that the pull request doesn't fix, not even in a negated sentence. Write `#12 stays open`.

Why: GitHub closes linked issues on merge, and it reads "doesn't fix #12" as a link.

Check: `gh pr view <number> --json closingIssuesReferences`.

### Open issues with the form
<!-- since 2026-12-07 -->

Open every issue with the repository's form: its exact headings in order, every required field and checkbox, its title prefix, labels and reproduction link. Tick a box only after you did what it says. The command line skips the form, so copy its headings, title prefix and labels from the file in `.github/ISSUE_TEMPLATE/`. If no form fits, ask.

Why: `gh issue create` skips the form and everything it requires.

### Don't publish without a go-ahead

An agent never creates a release, a post or a comment without the maintainer's go-ahead for that task.

## Pull requests

### Keep them small

Merge, then improve. Small pull requests are easier to review.

### From approval to pull request

Work on an issue or feature that a maintainer has approved. Fork, branch, implement. Bring the branch up to date with the default branch, then build and test the result. Then open the pull request.

### Size the description to the change
<!-- since 2026-11-06 -->

Say in a few plain sentences what kind of change it is and whether shipped code changes. Put long evidence, review guides and migration details in collapsible sections. Follow the template, and tick a box only when it is true. Keep the edits that a person made to the description.

Why: long descriptions aren't read.

### Breaking changes
<!-- since 2026-12-23 -->

A pull request that breaks the public API gets the `breaking change` label and ships only in a new major version. An addition gets no label, with two exceptions that do get it, because they break existing code: a new parameter on an existing method, also an optional one, and a new abstract member. An overload avoids the first. For a new interface member or a change in behavior only, a maintainer decides, by who is affected, how badly, and whether only incorrect use is affected. Either way, a "Breaking changes and release notes" section says what changed, who is affected and how to migrate.

Why: the label holds the pull request back for the next major version, and only some behavior changes justify that.

### Take small, correct suggestions
<!-- since 2026-10-10 -->

Make a small, correct improvement that a reviewer suggests, even when it is slightly out of scope. Decline only what is wrong or risky, and say why. A proven speed-up that keeps every test, assertion and timeout is worth merging, however small.

Why: correctness is worth more than strict scope.

### One pull request for one broken build
<!-- since 2026-12-08 -->

Put all fixes for one failing CI run in one pull request, one commit per fix. Follow-up work goes into the open pull request it belongs to.

Why: every extra pull request costs review time and CI runs.

## Issues and proposals

### A proposal comes before a feature

A new feature or API change starts as a discussion. When it is welcome, open a proposal with the form. Open the pull request after the proposal is approved, and link it. Don't propose large renames or anything that users can do without changing the project, and don't post "+1" comments: they don't move the conversation forward.

This is for projects with outside contributors. In your own app it is optional.

### A bug report has a public reproduction

A small project in a public git repository that shows the bug. No zip files.

Why: it saves maintainers time, and zip files are a security risk.

### Project boards
<!-- since 2026-12-11 -->

If the repository tracks proposals on a project board, turn on the board's auto-add workflow, or add each issue by hand. When a maintainer takes on a proposal, remove its `new` label.

### Report bugs upstream well
<!-- since 2026-11-23 -->

1. Confirm the bug on the latest release.
2. Search open and closed issues for duplicates.
3. Use the project's own form.
4. Give a small public reproduction with pinned versions, whose CI shows the bug and a clean control run.
5. State the root cause and suggest a fix.
6. Be kind and short, and say when AI helped.

Report the worst bugs first. Security problems go through the project's security policy.

Why: maintainers have welcomed bugs that were reported this way.

## Releases

### Release notes
<!-- since 2026-12-10 -->

Group the notes by feature, with highlights, samples that compile, screenshots of new features, a section on breaking changes and thanks to contributors. Check every claim against the diff. Notes that AI wrote end with a line that says so.

The full process is in the [publish-a-release skill](https://github.com/TheCodeTraveler/publish-a-release-skill).

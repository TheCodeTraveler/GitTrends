---
applyTo: "**"
---

# General rules

The most important general rules are in [AGENTS.md](../../AGENTS.md). Kindness and the code of conduct are in [CONTRIBUTING.md](../../CONTRIBUTING.md).

## One source for agent rules

Shared agent instructions live in `AGENTS.md`. `CLAUDE.md` only imports it (`@AGENTS.md`) and holds notes for Claude. `AGENTS.md` stays short: it links to the detailed files and doesn't repeat them.

## Shared files stay in sync

The files of the layers listed in `.github/best-practices.json` come from [dotnet-best-practices](https://github.com/TheCodeTraveler/dotnet-best-practices). This repository can have its own exceptions: change the line and write the reason next to it. Don't reword or reorder the rest. A file listed under `ownFiles` in that record is this repository's own, and updates leave it alone. A rule that would help every repository can be suggested at the source.

Why: later updates stay small.

## Keep differences that were made on purpose
<!-- since 2026-12-18 -->

When you copy settings from one repository to another, keep the differences that were made on purpose, and write the reason next to the setting. Don't make a rule stricter across existing code without the maintainer's agreement.

Why: a stricter setting that was copied over once renamed dozens of fields, added suppressions, broke open pull requests and had to be reverted.

## A maintainer sees every commit before it reaches the default branch
<!-- since 2026-11-12 -->

Nothing goes to the default branch before a maintainer has seen the exact commit, its diff and how it was tested. Permission to push doesn't replace the review.

Exception: small changes from Dependabot or another bot of the repository, in a pull request that merges by itself when the required CI checks pass.

Why: an unreviewed direct push once broke a version-pinning rule and had to be reverted.

## Fix the caller, not the shared helper
<!-- since 2026-12-04 -->

Before you edit a shared or copied-in helper, search the closed pull requests for it. If its behavior is deliberate, fix the caller.

Why: an edit that was rejected once was made again, because nobody searched.

## Keep naming and style cleanups separate
<!-- since 2026-12-12 -->

Apply naming and style rules to the code that a pull request adds or changes. Fixes to other tests, internal names and public API go in pull requests of their own. A public rename that breaks callers waits for a proposal and a major version.

Why: feature pull requests stay focused.

## Plain words
<!-- since 2026-11-20 -->

In names, docs, comments and messages, say what a thing does or name the class. Don't use a label that only its author knows.

Why: nobody can review or approve text that they can't understand.

## Assets from other people

Fonts, images and media from others keep their own license. The repository's license doesn't cover them.

- Before you add or replace one, confirm its source and that the license allows redistribution.
- Record the path, source, license and changes in a notices file, keep the attribution, and say so in the pull request.
- Keep assets that only samples use out of shipped packages.
- Pin packages that supply assets, and exclude them from automatic updates. An update can bring new terms.

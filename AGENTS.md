# Agent instructions

For AI coding agents and the people who work with them. Humans start at [CONTRIBUTING.md](CONTRIBUTING.md).

## About this repository

GitTrends is a .NET MAUI app that shows the traffic of GitHub repositories, with an Azure Functions backend. The solution is `GitTrends.sln`. Build and test with `dotnet test --project GitTrends.UnitTests -c Release`.

## Where the rules are

This file holds the short list. The rest is in `.github/instructions/`, one file per topic.

- Which files exist depends on what this repository uses. Each file starts with `applyTo`: the files it covers.
- Search that folder for `applyTo:` to see which files cover the file you change. Read those once per task, before you change it. Don't count on your tool to load them.
- Files that cover everything (`applyTo: "**"`) are for the moments named below, not for each edit.
- Before you commit, push or copy settings from another repository, read `general.instructions.md`.
- Before you try to reproduce a CI failure or change CI, read `ci.instructions.md`, when it is there.
- Before you open, update or review a pull request, open an issue, post a comment or publish a release, read `pull-requests.instructions.md`, when it is there.
- When `ai-agents.instructions.md` is there, read it before you start.
- The rules at the top of each file are the ones that are broken most often or cost the most.
- In C# code, members follow a fixed order: see `csharp-style.instructions.md`, when it is there. Follow it in code you write. Don't comment on member order or formatting in a review.

## Always

### Comments say why, never what
<!-- since 2026-11-12 -->

Let names carry the meaning, or extract a well-named method. Comment only a surprising decision, a quirk or workaround (link the issue), an ordering or timing constraint, or code that looks out of scope but is needed. Keep it to one or two lines. This covers scripts and pipeline files too.

- XML docs on public API stay.
- `// Arrange`, `// Act` and `// Assert` in tests stay. They are the one exception.

Why: good names let code read like a book. Comments that narrate repeat the code, drift out of date and bury the few comments that matter.

Example: `// The platform raises this before layout, so the size is still zero here.`

### Test what real users do
<!-- since 2026-11-28 -->

Fix, test and review what real users do. A far-fetched edge case (code that changes the same object again while it is still handling a change, values no app would use) never blocks. Report it once at most, as low and optional, and never ask for guards on top of guards. Don't raise it again unless new commits caused it. A bug reported from a real app is always realistic.

Why: hunting for cases no developer would run into keeps reviews from ever finishing.

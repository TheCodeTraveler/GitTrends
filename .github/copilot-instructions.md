# Copilot instructions

The rules of this repository are in [AGENTS.md](../AGENTS.md) and [.github/instructions/](instructions/). Read them before you write or review code. Each instruction file says at the top which files it covers.

## When you review, flag these

- A comment that says what the code does instead of why.
- A change in behavior without a test.
- A pull request title that doesn't say what the diff changes. Suggest a better one.
- A fixed issue without a `- Fixes #N` line, or a closing keyword before an issue that the pull request doesn't fix.
- A change that can break users, when the description doesn't say what breaks and how to migrate.

In C# code, also flag:

- `is { }`, also nested. Use a type pattern or `is not null`.
- The null-forgiving operator `!`, except in a test that passes null on purpose or on a path in an EF Core query, such as `Include`.
- A `Task` or `ValueTask` that nothing awaits or observes, and an `async` lambda passed as an `Action`.
- Keywords, URLs, file names or data formats handled with the current culture.

## What not to flag

Member order and formatting. They never block a pull request or need another review round.

A far-fetched edge case that no real app would hit is never a blocker. Mention it once at most, as low and optional.

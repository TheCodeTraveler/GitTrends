---
description: 'CI workflows and bots: failing checks, saved evidence, new checks, secrets and what a bot asks'
applyTo: '.github/workflows/**'
---

# CI and bots

## Don't make a failing check optional
<!-- since 2026-11-15 -->

Never make a failing check optional to get a green run.

Why: CI should be trustworthy, not quieter.

## Look at the saved evidence first
<!-- since 2026-12-22 -->

Before you try to reproduce a CI failure, open what the job already saved: test results, crash reports, screenshots and logs. Have the workflows upload these when a job fails.

Why: a saved crash report can name the cause without any new run.

## Check what already catches a problem
<!-- since 2026-12-22 -->

Before you add a new check, look at what already catches the same problem. A written rule and the existing tests can be enough.

Why: a second check for the same thing causes merge conflicts and extra release steps.

## Store a secret from a hidden prompt
<!-- since 2026-11-21 -->

Run `gh secret set <NAME>` in your own terminal and paste the secret at its hidden prompt. For a secret with several lines, such as a key file, use `gh secret set <NAME> < <file>`. Check its format and access first. Never pipe the clipboard into the command.

Why: copying the command replaces the clipboard, so the command itself is stored as the secret.

## A bot asks a person only when it must
<!-- since 2026-11-27 -->

A bot asks when something broke, when there is a real choice, or when it can't make the change safely. If CI can judge a change, the bot makes it in a pull request that merges by itself. An item that shows up every night with nothing to do is a bug.

Why: items that need no decision teach people to ignore the bot.

# Contributing to GitTrends

Thank you for being here. First-timers and experienced contributors are equally welcome. If you get stuck, ask.

## Be kind

- Be respectful. It is fine to disagree: give your reasons and offer an alternative.
- Say something nice in a review.
- Assume good intent. English isn't everyone's first language, and written text reads harsher than it was meant.
- Most of us do this in our spare time. Don't expect instant answers, and say so when you can't finish something.
- When you decline or replace someone's work, explain why and credit what it got right.

Why: written text has no tone of voice.

## Code of conduct

We follow the [Contributor Covenant](https://www.contributor-covenant.org/version/2/1/code_of_conduct/). Everyone is treated equally and with respect. To report a problem in private, contact the maintainer through [their GitHub profile](https://github.com/TheCodeTraveler).

## Making a change

1. Check the open issues. For something new, ask first, so that you don't build what can't be merged.
2. Fork and create a branch.
3. Make the change. Keep it small: merge it, then improve.
4. Add tests. In code that users see, also update the samples and docs, when the repository has them.
5. Bring your branch up to date with the default branch, then build and test.
6. Open a pull request and fill in the template.

## The rules

They are written once, so that they can't disagree with each other:

- [AGENTS.md](AGENTS.md): the short list, for people too.
- [.github/instructions/](.github/instructions/): the full rules by topic. Each file says at the top which files it covers.

In C# code, keep members in the order given in `.github/instructions/csharp-style.instructions.md`, when it is there. Reviews don't comment on it.

## Where to make your changes

<!-- One short entry per project: what belongs there and how to test it. -->

Newcomers are often unsure where a change belongs.

| Project | What belongs there | How to test it |
|---|---|---|
| GitTrends | The .NET MAUI app for Android, iOS and Mac Catalyst | Run it, and `dotnet test --project GitTrends.UnitTests -c Release` |
| GitTrends.Common, GitTrends.Mobile.Common, GitTrends.Shared | Code that the app and the backend share | The unit tests |
| GitTrends.Functions | The Azure Functions backend | Build it |
| GitTrends.UnitTests | NUnit tests of the app's services and view models | `dotnet test --project GitTrends.UnitTests -c Release` |
| GitTrends.UITests | Old Xamarin.UITest UI tests | They don't run |

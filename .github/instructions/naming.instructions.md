---
description: 'Names in C#: members, fields, Try methods, unions, events and partial class files'
applyTo: '**/*.cs'
---

# Names

## The rule that is broken most often

### A name explains itself
<!-- since 2026-11-20 -->
A reader understands a name without reading the code behind it.

- Methods and delegates are verbs that say the action and the result: `GetOrCreate`, not `For`. A delegate is named for what calling it does, wherever it is stored.
- Properties, fields and locals are nouns. A `bool`, and a delegate that returns one, is a question: `isCompleted`.
- A `Task` ends in `Task`, and a `TaskCompletionSource` in `Source`.
- Past tense is only for events. A method that handles an event is `On<Event>`.

Why: names tell the story of the code, so it needs no comment.

Which code to rename, and when: see "Keep naming and style cleanups separate" in [general.instructions.md](general.instructions.md).

## Fields
<!-- since 2026-12-18 -->
Leave out the `private` keyword, use no `_` or `s_` prefix, and give `public` and `internal` fields PascalCase. Private and protected fields are camelCase. Constants and `static readonly` fields follow the same rule. The build checks this.

Why: `private` is already the default in C#.

```csharp
readonly Uri serviceUri;
internal const string DefaultRegion = "eu";
```

## `Try` methods
A method that returns a `bool` to say whether it succeeded starts with `Try` and gives its other results through `out` parameters. Mark one that is null on failure with `[NotNullWhen(true)]`. A method that only answers a question isn't a `Try` method. An async one returns a result-or-failure type. It never throws for the operation's own failures, and it still throws for invalid arguments at the call.

Why: it is the .NET Try-Parse pattern.

```csharp
public bool TryFindName(int id, [NotNullWhen(true)] out string? name) => names.TryGetValue(id, out name);
```

## Unions
<!-- since 2026-11-26 -->
Name a union with a noun for what its cases share, without a `Union` suffix. Name a result and its failure `<Success>Or<Failure>`. No type name starts with `Try`.

Why: a union is a type like any other, and `Try` is for methods.

```csharp
public union Pet(Cat, Dog);
public union OrderOrError(Order, OrderError);
```

## Events
Name an event that is raised after a change in the past tense, and one that is raised before it with "-ing". Name them as a pair, such as `Closing` and `Closed`. Don't use `Before` or `After`.

Why: the name says when the event is raised.

## Partial class files
Name the file of a partial class after the class and what that part adds, for example `OrderService.Validation.cs`.

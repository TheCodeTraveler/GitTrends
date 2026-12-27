---
description: 'C# style: member order, null and type checks, errors, language features and formatting'
applyTo: '**/*.cs'
---

# C# style

## Rules that are broken most often

### Keep the member order
<!-- since 2026-12-26 -->
Order members by kind, then by access, then static before instance, then `readonly` before other fields. These are StyleCop's SA1201, SA1202, SA1204, SA1214 and SA1215.

- Kinds in a type: fields, constructors, finalizers, delegates, events, enums, interfaces, extension blocks, properties, indexers, conversion operators, operators, methods, structs, classes.
- Kinds in a file or namespace: delegates, enums, interfaces, structs, classes.
- Record structs and unions count as structs. Records count as classes.
- Access: `public`, `internal`, `protected internal`, `protected`, `private protected`, `private`.
- When a static field's initial value uses another static field, the order that initializes correctly wins. Add a comment that says why.

The build doesn't check this, so follow it when you write code. The [nightly format](#formatting) fixes what slips through. Don't comment on it in a review.

Why: a standard order makes a file easier to read and maintain.

### Don't use `is { }`
<!-- since 2026-10-15 -->
Never test for a non-null value with the empty property pattern, also not nested. Name the real type in the pattern instead. When nothing uses the value, `is not null` is enough.

Why: it doesn't read well. A type pattern shows the type.

```csharp
if (order.Customer is Customer customer)
{
	Send(customer);
}

if (order.Size is Size size)
{
	Resize(size);
}
```

### Don't use the null-forgiving operator `!`
Use a type pattern or a null check. There are two exceptions: a test that passes null on purpose, and a path over an optional navigation in an EF Core query, such as `Include(order => order.Customer!.Address)`.

Why: `!` hides a warning instead of handling null, so it can bring in a bug that nobody notices.

## Null and errors

### Turn on nullable reference types
Mark everything that can be null. Nullable warnings fail the build.

Why: otherwise a value can be null without the type saying so.

### Check for null and types with `is`
Write `is null` and `is not null`. Check a type with `is Type name` instead of a cast.

In an expression tree, such as an EF Core query, `is null`, `is not null`, `is Type name` and `?.` don't compile. Use `== null` and `!= null` there.

### Check arguments where callers come in
Check reference arguments at the start of public methods with `ArgumentNullException.ThrowIfNull`. Don't check value types that can't be null, and don't repeat the check in methods that only your own code calls.

Why: null checks belong only where they are needed.

### Tell the compiler what you know
Use `[NotNullWhen]`, `[NotNullIfNotNull]` and `[MemberNotNull]` where they help the compiler, and `required` for a property that must be set.

```csharp
public required string Name { get; init; }
```

### Use `Try` methods for failures that you expect
Use `TryParse`, `TryGetValue` and similar methods, not exceptions.

Why: they are safer.

### Don't merge `NotImplementedException`
Throw `NotSupportedException` when something is deliberately unsupported.

Why: `NotImplementedException` says that the work isn't finished.

### Use `nameof`
Use `nameof` for the names of code symbols in exceptions, attributes and logs.

## Language features

- Use file-scoped namespaces. They save indentation and lines.
- Put braces after `if`, `for`, `foreach`, `while` and `do`.
- Implicit usings are on. Don't write a `using` that they already cover.
- Use collection expressions (`[]`) when the target type is clear.
- Prefer a `switch` with type and property patterns over nested `if` and `else if`.
- Use immutable records for types that only hold data. They compare by value.
- Give enum members explicit values and the enum a singular name. Put `Unknown` at 0 when a returned value can be unknown, and `Default` at 0 for an option that has a system default. `[Flags]` enums follow the .NET guidelines instead. Explicit values serialize the same everywhere.
- Use index and range operators instead of LINQ only when they mean the same. `items[^1]` and `items[^3..]` throw on short input, where `LastOrDefault` and `TakeLast` don't.
- Optional: a method that takes any number of items takes `params ReadOnlySpan<T>`.

### Remove dead `#if` conditions
<!-- since 2026-11-07 -->
When you drop a framework version, remove every `#if` that is now always true or never true. Check the real target frameworks first.

Why: a dead condition suggests that the old version is still supported.

## Data and logs

- Serialize JSON with `System.Text.Json` and a source-generated `JsonSerializerContext`. Serialization through reflection isn't safe when an app is trimmed.
- A library writes diagnostics with `Trace.WriteLine`, not `Debug.WriteLine`, which the compiler removes from Release builds. An app that has a logger uses `ILogger`.

## Formatting

### Leave formatting to the nightly pull request
<!-- since 2026-12-26 -->
Every night a workflow runs `eng/format.ps1` and opens a pull request with only formatted code. A person merges it, because a moved member can compile and still behave differently, and CI may not notice. Anyone may run the script, but nobody has to, so don't ask for it before a push or in a review.

The script runs `dotnet format` and puts members in [the order above](#keep-the-member-order). It turns StyleCop on for its own run only, so no project references StyleCop.

Why: contributors never see StyleCop's warnings, and the code still ends up in order.

### Don't run a plain `dotnet format`
Exclude the obsolete-API warnings:

```shell
dotnet format --exclude-diagnostics CS0612 CS0618 CS0672 CS1062 CS1064
```

Why: without that, `dotnet format` can add `[Obsolete]` to members that use or override an obsolete API ([dotnet/format#1230](https://github.com/dotnet/format/issues/1230)).

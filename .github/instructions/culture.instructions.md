---
description: 'Culture-safe C#: casing, comparison, parsing and formatting that stay correct in Turkish and other cultures'
applyTo: '**/*.cs'
---

# Culture-safe code

## The rule that is broken most often

### Machine strings never depend on the culture
<!-- since 2026-11-07 -->
Keywords, enum names, URLs, file extensions, generated code, data formats and dictionary keys use `Ordinal` or `OrdinalIgnoreCase` comparison, and invariant casing, parsing and formatting. Only text that a user sees uses the current or the passed culture.

Why: Turkish upper-cases `i` to `İ` and lower-cases `I` to `ı`, and many cultures write 3.5 as `3,5`. Code that uses the current culture then breaks keywords and misreads numbers.

```csharp
var isJson = extension.Equals(".json", StringComparison.OrdinalIgnoreCase);
var key = name.ToUpperInvariant();
var price = double.Parse(text, CultureInfo.InvariantCulture);
var header = string.Create(CultureInfo.InvariantCulture, $"ratio={ratio}");
```

Don't call these on a machine string without saying which culture or comparison you mean: `ToUpper()`, `ToLower()`, `StartsWith(string)`, `EndsWith(string)`, `IndexOf(string)`, `string.Compare` and `RegexOptions.IgnoreCase`. The same goes for `Parse`, `TryParse`, `ToString()` and `$"..."` with a number or a date.

## The build doesn't check this

To get warnings, turn on CA1304, CA1305, CA1310 and CA1311 at the end of `.editorconfig`. They miss some calls: a string built with `$"..."` or `+`, `TryParse` without a culture, `RegexOptions.IgnoreCase` and sorting. So keep the Turkish test run.

## Tests
See [tests.instructions.md](tests.instructions.md) for the culture tests.

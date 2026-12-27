---
description: 'Asynchronous C#: await every task, cancellation, ValueTask, and what not to block on'
applyTo: '**/*.cs'
---

# Asynchronous code

## Rules that are broken most often

### Await every `Task` and `ValueTask`
<!-- since 2026-12-07 -->
This is true in tests too. Awaiting it on the spot is the usual way. Returning it is fine too, and so is holding it in a variable that you await further down.

- Never discard one (`_ = Load();`).
- Never start one that nothing keeps.
- Never pass an `async` lambda where an `Action` is expected.

Why: a task that nobody awaits can fail without anyone knowing, and in a test that hides a failing test. The compiler warning CS4014 doesn't see discards.

```csharp
var saveTask = Save(token);
UpdateStatus();
await saveTask;
```

From code that can't await, use a small fire-and-forget helper that awaits the task and passes any exception to a handler. In a library, that handler takes `Exception`. An app can use a package for the helper. A library keeps an internal copy, so that it adds no dependency.

These may stay without an `await`: a delay without a token, `Task.CompletedTask`, `Task.FromResult`, and the task of a completion source that is only ever completed with a result.

Two other cases are allowed, each with a comment:

- Code reads `Exception` after the task has completed, and handles it.
- A `ContinueWith` reads and reports the exception, and can't throw itself.

Watch out for these:

- `Task.WhenAny` returns the task that finished first. Await that one too.
- Await a `ValueTask` only once.
- Inside `Task.Run`, write `async () => await stream.DisposeAsync()`, because `DisposeAsync` returns a `ValueTask`.

## Writing async methods

### Check arguments before the `async` part
An `async` method puts an argument exception into its task. In a public method, check the arguments without `async`, and return the task of an `async` method.

Why: the caller sees the mistake at the call, also when it awaits the task later.

```csharp
public Task Rename(string path, string name, CancellationToken token = default)
{
	ArgumentNullException.ThrowIfNull(path);
	ArgumentNullException.ThrowIfNull(name);

	return Move(path, name, token);
}
```

### Write `async void` only for event handlers and overrides
An `async` lambda passed as an `Action` is `async void` too. Use the overload that can be awaited.

Why: nobody can observe its exceptions, and it is hard to test.

### Don't block on async code
Don't use `.Result` or `.Wait()`. If a synchronous interface forces you to block, use `GetAwaiter().GetResult()` and say why in a comment.

Why: blocking can deadlock, and `.Result` and `.Wait()` wrap exceptions in `AggregateException`.

### Don't return a task from inside `try` or `using`
Make the method `async` and await the task there.

Why: the task would finish after the block has ended.

```csharp
async Task<string> Read(string path, CancellationToken token)
{
	using var reader = new StreamReader(path);
	return await reader.ReadToEndAsync(token);
}
```

### Take a `CancellationToken`
Every method that returns a task takes a `CancellationToken` as its last parameter, unless nothing in it can be cancelled or its signature is fixed: a test method, or an override or interface implementation such as `DisposeAsync`. Public methods give it a default value. Other methods don't. Pass it on to every call that takes one, and check it with `ThrowIfCancellationRequested()`, except in code that XAML calls directly.

Why: callers can cancel. XAML can't catch the exception.

### Use the `Async` suffix only to tell two methods apart
Add `Async` to tell an asynchronous method from its synchronous counterpart. Without a counterpart it isn't needed, except in `Try<Verb>Async`. This is on purpose, although many .NET code bases add the suffix everywhere.

### Pass the task scheduler
Give `ContinueWith` and `Task.Factory.StartNew` a scheduler. That is `TaskScheduler.Default`, except when the work belongs on a particular one.

Why: left out, the work lands on whatever scheduler the calling code happens to run on.

### Don't use `ConfigureAwaitOptions.SuppressThrowing`
The one normal use is a `Task.Delay` with a token. Add `ContinueOnCapturedContext` when the code must stay on the UI thread. Any other use needs a comment that proves that every failure is safe to ignore.

Why: it swallows every exception of the task.

### Don't use `Task.Run` for a value that you already have
Return it with `Task.FromResult` or a `ValueTask`.

Why: it avoids needless thread-pool work and memory.

### Complete a `TaskCompletionSource` safely
Create it with `TaskCreationOptions.RunContinuationsAsynchronously`.

Why: the default can cause deadlocks.

```csharp
var responseSource = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
```

### Also

- Dispose every `CancellationTokenSource`, above all one with a timeout.
- Report progress with `IProgress<T>`.
- Catch an exception where you can do something about it.

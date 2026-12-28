# Sync and Async

Use `AsyncQuery<TIn, TOut>` and `AsyncCommand<T>` when the provider needs to await work.
They expose `IAsyncQuery<TIn, TOut>` and `IAsyncCommand<T>` to callers. Providers attach handlers
through `IAsyncHandleable<TIn, TOut>` and `IAsyncHandleable<T, Unit>` respectively.

## Forward the caller's token

```csharp
using Interactions;

var stock = new AsyncQuery<string, int>();
using var connection = stock.Handle(async (string sku, CancellationToken token) =>
{
    await Task.Delay(10, token);
    return sku == "A17" ? 12 : 0;
});

using var request = new CancellationTokenSource(TimeSpan.FromSeconds(5));
int count = await stock.Send("A17", request.Token);
Console.WriteLine(count); // 12
```

`Send` returns `ValueTask<TOut>`. `Execute` on an asynchronous command returns `ValueTask<bool>`.
Pass the token through to the underlying I/O and await the result.

## Register an asynchronous branch

`AsyncBranch.When(...).OrElse(...)` returns an `IAsyncExecutor`. Call `AsHandler()` on
the branch to register it with an `AsyncQuery`. In this example a cache hit returns
immediately and a cache miss runs the lookup with the caller's cancellation token.

```csharp
using Executables;
using Interactions;
using Interactions.Executables;

var cache = new Dictionary<string, int> { ["A17"] = 12 };
var cached = AsyncExecutable.Create((string sku, CancellationToken _) =>
    ValueTask.FromResult(cache[sku]));
var fetch = AsyncExecutable.Create(async (string sku, CancellationToken token) =>
{
    await Task.Delay(10, token);
    return sku == "B42" ? 7 : 0;
});

using var handler = AsyncBranch.When(cache.ContainsKey, cached)
    .OrElse(fetch)
    .AsHandler();

var stock = new AsyncQuery<string, int>();
using var registration = stock.Handle(handler);
using var request = new CancellationTokenSource(TimeSpan.FromSeconds(5));

Console.WriteLine(await stock.Send("A17", request.Token)); // 12
Console.WriteLine(await stock.Send("B42", request.Token)); // 7
```

If callers only need to send requests, use `branch.AsQuery()` to expose the executor
directly as an `IAsyncQuery`. For an `IAsyncExecutor<T, bool>`, `AsCommand()` returns
an `IAsyncCommand<T>` that forwards the executor's Boolean result.
See [Registration Lifetime](lifecycle.md#choose-an-ashandler-overload) for the disposal rules.

## Cancellation and missing handlers

| Condition | `AsyncQuery<TIn, TOut>` | `AsyncCommand<T>` |
| --- | --- | --- |
| No handler | Throws `MissingHandlerException` | Returns `false` |
| Handler present, token already canceled | Throws `OperationCanceledException` | Returns `false` |
| Handler throws `OperationCanceledException` | Propagates cancellation | Returns `false` |
| Handler throws another exception | Propagates the exception | Propagates the exception |

The table describes the concrete interaction points. `AsyncQuery` checks for a handler before
checking cancellation. An adapted handler checks for cancellation before invoking its executor.
Queries and commands created by `AsQuery()` and `AsCommand()` pass the token directly to the
executor, which determines how to handle cancellation.

```csharp
using Interactions;

var save = new AsyncCommand<string>();
using var registration = save.Handle(async (string sku, CancellationToken token) =>
{
    await Task.Delay(10, token);
    Console.WriteLine($"Saved {sku}");
});

using var request = new CancellationTokenSource();
request.Cancel();
Console.WriteLine(await save.Execute("A17", request.Token)); // False
```

## Adapt synchronous code

```mermaid
flowchart LR
    A[IQuery] --> B[ToAsyncQuery] --> C[IAsyncQuery]
    D[ICommand] --> E[ToAsyncCommand] --> F[IAsyncCommand]
    G[Handler] --> H[ToAsyncHandler] --> I[AsyncHandler]
```

```csharp
using Executables;
using Interactions;
using Interactions.Commands;
using Interactions.Executables;
using Interactions.Queries;

IQuery<string, int> query =
    Executable.Create((string text) => int.Parse(text))
        .AsQuery();
IAsyncQuery<string, int> queryAsync = query.ToAsyncQuery();

ICommand<string> command =
    Executable.Create((string value) => value.Length > 0)
        .AsCommand();
IAsyncCommand<string> commandAsync = command.ToAsyncCommand();

Console.WriteLine(await queryAsync.Send("42"));    // 42
Console.WriteLine(await commandAsync.Execute("")); // False
```

These adapters call the synchronous implementation on the calling thread. They can check a token
before starting work. They cannot interrupt a synchronous function already in progress.
Disposing a handler returned by `ToAsyncHandler` also disposes the underlying synchronous handler.

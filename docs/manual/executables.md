# Integration with Executables

Interactions defines how modules call one another. [Executables](https://dducode.github.io/executables/)
provides the building blocks for composing operations and applying runtime behavior.

## Moving from Executables 1.x

Reference `Interactions` and update any direct reference to `Executables` to 2.0.0. Executables 1.x contains the earlier interaction
types and extension methods. Referencing both implementations can make calls such as `AsHandler()`
ambiguous.

| Previously imported | Import now | API |
| --- | --- | --- |
| `Executables` | `Interactions` | Queries, commands, and events |
| `Executables.Handling` | `Interactions` | Handleables, handlers, registration, and exceptions |
| `Executables` | `Interactions.Executables` | `AsQuery`, `AsCommand`, `AsHandler`, `AsSubscriber` |
| `Executables.Commands` | `Interactions.Commands` | Command composition and conversion |
| `Executables.Queries` | `Interactions.Queries` | Parameterless queries and conversion |
| `Executables.Events` | `Interactions.Events` | Event publishers and subscription extensions |
| `Executables.Subscribers` | `Interactions.Subscribers` | Subscriber types and factories |
| `Executables.Lifecycle` | `Interactions.Lifecycle` | Disposable helpers |

Keep `using Executables;` for `Executable`, `IExecutable`, `IExecutor`, `Unit`, `Then`, and `GetExecutor`.
The namespace `Interactions.Executables` contains the adapters.

Existing listeners can still call `Subscribe` on `IEvent<T>`. For modules that only listen,
you can narrow the parameter to `ISubscribable<T>`. Import `Interactions.Events` for lambda
subscriptions and `SubscribeOnce`. If you called these extensions as static methods, change
`EventExtensions.Subscribe` and `EventExtensions.SubscribeOnce` to use `SubscribableExtensions`.

## Adapt an executor

Import `Interactions.Executables` to call these methods directly on an executor, including
one that already applies validation or other runtime policies.

| Executor | Method | Returned type | Calls `Execute` through |
| --- | --- | --- | --- |
| `IExecutor<TIn, TOut>` | `AsHandler()` | `Handler<TIn, TOut>` | `Handle(input)` |
| `IExecutor<TIn, TOut>` | `AsQuery()` | `IQuery<TIn, TOut>` | `Send(input)` |
| `IExecutor<T, bool>` | `AsCommand()` | `ICommand<T>` | `Execute(input)` |
| `IExecutor<T, Unit>` | `AsSubscriber()` | `ISubscriber<T>` | `Receive(input)` |
| `IAsyncExecutor<TIn, TOut>` | `AsHandler()` | `AsyncHandler<TIn, TOut>` | `Handle(input, token)` |
| `IAsyncExecutor<TIn, TOut>` | `AsQuery()` | `IAsyncQuery<TIn, TOut>` | `Send(input, token)` |
| `IAsyncExecutor<T, bool>` | `AsCommand()` | `IAsyncCommand<T>` | `Execute(input, token)` |

Existing calls on `IExecutable` and `IAsyncExecutable` still work. Each overload calls `GetExecutor()` once when
creating the adapter and reuses that executor for every call. If you already have an
interaction of the requested type, its matching overload returns the same instance.

The async adapters pass the caller's cancellation token to the executor. See
[Register an asynchronous branch](sync-and-async.md#register-an-asynchronous-branch)
for a complete example.

## Register a branch as a handler

`Branch.When` selects the first operation when its condition holds. `OrElse` supplies the
fallback and returns an `IExecutor<TIn, TOut>`. Call `AsHandler()` on that executor to
register the whole branch once. The condition runs for each input.

```csharp
using Executables;
using Interactions;
using Interactions.Executables;

var local = Executable.Create((int id) => $"Local item {id}");
var remote = Executable.Create((int id) => $"Remote item {id}");

using var handler = Branch.When(id => id < 100, local)
    .OrElse(remote)
    .AsHandler();

var lookup = new Query<int, string>();
using var registration = lookup.Handle(handler);

Console.WriteLine(lookup.Send(42));  // Local item 42
Console.WriteLine(lookup.Send(100)); // Remote item 100
```

Disposing this handler leaves the branch and its two operations available for reuse.
Calling `AsHandler()` directly on a disposable `IExecutable` gives the handler responsibility
for disposing that executable. See [Registration Lifetime](lifecycle.md#choose-an-ashandler-overload).

## Build a query from composition

Because `IQuery<TIn, TOut>` is also an `IExecutable<TIn, TOut>`, query logic composes through
the usual executable operators such as `Then(...)` and `Compose(...)`.

```csharp
using Executables;
using Interactions;
using Interactions.Executables;

IQuery<string, string> normalizeAndFormat =
    Executable.Create((string text) => text.Trim())
        .Then(text => text.ToUpperInvariant())
        .Then(text => $"Value: {text}")
        .AsQuery();

Console.WriteLine(normalizeAndFormat.Send(" a17 ")); // Value: A17
```

`AsQuery` exposes an already defined operation. Use `new Query<TIn, TOut>()` when another module
needs to attach or replace the implementation later.

## Share an executor between a command and a handler

```csharp
using Executables;
using Interactions;
using Interactions.Executables;

Func<int, bool> canProcess = value => value > 0;
IExecutor<int, bool> executor = Executable.Create(canProcess).GetExecutor();

ICommand<int> command = executor.AsCommand();
using Handler<int, bool> handler = executor.AsHandler();

Console.WriteLine(command.Execute(-1)); // False
Console.WriteLine(handler.Handle(1));   // True
```

`AsCommand` requires a Boolean result and forwards it to the caller. This differs from registering
an action on `Command<T>`, where the command supplies the Boolean. `AsHandler` keeps the result
type, so the handler above fits a `Query<int, bool>`. To attach behavior to a `Command<int>`,
use an action returning `Unit`. See [Registration Lifetime](lifecycle.md#decide-who-owns-each-resource)
for how to dispose a handler that shares an executor.

## Apply runtime policies at the calling boundary

A caller can wrap a query in an executor with validation and an explicit result. The provider
continues to implement the same query.

```csharp
using Executables;
using Executables.Policies;
using Executables.Validation;
using Interactions;
using Interactions.Executables;

var stock = new Query<string, int>();
using var provider = stock.Handle(sku => sku == "A17" ? 12 : 0);

IExecutor<string, Result<int>> checkedStock = stock.GetExecutor()
    .WithPolicy(policy => policy.ValidateInput(sku => !string.IsNullOrWhiteSpace(sku), "SKU required"))
    .WithResult();

IQuery<string, Result<int>> lookup = checkedStock.AsQuery();
Console.WriteLine(lookup.Send("A17").Value);  // 12
Console.WriteLine(lookup.Send("").IsFailure); // True
```

See [Execution Runtime](https://dducode.github.io/executables/manual/execution-runtime.html)
for executor policies, branching, and middleware.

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

Keep `using Executables;` for `Executable`, `IExecutable`, `Unit`, `Then`, and `GetExecutor`.
The namespace `Interactions.Executables` contains the adapters.

Existing listeners can still call `Subscribe` on `IEvent<T>`. For modules that only listen,
you can narrow the parameter to `ISubscribable<T>`. Import `Interactions.Events` for lambda
subscriptions and `SubscribeOnce`. If you called these extensions as static methods, change
`EventExtensions.Subscribe` and `EventExtensions.SubscribeOnce` to use `SubscribableExtensions`.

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

## Wrap existing delegates

```csharp
using Executables;
using Interactions;
using Interactions.Executables;

Func<int, bool> canProcess = value => value > 0;
IExecutable<int, bool> executable = Executable.Create(canProcess);

ICommand<int> command = executable.AsCommand();
using Handler<int, bool> handler = executable.AsHandler();

Console.WriteLine(command.Execute(-1)); // False
Console.WriteLine(handler.Handle(1));   // True
```

`AsCommand` requires a Boolean result and forwards it to the caller. This differs from registering
an action on `Command<T>`, where the command supplies the Boolean. `AsHandler` keeps the result
type, so the handler above fits a `Query<int, bool>`. To attach behavior to a `Command<int>`,
use an action returning `Unit`. `AsSubscriber` adapts an `IExecutable<T, Unit>` for event delivery.

## Apply runtime policies at the calling boundary

A caller can wrap a query in an executor with validation and an explicit result. The provider
continues to implement the same query.

```csharp
using Executables;
using Executables.Policies;
using Executables.Validation;
using Interactions;

var stock = new Query<string, int>();
using var provider = stock.Handle(sku => sku == "A17" ? 12 : 0);

IExecutor<string, Result<int>> checkedStock = stock.GetExecutor()
    .WithPolicy(policy => policy.ValidateInput(sku => !string.IsNullOrWhiteSpace(sku), "SKU required"))
    .WithResult();

Console.WriteLine(checkedStock.Execute("A17").Value);  // 12
Console.WriteLine(checkedStock.Execute("").IsFailure); // True
```

See [Execution Runtime](https://dducode.github.io/executables/manual/execution-runtime.html)
for executor policies, branching, and middleware.

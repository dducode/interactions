# Commands

Use `ICommand<T>` when a caller wants an action performed. A `Command<T>` accepts an action through
`IHandleable<T, Unit>`. The action receives the input and performs the work.

```csharp
using Interactions;

var saved = new List<string>();
var save = new Command<string>();

Console.WriteLine(save.Execute("A17")); // False

using (save.Handle(sku => saved.Add(sku)))
{
    Console.WriteLine(save.Execute("A17")); // True
}

Console.WriteLine(saved.Count); // 1
```

A concrete `Command<T>` returns `false` when it has no handler. It returns `true` after its handler
finishes normally. Exceptions propagate. If the caller needs a receipt or a reason for rejecting an
operation, a [query](queries.md) can express that result explicitly.

## Run commands in order

`Append` and `Prepend` take the same input through two commands. Both stop on the first `false`.
For example, a cache refresh should run only when the save command ran.

```csharp
using Interactions;
using Interactions.Commands;

var save = new Command<string>();
var refresh = new Command<string>();
using var display = refresh.Handle(sku => Console.WriteLine($"Refresh {sku}"));

ICommand<string> combined = save.Append(refresh);
ICommand<string> sameOrder = refresh.Prepend(save);

Console.WriteLine(combined.Execute("A17")); // False, no refresh

using var storage = save.Handle(sku => Console.WriteLine($"Save {sku}"));
Console.WriteLine(sameOrder.Execute("A17")); // Save A17, then Refresh A17, then True
```

`first.Append(second)` executes `first` before `second`. `second.Prepend(first)` gives the same order.
If the second command fails, the first command's effects remain. Command composition provides no
automatic rollback.

For an operation without input use `Command<Unit>` and import `Interactions.Commands` for `Execute()`.
Mixing a synchronous and an asynchronous command produces an `IAsyncCommand<T>`.
See [Sync and Async](sync-and-async.md) for cancellation behavior.

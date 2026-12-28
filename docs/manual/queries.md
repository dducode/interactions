# Queries

Use `IQuery<TIn, TOut>` when the caller needs an answer. `Query<TIn, TOut>.Send` passes the input to
the current handler and returns its result. Exceptions from the handler propagate to the caller.

## Represent a missing value

A connected catalog can answer that a product is unknown. Choose a result type that can express
that answer. In this example, a nullable count distinguishes an unknown product from an empty shelf.

```csharp
using Interactions;

var counts = new Dictionary<string, int> { ["A17"] = 0 };
var stock = new Query<string, int?>();

using var registration = stock.Handle(sku =>
    counts.TryGetValue(sku, out int count) ? count : (int?)null);

Console.WriteLine(stock.Send("A17") == 0);    // True
Console.WriteLine(stock.Send("B42") is null); // True
```

Without a registered handler, `Send` throws `MissingHandlerException` even if the return type is
nullable. Use that distinction to detect wiring mistakes separately from missing data.

## Queries without input

Use `Unit` for the input. Import `Interactions.Queries` for the parameterless `Send()` extension.

```csharp
using Executables;
using Interactions;
using Interactions.Queries;

var warehouseName = new Query<Unit, string>();
using var registration = warehouseName.Handle(() => "North");
Console.WriteLine(warehouseName.Send()); // North
```

For an asynchronous answer see [Sync and Async](sync-and-async.md). To expose an existing
pipeline as a query, see [Integration with Executables](executables.md).

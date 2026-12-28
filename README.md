# Interactions

Interactions is a .NET library for connecting modules through strongly typed queries, commands, and events.
One module provides behavior. Another consumes it. Neither needs to know about the other.

## Installation

Run this command in your application directory.

```powershell
dotnet add package Interactions
```

The library targets `net9.0`, `netstandard2.1`, and `net48`.
NuGet installs [Executables](https://www.nuget.org/packages/Executables/2.0.0) 2.0.0 or later as a dependency.
If you are upgrading from Executables 1.x, see the [migration guide](https://github.com/dducode/interactions/blob/HEAD/docs/manual/executables.md#moving-from-executables-1x).

## A stock lookup

A product page needs the number of units in stock. The warehouse module knows how to find it.
At startup, give each module a different interface to the same query.

```csharp
using Interactions;

var stock = new Query<string, int>();
using var registration = ConnectWarehouse(stock);
Console.WriteLine(ProductLabel(stock, "A17")); // A17: 12 in stock

static IDisposable ConnectWarehouse(IHandleable<string, int> target)
{
    var quantities = new Dictionary<string, int> { ["A17"] = 12 };
    return target.Handle(sku => quantities.GetValueOrDefault(sku));
}

static string ProductLabel(IQuery<string, int> lookup, string sku)
    => $"{sku}: {lookup.Send(sku)} in stock";
```

The page can call `Send`. The warehouse can register a handler with `Handle`. Disposing the
registration disconnects the warehouse. The page can keep the same `IQuery<string, int>` when
another provider takes over.

## Choose an interaction

| What the caller needs | Contract | Call | Default behavior without a handler |
| --- | --- | --- | --- |
| A value | `IQuery<TIn, TOut>` | `Send(input)` | Throws `MissingHandlerException` |
| An action | `ICommand<T>` | `Execute(input)` | Returns `false` |
| A notification for current subscribers | `IEvent<T>` | `Publish(input)` | Does nothing without subscribers. Otherwise requires a publisher. |

Give a listener `ISubscribable<T>` when it only needs to receive notifications. Pass the same
event as `IEvent<T>` to the module that calls `Publish`. See the [stock screen example](https://github.com/dducode/interactions/blob/HEAD/docs/manual/common-patterns.md).

For asynchronous work, use `IAsyncQuery<TIn, TOut>` and `IAsyncCommand<T>`.
[Events](https://github.com/dducode/interactions/blob/HEAD/docs/manual/events.md) support sequential and parallel delivery.

## Local development

For a local checkout, reference the library from your application. The command below assumes that
the application directory and the Interactions solution directory are siblings.

```powershell
dotnet add reference ../interactions/interactions/interactions.csproj
```

## Documentation

- [Getting started](https://github.com/dducode/interactions/blob/HEAD/docs/manual/getting-started.md) walks through attaching, replacing, and testing a provider.
- [Core concepts](https://github.com/dducode/interactions/blob/HEAD/docs/manual/core-concepts.md) explains dependency inversion and contract ownership.
- [Common patterns](https://github.com/dducode/interactions/blob/HEAD/docs/manual/common-patterns.md) connects a query, a command, and an event in a single example.
- [Manual](https://github.com/dducode/interactions/blob/HEAD/docs/manual/introduction.md) links to the full guide.
- [Integration with Executables](https://github.com/dducode/interactions/blob/HEAD/docs/manual/executables.md#adapt-an-executor) shows how to adapt synchronous and asynchronous executors to interactions.
- [Changelog](https://github.com/dducode/interactions/blob/HEAD/CHANGES.md) lists changes in each release.

To build the manual and API reference locally, run these commands from the solution directory.

```powershell
dotnet tool restore
dotnet docfx docs/docfx.json --serve
```

## License

Interactions is distributed under the [MIT License](https://github.com/dducode/interactions/blob/HEAD/LICENSE.md).
The NuGet package includes the full text in `LICENSE.md`.

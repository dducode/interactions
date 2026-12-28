# Core Concepts

## Two views of a query

A module that needs a stock count can accept `IQuery<string, int>`. The provider accepts
`IHandleable<string, int>`. Both references can point to the same `Query<string, int>`.

```mermaid
flowchart LR
    Page["Product page"] -->|"Send(sku)"| Q["IQuery"]
    Warehouse["Warehouse"] -->|"Handle(lookup)"| H["IHandleable"]
    Point["Query"] -.->|implements| Q
    Point -.->|implements| H
```

The two interfaces make different operations available. The page can ask a question without acquiring
a registration method. The provider can attach a function without acquiring a method for sending the
query. The application decides where to create the concrete object.

A module can also own the point itself. This page keeps the query private and exposes the registration
side to the rest of the application.

```csharp
using Interactions;

var page = new StockPage();
using var connection = page.StockSource.Handle(sku => sku == "A17" ? 12 : 0);
Console.WriteLine(page.Available("A17")); // True

sealed class StockPage
{
    private readonly Query<string, int> stock = new();

    public IHandleable<string, int> StockSource => stock;
    public bool Available(string sku) => stock.Send(sku) > 0;
}
```

## Choose the shape of the interaction

| Point | Calling interface | Registration interface | What the caller gets |
| --- | --- | --- | --- |
| `Query<TIn, TOut>` | `IQuery<TIn, TOut>` | `IHandleable<TIn, TOut>` | A value of type `TOut` |
| `Command<T>` | `ICommand<T>` | `IHandleable<T, Unit>` | A `bool` indicating whether the action ran |
| `Event<T>` | `IEvent<T>` | `IHandleable<Publishing<T>, Unit>` | No return value |

`Unit` comes from Executables and represents an empty input or output. A command handler performs an
action. The concrete command supplies the Boolean result. For an event, the handler is the **publisher**.
It decides how to deliver each notification.

An [event](events.md) also exposes a separate interface for listeners. The warehouse gets
`IEvent<string>` to publish a product code. The screen gets `ISubscribable<string>` to subscribe
to changes. Both refer to the same event. Only the application setup needs access to `Handle`
to select a publisher.

## Define the meaning as well as the types

Two queries can have identical type arguments and different purposes. The application might ask for
units available or units reserved. Give the points distinct names and connect each one explicitly.
For contracts shared across assemblies, agree on units, missing values, and error behavior. Domain
types such as `ProductId` and `StockCount` help distinguish otherwise compatible signatures.

See [Queries](queries.md), [Commands](commands.md), and [Events](events.md) for the behavior of the
built-in implementations.

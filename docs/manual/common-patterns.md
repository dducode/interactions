# Common Patterns

## Update stock and refresh a screen

A warehouse owns inventory data. A screen displays current quantities. The application connects them
through three points.

| Interaction | Caller | Provider or listener |
| --- | --- | --- |
| Read a count | Screen | Warehouse |
| Save a recount | Operator | Warehouse |
| Announce an update | Warehouse | Screen |

The screen receives a product code on each change and asks for the latest count. The warehouse
writes the new count before announcing it, so the screen sees the updated value even when callbacks
run synchronously.

```csharp
using Executables;
using Interactions;
using Interactions.Events;
using Interactions.Lifecycle;

var stock = new Query<string, int>();
var recount = new Command<Recount>();
var changed = new Event<string>();

using var publisher = EventPublisher.Sequential<string>();
using var delivery = changed.Handle(publisher);
using var warehouse = ConnectWarehouse(stock, recount, changed);

using (ConnectScreen(stock, changed))
{
    recount.Execute(new Recount("A17", 12)); // A17: 12
    recount.Execute(new Recount("A17", 9));  // A17: 9
}

recount.Execute(new Recount("A17", 8)); // Screen disconnected
Console.WriteLine(stock.Send("A17"));   // 8

static IDisposable ConnectWarehouse(
    IHandleable<string, int> lookup,
    IHandleable<Recount, Unit> save,
    IEvent<string> changes)
{
    var counts = new Dictionary<string, int>();
    var registrations = new DisposableBag();
    try
    {
        registrations.Add(lookup.Handle(sku => counts.GetValueOrDefault(sku)));
        registrations.Add(save.Handle(change =>
        {
            counts[change.Sku] = change.Count;
            changes.Publish(change.Sku);
        }));
        return registrations;
    }
    catch
    {
        registrations.Dispose();
        throw;
    }
}

static IDisposable ConnectScreen(IQuery<string, int> lookup, ISubscribable<string> changes)
    => changes.Subscribe(sku => Console.WriteLine($"{sku}: {lookup.Send(sku)}"));

record Recount(string Sku, int Count);
```

The warehouse receives `changed` as `IEvent<string>` and calls `Publish` after each recount.
The screen receives the same object as [`ISubscribable<string>`](events.md). It can listen for
changes without being able to publish them through that interface. Disposing the screen's
subscription leaves the warehouse connected.

This example assumes calls occur on a single thread. With concurrent updates, protect the inventory
data and decide whether listeners need the latest count or the exact value from each update. For the
latter, publish the `Recount` itself.

## Test a consumer without a warehouse

The consumer needs only the call side of the contract. Register a fixed answer for the duration of
a test. Each test can create its own query.

```csharp
using Interactions;

var stock = new Query<string, int>();
using var stub = stock.Handle(_ => 3);

Console.WriteLine(CanShip(stock, "A17", 2)); // True
Console.WriteLine(CanShip(stock, "A17", 4)); // False

static bool CanShip(IQuery<string, int> lookup, string sku, int requested)
    => requested > 0 && lookup.Send(sku) >= requested;
```

To test the provider separately, give it a real registration point and call the point through its
public interface. Dispose the registration and verify the [missing handler behavior](queries.md).

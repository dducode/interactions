# Events and Subscribers

Use an event to announce something that has already happened. A warehouse can publish a stock change
without knowing which screens or reports are listening.

## Give listeners access to subscriptions

Pass the same `Event<T>` to each module through the interface it needs.

| Module | Interface | What it can do |
| --- | --- | --- |
| Screen | `ISubscribable<T>` | Subscribe to changes. |
| Warehouse | `IEvent<T>` | Publish a change and subscribe to changes. |
| Application setup | `IHandleable<Publishing<T>, Unit>` | Attach the publisher that controls delivery. |

`IEvent<T>` inherits both `ISubscribable<T>` and `IExecutable<T, Unit>`. `ISubscribable<T>` exposes
`Subscribe` alone. A listener cannot call `Publish` or `GetExecutor` through that interface.

```csharp
using Interactions;
using Interactions.Events;

var changed = new Event<int>();
using var publisher = EventPublisher.Sequential<int>();
using var delivery = changed.Handle(publisher);

IEvent<int> stockChanged = changed;
ISubscribable<int> updates = changed;
using var display = updates.Subscribe(count => Console.WriteLine($"Stock: {count}"));

int notifications = 0;
updates.SubscribeOnce(_ => notifications++);

stockChanged.Publish(12); // Stock: 12
stockChanged.Publish(9);  // Stock: 9
Console.WriteLine(notifications); // 1
```

The interface declares `Subscribe(ISubscriber<T>)`. Import `Interactions.Events` for the
`Subscribe` overloads that accept actions and for `SubscribeOnce`. See the [screen and warehouse example](common-patterns.md) for a complete setup.

`Subscribe` returns an `IDisposable` that removes that subscription. `SubscribeOnce` returns `void`.
It removes its wrapper after the callback, even if the callback throws. For overlapping or reentrant
publications, a delivery already in progress may have captured the same listener.

The type parameter in `ISubscribable<out T>` is covariant. For example, a listener that accepts
`ISubscribable<object>` can receive an `ISubscribable<string>`. This conversion applies to reference types.

## Subscribe an existing executor

Use `AsSubscriber()` to pass an `IExecutor<T, Unit>` directly to `Subscribe`. The event
invokes the executor once for each notification delivered to this subscriber.

```csharp
using Executables;
using Interactions;
using Interactions.Executables;

static IDisposable ConnectDisplay(ISubscribable<int> updates, IExecutor<int, Unit> display)
    => updates.Subscribe(display.AsSubscriber());
```

If the display exposes an `IExecutable<int, Unit>`, the same call obtains its executor
when the subscription is created.

## What happens on Publish?

1. The event takes a snapshot of its current subscribers. With no subscribers it returns immediately.
2. If there are subscribers but no publisher, `Publish` throws `MissingHandlerException`.
3. The publisher receives a `Publishing<T>` containing the value and the snapshot.

Subscribing or unsubscribing during delivery affects future snapshots. Registering the same
`ISubscriber<T>` instance twice on one event throws `InvalidOperationException`.

## Choose a publisher

| Publisher | Delivery |
| --- | --- |
| `EventPublisher.Sequential<T>()` | Calls subscribers in registration order. |
| `EventPublisher.Sequential<T>(PublishOrder.Reverse)` | Calls subscribers in reverse registration order. |
| `EventPublisher.Parallel<T>(options)` | Uses `Parallel.For` with optional `ParallelOptions`. Callback order is unspecified. |

If A, B, and C subscribe in that order, then B unsubscribes and D joins, the next sequential
publication visits A, C, D. With `PublishOrder.Reverse` it visits D, C, A.

Parallel delivery waits for the callbacks to finish. Protect shared state used by those callbacks.

Both built-in strategies collect exceptions from subscriber callbacks. A single failure is rethrown.
Multiple failures produce an `AggregateException`. Successful callbacks may already have changed state.

## Reuse a subscriber

`Subscriber.Create` turns an action into an `ISubscriber<T>`. Each subscription has its own lifetime.

```csharp
using Interactions;
using Interactions.Events;
using Interactions.Subscribers;

var arrivals = new Event<string>();
var departures = new Event<string>();
using var publisher = EventPublisher.Sequential<string>();
using var incoming = arrivals.Handle(publisher);
using var outgoing = departures.Handle(publisher);

ISubscriber<string> log = Subscriber.Create<string>(message => Console.WriteLine(message));
using var a = arrivals.Subscribe(log);
using var b = departures.Subscribe(log);

arrivals.Publish("A17 received");
departures.Publish("B42 shipped");
```

A custom publisher can inspect `Publishing<T>.arg` and `Publishing<T>.subscribers`. The event reuses
the list after `Publish` returns. Copy any data you need to retain during the call.

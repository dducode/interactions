# Registration Lifetime

`Handle(...)` returns an `IDisposable` that controls the registration lifetime.
Dispose that handle when the attachment should be removed.

```csharp
using Executables;
using Interactions;
using Interactions.Executables;

var query = new Query<int, string>();
using var handler = Executable.Create((int value) => value.ToString()).AsHandler();

IDisposable registration = query.Handle(handler);
Console.WriteLine(query.Send(42)); // 42
registration.Dispose();

// Sending now would throw MissingHandlerException.
using var next = query.Handle(handler);
Console.WriteLine(query.Send(7)); // 7
```

## Decide who owns each resource

| Resource | What disposing it does |
| --- | --- |
| Registration returned by `Handle` | Disconnects that attachment. You can reuse the handler. |
| Built-in handler | Detaches its tracked registrations and prevents further calls. |
| Subscription returned by `Subscribe` | Removes one listener from future event snapshots. |
| `DisposableBag` | Disposes the items it owns in reverse order. |

`Handler<TIn, TOut>` and `AsyncHandler<TIn, TOut>` share a disposal model through `DisposableHandler`.
Invoking a disposed handler throws `HandlerDisposedException`. Disposing a shared handler therefore
affects every built-in attachment point that still uses it.

### Choose an AsHandler overload

The type of the receiver determines which `AsHandler()` overload C# selects.

| Synchronous receiver | Asynchronous receiver | Effect of disposing the returned handler |
| --- | --- | --- |
| `IExecutable<TIn, TOut>` | `IAsyncExecutable<TIn, TOut>` | Also disposes the source executable if it implements `IDisposable`. |
| `IExecutor<TIn, TOut>` | `IAsyncExecutor<TIn, TOut>` | Leaves the executor available for other callers. Its owner manages its lifetime. |
| `Handler<TIn, TOut>` | `AsyncHandler<TIn, TOut>` | Disposes the original handler because the method returns the same instance. |

If other callers share a disposable executable, use `executable.GetExecutor().AsHandler()`
and dispose the executable after the last caller finishes. Disposing only the registration
returned by `Handle` leaves both the handler and its source available for reuse.

`OnDispose(...)` adds a cleanup callback. `DisposeOnUnhandledException()` returns a wrapper that
disposes itself and rethrows when an exception escapes. Register the wrapper if that attachment
should be disconnected on failure.

## Disconnect a module in one operation

A screen can accept `ISubscribable<string>` and own its subscription alongside other resources.
Return one handle from its setup routine so the caller can disconnect the entire screen.

```csharp
using Interactions;
using Interactions.Events;
using Interactions.Lifecycle;

var changed = new Event<string>();
using var publisher = EventPublisher.Sequential<string>();
using var delivery = changed.Handle(publisher);

using (ConnectScreen(changed))
{
    changed.Publish("A17"); // Refresh A17
} // Closing screen

changed.Publish("B42"); // No listeners remain.

static IDisposable ConnectScreen(ISubscribable<string> changes)
{
    var screen = new DisposableBag();
    screen.Add(changes.Subscribe(code => Console.WriteLine($"Refresh {code}")));
    screen.Add(Disposable.Create(() => Console.WriteLine("Closing screen")));
    return screen;
}
```

`DisposableBag.Add` throws `ObjectDisposedException` after disposal. The bag attempts every cleanup
even when one fails. It rethrows a single failure or combines several in an `AggregateException`.

For two resources, `first.Compose(second)` disposes them in that order. Use `DisposeHandle` when
a caller needs the handle before the resource becomes available. Its `Register` method accepts
one resource. Registering twice throws `InvalidOperationException`, and registering after disposal
throws `ObjectDisposedException`.

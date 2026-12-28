# Handleables and Handlers

`IHandleable<TIn, TOut>` represents an attachment point for behavior.

A handleable accepts a `Handler<TIn, TOut>` through `Handle(...)` and returns an `IDisposable`
registration handle. One object can expose the contract while another supplies the logic.

## Single-handler registration

The built-in `Handleable<TIn, TOut>` and `AsyncHandleable<TIn, TOut>` base classes allow one active
handler registration at a time. Registering another handler before the first registration is
disposed throws `InvalidOperationException`.

For a simple registration, pass a delegate. Use an explicit handler when several attachment points
share an implementation or you need to manage its lifetime separately.

```csharp
using Interactions;

var lookup = new Query<int, string>();
using var format = new ProductCode();
using var connection = lookup.Handle(format);

Console.WriteLine(lookup.Send(42)); // SKU-0042

sealed class ProductCode : Handler<int, string>
{
    protected override string HandleCore(int id) => $"SKU-{id:D4}";
}
```

`lookup.Handle(format)` attaches the handler. `format.Handle(42)` invokes the handler directly.
When implementing a handler, override `HandleCore` so that the public `Handle` method can check
whether the handler has been disposed.

## Relationship to Executables

`Handler<TIn, TOut>` is also an `IExecutable<TIn, TOut>`. To register an existing
`IExecutor<TIn, TOut>` as a handler, call `AsHandler()` on the executor. You can also
call `AsHandler()` directly on an `IExecutable<TIn, TOut>` to obtain its executor automatically.
The same method on an `IAsyncExecutor<TIn, TOut>` or `IAsyncExecutable<TIn, TOut>` returns
an [asynchronous handler](sync-and-async.md#register-an-asynchronous-branch).
For a disposable executable, [choose the overload](lifecycle.md#choose-an-ashandler-overload)
based on who should dispose the source.

```csharp
using Executables;
using Interactions;
using Interactions.Executables;

var query = new Query<string, string>();

IExecutor<string, string> executor =
    Executable.Create((string text) => text.Trim().ToUpperInvariant()).GetExecutor();
using var normalize = executor.AsHandler();
using IDisposable registration = query.Handle(normalize);

Console.WriteLine(query.Send(" a17 ")); // A17
```

## Merging attachment points

Several handleables with the same contract can be merged into one registration target.
This is useful when one handler should be attached to multiple sources at once.

```csharp
using Executables;
using Interactions;
using Interactions.Executables;

var toolbar = new Command<string>();
var shortcut = new Command<string>();
using var save = Executable.Create((string file) => Console.WriteLine(file)).AsHandler();
using var registration = toolbar.Merge(shortcut).Handle(save);

toolbar.Execute("prices.csv");
shortcut.Execute("stock.csv");
```

The returned registration detaches the handler from both attachment points together.
If the second registration fails, the merge disposes the first registration before propagating the
exception. The merged target accepts a handler object. `Merge` returns the three-parameter
`IHandleable<TIn, TOut, THandler>`, which preserves the required handler type.

## Creating custom handleables

`Handleable.Create(...)` and `AsyncHandleable.Create(...)` let you build attachment points directly
from registration logic. The supplied function attaches the handler and returns a handle that
undoes the attachment. The custom registration logic determines how many handlers it accepts.

`Handleable.FromEvent(...)` adapts ordinary .NET events into handleables with explicit
registration and unregistration behavior.

```csharp
using Interactions;

var scanner = new Scanner();
var scans = Handleable.FromEvent<string>(
    add => scanner.Scanned += add,
    remove => scanner.Scanned -= remove);

using (scans.Handle(code => Console.WriteLine(code)))
{
    scanner.Scan("A17"); // A17
}
scanner.Scan("B42"); // The listener has been removed.

sealed class Scanner
{
    public event Action<string>? Scanned;
    public void Scan(string code) => Scanned?.Invoke(code);
}
```

Keep the registration returned by the adapter and dispose it to remove the event listener.
See [Registration Lifetime](lifecycle.md) for the difference between disposing a registration
and disposing the handler.

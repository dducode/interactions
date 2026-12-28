# Introduction

A product page needs to display the quantity available for a product. The current warehouse can supply
it, a local cache can cover offline use, and a test can provide a fixed answer. The page needs one
contract for all three cases.

Interactions gives that contract a place in the application. A `Query<string, int>` exposes
`IQuery<string, int>` to the page and `IHandleable<string, int>` to the provider. The code that
assembles the application decides which provider is attached and for how long.

This is the **Dependency Inversion Principle** applied to a single operation. The page defines the
question in terms of the product it displays. The warehouse translates that question into a lookup.
Both modules depend on the agreed input, output, and meaning of the operation.

## Where to start

- [Getting Started](getting-started.md) builds a query and changes providers without recreating the caller.
- [Core Concepts](core-concepts.md) separates the roles of caller, provider, and application startup code.

## Choose the contract

- [Queries](queries.md) ask for a result, such as a stock count.
- [Commands](commands.md) request an action, such as saving a recount.
- [Events and Subscribers](events.md) announce a fact, such as a change in stock.

## Connect modules

- [Handleables and Handlers](handleables-and-handlers.md) covers registration, merging, and custom handlers.
- [Registration Lifetime](lifecycle.md) explains how to disconnect one registration or a whole module.
- [Sync and Async](sync-and-async.md) covers cancellation and adapting existing synchronous code.
- [Integration with Executables](executables.md) explains composition, runtime policies, and migration.
- [Common Patterns](common-patterns.md) brings the contracts together in a working example.

Interactions runs in the current process. Use it when the separation of modules or the lifetime of a
connection matters. A direct call is often enough when one object already owns both the behavior and
its lifetime.

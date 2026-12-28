# Changelog

## 1.1.0

### Added

- `AsHandler()`, `AsQuery()`, and `AsCommand()` now accept both `IExecutor` and `IAsyncExecutor`
  directly. You can call `AsHandler()` on the result of `Branch.When(...).OrElse(...)` or
  `AsyncBranch.When(...).OrElse(...)`. The async adapters forward the caller's cancellation token.
- `AsSubscriber()` now accepts `IExecutor<T, Unit>` directly.

Disposing a handler created from an executor leaves the executor available for reuse.
The existing `IExecutable` and `IAsyncExecutable` overloads of `AsHandler()` still dispose
the source executable if it implements `IDisposable`.

## 1.0.1

### Fixed

- Removed `sealed` from `Command<T>`, `AsyncCommand<T>`, `Query<T1, T2>`, `AsyncQuery<T1, T2>`, and `Event<T>` so applications can derive their own interaction types.

## 1.0.0

Initial release.

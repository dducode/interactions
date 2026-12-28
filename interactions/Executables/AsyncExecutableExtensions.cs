using System.Diagnostics.Contracts;
using Executables;
using Interactions.Core.Executables;
using Interactions.Internal;

namespace Interactions.Executables;

/// <summary>
/// Adapts asynchronous executors and executables to handlers, queries, and commands.
/// </summary>
public static class AsyncExecutableExtensions {

  /// <summary>
  /// Calls <c>GetExecutor()</c> once and adapts the resulting executor to an asynchronous handler.
  /// </summary>
  /// <returns>An asynchronous handler that reuses the same executor for every call.</returns>
  /// <remarks>
  /// Disposing the handler also disposes the source executable if it implements <see cref="IDisposable"/>.
  /// Use <c>executable.GetExecutor().AsHandler()</c> to manage the source lifetime separately.
  /// </remarks>
  [Pure]
  public static AsyncHandler<T1, T2> AsHandler<T1, T2>(this IAsyncExecutable<T1, T2> executable) {
    executable.ThrowIfNullReference();
    return new AsyncExecutableHandler<T1, T2>(executable.GetExecutor(), executable as IDisposable);
  }

  /// <summary>
  /// Adapts an asynchronous executor to a handler and forwards the caller's cancellation token.
  /// </summary>
  /// <param name="executable">The executor to invoke on each call to <c>Handle</c>.</param>
  /// <returns>An asynchronous handler that checks for cancellation before invoking the executor.</returns>
  /// <remarks>Disposing the handler does not dispose the executor.</remarks>
  [Pure]
  public static AsyncHandler<T1, T2> AsHandler<T1, T2>(this IAsyncExecutor<T1, T2> executable) {
    executable.ThrowIfNullReference();
    return new AsyncExecutableHandler<T1, T2>(executable);
  }

  /// <summary>
  /// Returns the same asynchronous handler instance.
  /// </summary>
  /// <returns>The original async handler.</returns>
  [Pure]
  public static AsyncHandler<T1, T2> AsHandler<T1, T2>(this AsyncHandler<T1, T2> handler) {
    handler.ThrowIfNullReference();
    return handler;
  }

  /// <summary>
  /// Calls <c>GetExecutor()</c> once and adapts the resulting executor to an asynchronous query.
  /// </summary>
  /// <returns>An asynchronous query that reuses the same executor for every call.</returns>
  [Pure]
  public static IAsyncQuery<T1, T2> AsQuery<T1, T2>(this IAsyncExecutable<T1, T2> executable) {
    executable.ThrowIfNullReference();
    return executable.GetExecutor().AsQuery();
  }

  /// <summary>
  /// Adapts an asynchronous executor to a query and forwards the caller's cancellation token.
  /// </summary>
  /// <param name="executable">The executor to invoke on each call to <c>Send</c>.</param>
  /// <returns>An asynchronous query that returns the executor result.</returns>
  [Pure]
  public static IAsyncQuery<T1, T2> AsQuery<T1, T2>(this IAsyncExecutor<T1, T2> executable) {
    executable.ThrowIfNullReference();
    return new AsyncExecutableQuery<T1, T2>(executable);
  }

  /// <summary>
  /// Returns the same asynchronous query instance.
  /// </summary>
  /// <returns>The original async query.</returns>
  [Pure]
  public static IAsyncQuery<T1, T2> AsQuery<T1, T2>(this IAsyncQuery<T1, T2> query) {
    query.ThrowIfNullReference();
    return query;
  }

  /// <summary>
  /// Calls <c>GetExecutor()</c> once and adapts the resulting executor to an asynchronous command.
  /// </summary>
  /// <returns>An asynchronous command that reuses the same executor for every call.</returns>
  [Pure]
  public static IAsyncCommand<T> AsCommand<T>(this IAsyncExecutable<T, bool> executable) {
    executable.ThrowIfNullReference();
    return executable.GetExecutor().AsCommand();
  }

  /// <summary>
  /// Adapts an asynchronous executor to a command and forwards the caller's cancellation token.
  /// </summary>
  /// <param name="executable">The executor to invoke on each call to <c>Execute</c>.</param>
  /// <returns>An asynchronous command that returns the Boolean supplied by the executor.</returns>
  [Pure]
  public static IAsyncCommand<T> AsCommand<T>(this IAsyncExecutor<T, bool> executable) {
    executable.ThrowIfNullReference();
    return new AsyncExecutableCommand<T>(executable);
  }

  /// <summary>
  /// Returns the same asynchronous command instance.
  /// </summary>
  /// <returns>The original async command.</returns>
  [Pure]
  public static IAsyncCommand<T> AsCommand<T>(this IAsyncCommand<T> command) {
    command.ThrowIfNullReference();
    return command;
  }

}

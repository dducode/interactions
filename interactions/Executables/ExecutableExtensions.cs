using System.Diagnostics.Contracts;
using Executables;
using Interactions.Core.Executables;
using Interactions.Internal;
using Interactions.Subscribers;

namespace Interactions.Executables;

/// <summary>
/// Adapts synchronous executors and executables to handlers, queries, commands, and subscribers.
/// </summary>
public static class ExecutableExtensions {

  /// <summary>
  /// Calls <c>GetExecutor()</c> once and adapts the resulting executor to a handler.
  /// </summary>
  /// <returns>A handler that reuses the same executor for every call.</returns>
  /// <remarks>
  /// Disposing the handler also disposes the source executable if it implements <see cref="IDisposable"/>.
  /// Use <c>executable.GetExecutor().AsHandler()</c> to manage the source lifetime separately.
  /// </remarks>
  [Pure]
  public static Handler<T1, T2> AsHandler<T1, T2>(this IExecutable<T1, T2> executable) {
    executable.ThrowIfNullReference();
    return new ExecutableHandler<T1, T2>(executable.GetExecutor(), executable as IDisposable);
  }

  /// <summary>
  /// Adapts an executor to a handler.
  /// </summary>
  /// <param name="executor">The executor to invoke on each call to <c>Handle</c>.</param>
  /// <returns>A handler that returns the executor result.</returns>
  /// <remarks>The caller retains ownership of the executor. Disposing the handler does not dispose it.</remarks>
  [Pure]
  public static Handler<T1, T2> AsHandler<T1, T2>(this IExecutor<T1, T2> executor) {
    executor.ThrowIfNullReference();
    return new ExecutableHandler<T1, T2>(executor);
  }

  /// <summary>
  /// Returns the same handler instance.
  /// </summary>
  /// <returns>The original handler.</returns>
  [Pure]
  public static Handler<T1, T2> AsHandler<T1, T2>(this Handler<T1, T2> handler) {
    handler.ThrowIfNullReference();
    return handler;
  }

  /// <summary>
  /// Calls <c>GetExecutor()</c> once and adapts the resulting executor to a query.
  /// </summary>
  /// <returns>A query that reuses the same executor for every call.</returns>
  [Pure]
  public static IQuery<T1, T2> AsQuery<T1, T2>(this IExecutable<T1, T2> executable) {
    executable.ThrowIfNullReference();
    return executable.GetExecutor().AsQuery();
  }

  /// <summary>
  /// Adapts an executor to a query.
  /// </summary>
  /// <param name="executable">The executor to invoke on each call to <c>Send</c>.</param>
  /// <returns>A query that returns the executor result.</returns>
  [Pure]
  public static IQuery<T1, T2> AsQuery<T1, T2>(this IExecutor<T1, T2> executable) {
    executable.ThrowIfNullReference();
    return new ExecutableQuery<T1, T2>(executable);
  }

  /// <summary>
  /// Returns the same query instance.
  /// </summary>
  /// <returns>The original query.</returns>
  [Pure]
  public static IQuery<T1, T2> AsQuery<T1, T2>(this IQuery<T1, T2> query) {
    query.ThrowIfNullReference();
    return query;
  }

  /// <summary>
  /// Calls <c>GetExecutor()</c> once and adapts the resulting executor to a command.
  /// </summary>
  /// <returns>A command that reuses the same executor for every call.</returns>
  [Pure]
  public static ICommand<T> AsCommand<T>(this IExecutable<T, bool> executable) {
    executable.ThrowIfNullReference();
    return executable.GetExecutor().AsCommand();
  }

  /// <summary>
  /// Adapts a Boolean executor to a command.
  /// </summary>
  /// <param name="executable">The executor to invoke on each call to <c>Execute</c>.</param>
  /// <returns>A command that returns the Boolean supplied by the executor.</returns>
  [Pure]
  public static ICommand<T> AsCommand<T>(this IExecutor<T, bool> executable) {
    executable.ThrowIfNullReference();
    return new ExecutableCommand<T>(executable);
  }

  /// <summary>
  /// Returns the same command instance.
  /// </summary>
  /// <returns>The original command.</returns>
  [Pure]
  public static ICommand<T> AsCommand<T>(this ICommand<T> command) {
    command.ThrowIfNullReference();
    return command;
  }

  /// <summary>
  /// Calls <c>GetExecutor()</c> once and adapts the resulting executor to a subscriber.
  /// </summary>
  /// <returns>A subscriber that reuses the same executor for every call.</returns>
  [Pure]
  public static ISubscriber<T> AsSubscriber<T>(this IExecutable<T, Unit> executable) {
    executable.ThrowIfNullReference();
    return executable.GetExecutor().AsSubscriber();
  }

  /// <summary>
  /// Adapts an executor returning <c>Unit</c> to a subscriber.
  /// </summary>
  /// <param name="executable">The executor to invoke on each call to <c>Receive</c>.</param>
  /// <returns>A subscriber that passes each published value to the executor.</returns>
  [Pure]
  public static ISubscriber<T> AsSubscriber<T>(this IExecutor<T, Unit> executable) {
    executable.ThrowIfNullReference();
    return new ExecutableSubscriber<T>(executable);
  }

  /// <summary>
  /// Returns the same subscriber instance.
  /// </summary>
  /// <returns>The original subscriber.</returns>
  [Pure]
  public static ISubscriber<T> AsSubscriber<T>(this ISubscriber<T> subscriber) {
    subscriber.ThrowIfNullReference();
    return subscriber;
  }

}

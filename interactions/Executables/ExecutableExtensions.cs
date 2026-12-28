using System.Diagnostics.Contracts;
using Executables;
using Interactions.Core.Executables;
using Interactions.Internal;
using Interactions.Subscribers;

namespace Interactions.Executables;

public static class ExecutableExtensions {

  /// <summary>
  /// Converts an executable to a handler.
  /// </summary>
  /// <returns>Handler wrapping the executable.</returns>
  [Pure]
  public static Handler<T1, T2> AsHandler<T1, T2>(this IExecutable<T1, T2> executable) {
    executable.ThrowIfNullReference();
    return new ExecutableHandler<T1, T2>(executable);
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
  /// Converts an executable to a query.
  /// </summary>
  /// <returns>Query wrapping the executable.</returns>
  [Pure]
  public static IQuery<T1, T2> AsQuery<T1, T2>(this IExecutable<T1, T2> executable) {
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
  /// Converts an executable to a command.
  /// </summary>
  /// <returns>Command wrapping the executable.</returns>
  [Pure]
  public static ICommand<T> AsCommand<T>(this IExecutable<T, bool> executable) {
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
  /// Converts an executable to a subscriber.
  /// </summary>
  /// <returns>Subscriber wrapping the executable.</returns>
  [Pure]
  public static ISubscriber<T> AsSubscriber<T>(this IExecutable<T, Unit> executable) {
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
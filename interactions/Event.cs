using Executables;
using Interactions.Events;
using Interactions.Internal;
using Interactions.Subscribers;

namespace Interactions;

/// <summary>
/// Supports publishing values and subscribing to notifications.
/// Use <see cref="ISubscribable{T}"/> for listeners that only need to subscribe.
/// </summary>
/// <typeparam name="T">Type of the published value.</typeparam>
public interface IEvent<T> : IExecutable<T, Unit>, ISubscribable<T> {

  /// <summary>
  /// Publishes an event value to current subscribers.
  /// </summary>
  /// <param name="input">Published value.</param>
  void Publish(T input);

}

/// <summary>
/// Default event implementation backed by a publishing handler and a subscriber collection.
/// </summary>
/// <typeparam name="T">Type of the published value.</typeparam>
public sealed class Event<T> : Handleable<Publishing<T>, Unit>, IEvent<T> {

  private readonly List<ISubscriber<T>> _subscribers = [];
  private readonly object _lock = new();

  public void Publish(T input) {
    List<ISubscriber<T>> subscribers = Pool<List<ISubscriber<T>>>.Get();
    using var handle = new ListHandle<ISubscriber<T>>(subscribers);

    lock (_lock) {
      if (_subscribers.Count == 0)
        return;
      subscribers.AddRange(_subscribers);
    }

    Handler<Publishing<T>, Unit> handler = Handler;
    if (handler == null)
      throw new MissingHandlerException("Cannot handle event");
    handler.Handle(new Publishing<T>(input, subscribers));
  }

  public Executor GetExecutor() {
    return new Executor(this);
  }

  IExecutor<T, Unit> IExecutable<T, Unit>.GetExecutor() {
    return GetExecutor();
  }

  public IDisposable Subscribe(ISubscriber<T> subscriber) {
    ExceptionsHelper.ThrowIfNull(subscriber, nameof(subscriber));

    lock (_lock) {
      if (_subscribers.Contains(subscriber))
        throw new InvalidOperationException($"Already contains {subscriber}");
      _subscribers.Add(subscriber);
    }

    return new SubscriberNode(this, subscriber);
  }

  private void RemoveSubscriber(ISubscriber<T> subscriber) {
    lock (_lock)
      _subscribers.Remove(subscriber);
  }

  public readonly struct Executor(IEvent<T> e) : IExecutor<T, Unit>, IEquatable<Executor> {

    private readonly IEvent<T> _event = e;

    public Unit Execute(T input) {
      _event.Publish(input);
      return default;
    }

    public bool Equals(Executor other) {
      return _event.Equals(other._event);
    }

    public override bool Equals(object obj) {
      return obj is Executor other && Equals(other);
    }

    public override int GetHashCode() {
      return _event.GetHashCode();
    }

    public static bool operator ==(Executor left, Executor right) {
      return left.Equals(right);
    }

    public static bool operator !=(Executor left, Executor right) {
      return !(left == right);
    }

  }

  private class SubscriberNode(Event<T> parent, ISubscriber<T> subscriber) : IDisposable {

    private int _disposed;

    public void Dispose() {
      if (Interlocked.Exchange(ref _disposed, 1) != 0)
        return;

      parent.RemoveSubscriber(subscriber);
    }

  }

}
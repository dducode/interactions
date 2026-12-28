using Interactions.Subscribers;

namespace Interactions;

/// <summary>
/// Provides access to event subscriptions without exposing publication.
/// </summary>
/// <typeparam name="T">Type of the value delivered to subscribers.</typeparam>
/// <seealso cref="IEvent{T}"/>
public interface ISubscribable<out T> {

  /// <summary>
  /// Registers a listener for future notifications.
  /// </summary>
  /// <param name="subscriber">Subscriber to add.</param>
  /// <returns>Handle that unsubscribes the subscriber when disposed.</returns>
  IDisposable Subscribe(ISubscriber<T> subscriber);

}
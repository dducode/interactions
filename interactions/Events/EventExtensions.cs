using Executables;

namespace Interactions.Events;

/// <summary>
/// Provides a parameterless publish method for unit events.
/// </summary>
public static class EventExtensions {

  /// <summary>
  /// Publishes a notification.
  /// </summary>
  /// <param name="e">Event to publish to.</param>
  public static void Publish(this IEvent<Unit> e) {
    e.Publish(default);
  }

}
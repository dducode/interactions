using Executables;
using Interactions.Subscribers;

namespace Interactions.Core.Executables;

internal sealed class ExecutableSubscriber<T>(IExecutor<T, Unit> inner) : ISubscriber<T>, IExecutor<T, Unit> {

  public void Receive(T input) {
    inner.Execute(input);
  }

  IExecutor<T, Unit> IExecutable<T, Unit>.GetExecutor() {
    return this;
  }

  Unit IExecutor<T, Unit>.Execute(T input) {
    Receive(input);
    return default;
  }

}
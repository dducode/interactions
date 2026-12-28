using Executables;

namespace Interactions.Core.Executables;

internal sealed class ExecutableQuery<T1, T2>(IExecutor<T1, T2> inner) : IQuery<T1, T2>, IExecutor<T1, T2> {

  public T2 Send(T1 input) {
    return inner.Execute(input);
  }

  IExecutor<T1, T2> IExecutable<T1, T2>.GetExecutor() {
    return this;
  }

  T2 IExecutor<T1, T2>.Execute(T1 input) {
    return Send(input);
  }

}
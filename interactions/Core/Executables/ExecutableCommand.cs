using Executables;

namespace Interactions.Core.Executables;

internal sealed class ExecutableCommand<T>(IExecutor<T, bool> inner) : ICommand<T>, IExecutor<T, bool> {

  public bool Execute(T input) {
    return inner.Execute(input);
  }

  IExecutor<T, bool> IExecutable<T, bool>.GetExecutor() {
    return this;
  }

}
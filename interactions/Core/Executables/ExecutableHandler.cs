using Executables;

namespace Interactions.Core.Executables;

internal sealed class ExecutableHandler<T1, T2>(IExecutor<T1, T2> executor, IDisposable owner = null) : Handler<T1, T2> {

  protected override T2 HandleCore(T1 input) {
    return executor.Execute(input);
  }

  protected override void DisposeCore() {
    owner?.Dispose();
  }

}
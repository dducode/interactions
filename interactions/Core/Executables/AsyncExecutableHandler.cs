using Executables;

namespace Interactions.Core.Executables;

internal sealed class AsyncExecutableHandler<T1, T2>(IAsyncExecutor<T1, T2> executor, IDisposable owner = null) : AsyncHandler<T1, T2> {

  protected override ValueTask<T2> HandleCore(T1 input, CancellationToken token = default) {
    return executor.Execute(input, token);
  }

  protected override void DisposeCore() {
    owner?.Dispose();
  }

}
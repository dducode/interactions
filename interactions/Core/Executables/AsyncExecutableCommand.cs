using Executables;

namespace Interactions.Core.Executables;

internal sealed class AsyncExecutableCommand<T>(IAsyncExecutor<T, bool> inner) : IAsyncCommand<T>, IAsyncExecutor<T, bool> {

  public ValueTask<bool> Execute(T input, CancellationToken token) {
    return inner.Execute(input, token);
  }

  IAsyncExecutor<T, bool> IAsyncExecutable<T, bool>.GetExecutor() {
    return this;
  }

}
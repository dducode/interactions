using Executables;
using Interactions.Core.Handlers;
using Interactions.Executables;
using JetBrains.Annotations;
using Xunit;

namespace Interactions.Tests.Handlers;

[TestSubject(typeof(AsyncProxyHandler<,>))]
public class AsyncProxyHandlerTest {

  [Fact]
  public void DisposeInnerHandler() {
    Handler<Unit, Unit> inner = Executable.Identity().AsHandler();
    AsyncHandler<Unit, Unit> handler = inner.ToAsyncHandler();
    handler.Dispose();
    Assert.True(inner.Disposed);
  }

}
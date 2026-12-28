using Executables;
using Interactions.Executables;
using JetBrains.Annotations;
using Xunit;

namespace Interactions.Tests.Handlers;

[TestSubject(typeof(Handler<,>))]
public class HandlerTest {

  [Fact]
  public void DisposeHandler() {
    Handler<Unit, Unit> handler = Executable.Identity().AsHandler();
    handler.Dispose();
    Assert.True(handler.Disposed);
  }

}
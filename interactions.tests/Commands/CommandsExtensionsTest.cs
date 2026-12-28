using Executables;
using Interactions.Commands;
using JetBrains.Annotations;
using Xunit;

namespace Interactions.Tests.Commands;

[TestSubject(typeof(CommandsExtensions))]
public class CommandsExtensionsTest {

  [Fact]
  public void ThrowExceptionFromNullCommand() {
    Assert.Throws<NullReferenceException>(() => ((Command<Unit>)null).ToAsyncCommand());
  }

}
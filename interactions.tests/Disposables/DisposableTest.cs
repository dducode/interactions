using Interactions.Lifecycle;
using JetBrains.Annotations;
using Xunit;

namespace Interactions.Tests.Disposables;

[TestSubject(typeof(Disposable))]
public class DisposableTest {

  [Fact]
  public void PassNullDisposable() {
    Assert.Throws<ArgumentNullException>(() => Disposable.Create(null));
  }

}
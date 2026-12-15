using Xunit;

namespace HarnessSample.Tests;

// Draft-mode drill: a failing test that a draft does not run and the full gate must catch.
public class DraftDrillTests
{
    [Fact]
    public void Fails_on_purpose() => Assert.Equal(1, 2);
}

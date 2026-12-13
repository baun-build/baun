using Xunit;

namespace Greeter.Tests;

public class GreetingsTests
{
    [Fact]
    public void GreetsByName() => Assert.Equal("Hello, Ada!", Greetings.For("Ada"));
}

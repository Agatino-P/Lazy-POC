using Shouldly;
using Xunit.Abstractions;

namespace LazyPoc;

public class LayTests
{
    private readonly ITestOutputHelper _testOutputHelper;

    public LayTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    [Fact]
    public void ShouldInitOnce()
    {
        LogCounter();
        ClassWithLazy lazyOne = new ClassWithLazy();
        LogCounter();
        _ = lazyOne.GetString;
        LogCounter();
        _ = lazyOne.GetString;
        ClassWithLazy lazyTwo = new ClassWithLazy();
        LogCounter();
        _ = lazyTwo.GetString;
        LogCounter();
        ClassWithLazy.Counter.ShouldBe(1);
    }

    private void LogCounter()
    {
        _testOutputHelper.WriteLine($"ClassWithLazy.Counter: {ClassWithLazy.Counter.ToString()}");
    }
    private void LogString()
    {
        _testOutputHelper.WriteLine($"ClassWithLazy.String: {ClassWithLazy.GetStringStatic}");
    }
}
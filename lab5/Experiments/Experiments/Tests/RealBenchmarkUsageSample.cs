using NUnit.Framework;

namespace Experiments;

[TestFixture]
public class RealBenchmarkUsageSample
{
    [Test]
    public void StringConstructorFasterThanStringBuilder()
    {
        const int repetitionCount = 10000;
        var benchmark = new Benchmark();

        var builderRes = benchmark.MeasureDurationInMs(new StringBuilderTask(), repetitionCount);
        var constructRes = benchmark.MeasureDurationInMs(new SpecialConstructorTask(), repetitionCount);

        Assert.Less(constructRes, builderRes);
    }
}
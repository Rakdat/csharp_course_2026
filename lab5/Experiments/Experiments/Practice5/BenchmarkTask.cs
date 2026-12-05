using System.Diagnostics;
using System.Text;
using NUnit.Framework;

namespace Experiments;
public class Benchmark : IBenchmark
{
    public double MeasureDurationInMs(ITask task, int repetitionCount)
    {
        ArgumentNullException.ThrowIfNull(task);

        if (repetitionCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(repetitionCount), "Количество повторений должно быть больше нуля.");
        
        GC.Collect();                   // Эти две строчки нужны, чтобы уменьшить вероятность того,
        GC.WaitForPendingFinalizers();  // что Garbadge Collector вызовется в середине измерений
                                        // и как-то повлияет на них.
        task.Run();
        var watch = Stopwatch.StartNew();
        
        for (var i =0; i< repetitionCount; i++)
            task.Run();
        
        watch.Stop();
        return watch.Elapsed.TotalMilliseconds / repetitionCount;

    }
}

public class StringBuilderTask : ITask
{
    private const int lenght = 10000;
    private string result;

    public void Run()
    {
        var builder = new StringBuilder();
        for(var i = 0; i < lenght; i++)
        {
            builder.Append('a');
        }
        result = builder.ToString();
    }
}

public class SpecialConstructorTask : ITask
{
    private const int lenght = 10000;
    string result;

    public void Run()
    {
        result = new string('a', lenght);
    }
}

[TestFixture]
public class RealBenchmarkUsageSample
{
    [Test]
    public void StringConstructorFasterThanStringBuilder()
    {
        const int repetitionCount = 10000;
        var benchmark = new Benchmark();
        
        var builderRes = benchmark.MeasureDurationInMs(new StringBuilderTask(),  repetitionCount);
        var constructRes = benchmark.MeasureDurationInMs(new SpecialConstructorTask(), repetitionCount);
        
        Assert.Less(constructRes, builderRes);
    }
}
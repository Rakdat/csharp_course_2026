using System.Diagnostics;
using System.Text;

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
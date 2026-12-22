namespace Experiments;

public class ExperimentsTask
{
    public static ChartData BuildChartDataForArrayCreation(
        IBenchmark benchmark, int repetitionsCount)
    {
        return BuildChartData(benchmark, repetitionsCount, "Create array",
            size => new ClassArrayCreationTask(size),
            size => new StructArrayCreationTask(size));
    }

    public static ChartData BuildChartDataForMethodCall(
        IBenchmark benchmark, int repetitionsCount)
    {
        return BuildChartData(benchmark, repetitionsCount, "Call method with argument",
            size => new MethodCallWithClassArgumentTask(size),
            size => new MethodCallWithStructArgumentTask(size));
    }

    private static ChartData BuildChartData(IBenchmark benchmark, int repetitionsCount, string title,
        Func<int, ITask> classTask, Func<int, ITask> structTask)
    {
        var classesTimes = new List<ExperimentResult>();
        var structuresTimes = new List<ExperimentResult>();

        foreach (var i in Constants.FieldCounts)
        {
            var classTime = benchmark.MeasureDurationInMs(classTask(i), repetitionsCount);
            var structTime = benchmark.MeasureDurationInMs(structTask(i), repetitionsCount);
            classesTimes.Add(new ExperimentResult(i, classTime));
            structuresTimes.Add(new ExperimentResult(i, structTime));
        }

        return new ChartData
        {
            Title = title,
            ClassPoints = classesTimes,
            StructPoints = structuresTimes,
        };
    }
}
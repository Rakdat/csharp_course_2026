namespace Experiments;

public class ChartData
{
    public string Title { get; set; }
    public IList<ExperimentResult> StructPoints { get; set; }
    public IList<ExperimentResult> ClassPoints { get; set; }
}
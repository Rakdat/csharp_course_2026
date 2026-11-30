namespace Experiments;

public class ExperimentResult
{
	public int FieldsCount { get; set; }
	public double AverageTime { get; set; }

	public ExperimentResult(int fieldsCount, double averageTime)
	{
		FieldsCount = fieldsCount;
		AverageTime = averageTime;
	}
}
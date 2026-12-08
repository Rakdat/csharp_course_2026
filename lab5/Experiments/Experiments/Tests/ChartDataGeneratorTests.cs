using NUnit.Framework;

namespace Experiments;

[TestFixture]
public class ChartDataGeneratorTests
{
    [Test]
    public void GenerateRandomChartData_ValidRepetitions_ReturnsExpectedCountsAndBounds()
    {
        const int repetitions = 25;

        var chartData = ChartDataGenerator.GenerateRandomChartData(repetitions);

        Assert.Multiple(() =>
        {
            Assert.That(chartData.Title, Is.EqualTo("Random"));
            Assert.That(chartData.StructPoints, Has.Count.EqualTo(repetitions));
            Assert.That(chartData.ClassPoints, Has.Count.EqualTo(repetitions));
        });

        foreach (var point in chartData.StructPoints.Concat(chartData.ClassPoints))
        {
            Assert.Multiple(() =>
            {
                Assert.That(point.FieldsCount, Is.InRange(16, 512));
                Assert.That(point.AverageTime, Is.InRange(0.0, 100.0));
            });
        }
    }

    [Test]
    public void GenerateRandomChartData_MultipleRepetitions_GeneratesNonZeroVariedValues()
    {
        var chartData = ChartDataGenerator.GenerateRandomChartData(30);
        var allPoints = chartData.StructPoints.Concat(chartData.ClassPoints).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(allPoints.Select(p => p.FieldsCount).Distinct().Count(), Is.GreaterThan(1));
            Assert.That(allPoints.Select(p => p.AverageTime).Distinct().Count(), Is.GreaterThan(1));
        });
    }

    [Test]
    public void GenerateRandomChartData_ZeroRepetitions_ReturnsEmptyCollections()
    {
        var chartData = ChartDataGenerator.GenerateRandomChartData(0);

        Assert.Multiple(() =>
        {
            Assert.That(chartData.StructPoints, Is.Empty);
            Assert.That(chartData.ClassPoints, Is.Empty);
        });
    }
}
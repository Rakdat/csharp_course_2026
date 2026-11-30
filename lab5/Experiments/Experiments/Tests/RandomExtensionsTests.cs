using NUnit.Framework;

namespace Experiments;

[TestFixture]
public class RandomExtensionsTests
{
    [Test]
    public void NextInclusive_SmallRange_ReturnsValuesWithinBoundsAndHitsEdges()
    {
        var random = new Random(42);
        var values = new HashSet<int>();

        for (var i = 0; i < 1000; i++)
        {
            var value = random.NextInclusive(1, 3);
            Assert.That(value, Is.InRange(1, 3));
            values.Add(value);
        }

        Assert.That(values, Is.EquivalentTo(new[] { 1, 2, 3 }));
    }

    [TestCase(0)]
    [TestCase(-15)]
    [TestCase(int.MinValue)]
    [TestCase(int.MaxValue)]
    public void NextInclusive_MinEqualsMax_ReturnsExactValue(int boundary)
    {
        var random = new Random(42);

        var value = random.NextInclusive(boundary, boundary);

        Assert.That(value, Is.EqualTo(boundary));
    }

    [Test]
    public void NextInclusive_NearIntMaxValue_DoesNotOverflowAndHitsIntMaxValue()
    {
        var random = new Random(42);
        var hitsMax = false;

        for (var i = 0; i < 1000; i++)
        {
            var value = random.NextInclusive(int.MaxValue - 1, int.MaxValue);
            Assert.That(value, Is.InRange(int.MaxValue - 1, int.MaxValue));

            if (value == int.MaxValue)
                hitsMax = true;
        }

        Assert.That(hitsMax, Is.True);
    }

    [Test]
    public void NextInclusive_MinGreaterThanMax_ThrowsArgumentOutOfRangeException()
    {
        var random = new Random(42);

        Assert.Throws<ArgumentOutOfRangeException>(() => random.NextInclusive(10, 5));
    }

    [Test]
    public void NextInclusive_NullRandom_ThrowsArgumentNullException()
    {
        Random random = null!;

        Assert.Throws<ArgumentNullException>(() => random.NextInclusive(0, 10));
    }

    [TestCase(0.0, 100.0)]
    [TestCase(-50.5, -10.25)]
    [TestCase(-1.0, 1.0)]
    public void NextDoubleInclusive_ValidRange_ReturnsValuesWithinBounds(double min, double max)
    {
        var random = new Random(42);
        var values = new HashSet<double>();

        for (var i = 0; i < 1000; i++)
        {
            var value = random.NextDoubleInclusive(min, max);
            Assert.That(value, Is.InRange(min, max));
            values.Add(value);
        }

        Assert.That(values.Count, Is.GreaterThan(1));
    }

    [TestCase(0.0)]
    [TestCase(42.5)]
    [TestCase(-7.125)]
    public void NextDoubleInclusive_MinEqualsMax_ReturnsExactValue(double boundary)
    {
        var random = new Random(42);

        var value = random.NextDoubleInclusive(boundary, boundary);

        Assert.That(value, Is.EqualTo(boundary));
    }

    [Test]
    public void NextDoubleInclusive_MinGreaterThanMax_ThrowsArgumentOutOfRangeException()
    {
        var random = new Random(42);

        Assert.Throws<ArgumentOutOfRangeException>(() => random.NextDoubleInclusive(5.5, 5.4));
    }

    [Test]
    public void NextDoubleInclusive_NullRandom_ThrowsArgumentNullException()
    {
        Random random = null!;

        Assert.Throws<ArgumentNullException>(() => random.NextDoubleInclusive(0.0, 1.0));
    }
}
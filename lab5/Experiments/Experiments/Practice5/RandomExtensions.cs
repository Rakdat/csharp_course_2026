namespace Experiments;

public static class RandomExtensions
{
    private const long MaxDoubleMantissa = 1L << 53;

    public static int NextInclusive(this Random random, int min, int max)
    {
        ArgumentNullException.ThrowIfNull(random);

        if (min > max)
            throw new ArgumentOutOfRangeException(nameof(min), "min не может быть больше max.");

        return (int)random.NextInt64(min, (long)max + 1);
    }

    public static double NextDoubleInclusive(this Random random, double min, double max)
    {
        ArgumentNullException.ThrowIfNull(random);

        if (min > max)
            throw new ArgumentOutOfRangeException(nameof(min), "min не может быть больше max.");

        var factor = (double)random.NextInt64(0, MaxDoubleMantissa + 1) / MaxDoubleMantissa;
        return min + factor * (max - min);
    }
}
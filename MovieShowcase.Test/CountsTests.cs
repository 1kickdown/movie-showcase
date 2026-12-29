using MovieShowcase.Generation;

namespace MovieShowcase.Test;

public class CountsTests
{
    [Theory]
    [InlineData(0, 0.0, 0)]
    [InlineData(10, 0.999, 10)]
    [InlineData(0.5, 0.4, 1)]
    [InlineData(0.5, 0.6, 0)]
    [InlineData(1.2, 0.19, 2)]
    [InlineData(1.2, 0.21, 1)]
    public void From_RoundsUpWithFractionProbability(double average, double u, int expected)
    {
        Assert.Equal(expected, Counts.From(average, u));
    }
}
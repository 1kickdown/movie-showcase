using MovieShowcase.Generation;

namespace MovieShowcase.Test;

public class ReviewTests
{
    private static readonly LocaleData English = TestData.Locales.Find("en-US")!;

    private static int Likes(long index, double average) =>
        ReviewGenerator.Likes(42, "en-US", index, average);

    private static Review[] Reviews(long index, double average) =>
        ReviewGenerator.Reviews(English, 42, index, average);

    [Fact]
    public void Likes_AverageIsCloseToRequested()
    {
        var average = Enumerable.Range(1, 10_000).Average(index => Likes(index, 3.7));

        Assert.InRange(average, 3.6, 3.8);
    }

    [Fact]
    public void Likes_DoNotDropWhenAverageGrows()
    {
        for (var index = 1; index <= 200; index++)
        {
            Assert.True(Likes(index, 4.2) >= Likes(index, 3.7));
        }
    }

    [Fact]
    public void Reviews_MoreOnAverage_KeepsTheOldOnes()
    {
        for (var index = 1; index <= 200; index++)
        {
            var few = Reviews(index, 1.5);
            var many = Reviews(index, 4);

            Assert.Equal(few, many.Take(few.Length));
        }
    }

    [Fact]
    public void Reviews_ZeroAndTen()
    {
        Assert.Empty(Reviews(1, 0));
        Assert.Equal(10, Reviews(1, 10).Length);
        Assert.All(Reviews(1, 10), review => Assert.DoesNotContain("{", review.Text));
    }
}
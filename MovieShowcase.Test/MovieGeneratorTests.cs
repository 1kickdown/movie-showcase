using MovieShowcase.Generation;

namespace MovieShowcase.Test;

public class MovieGeneratorTests
{
    private static MovieCore Movie(string code, ulong seed, long index) => MovieGenerator.Core(TestData.Locales.Find(code)!, seed, index);

    [Fact]
    public void SameInput_GivesSameMovie()
    {
        Assert.Equivalent(Movie("en-US", 42, 7), Movie("en-US", 42, 7), strict: true);
    }

    [Fact]
    public void DifferentSeed_GivesDifferentMovies()
    {
        var first = Enumerable.Range(1, 10).Select(i => Movie("en-US", 42, i).Title);
        var second = Enumerable.Range(1, 10).Select(i => Movie("en-US", 43, i).Title);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Russian_HasNoLatinLetters()
    {
        for (var index = 1; index <= 200; index++)
        {
            var movie = Movie("ru-RU", 42, index);
            var text = $"{movie.Title} {movie.Genre} {string.Join(' ', movie.Actors)}";

            Assert.DoesNotMatch("[A-Za-z]", text);
        }
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("ru-RU")]
    [InlineData("de-DE")]
    public void EveryMovie_IsComplete(string code)
    {
        for (var index = 1; index <= 200; index++)
        {
            var movie = Movie(code, 42, index);

            Assert.DoesNotContain("{", movie.Title);
            Assert.InRange(movie.Actors.Length, 2, 4);
            Assert.InRange(movie.Year, 1960, 2026);
        }
    }
}
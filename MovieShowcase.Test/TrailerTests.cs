using MovieShowcase.Generation;

namespace MovieShowcase.Test;

public class TrailerTests
{
    private static readonly LocaleData English = TestData.Locales.Find("en-US")!;

    private static (MovieCore Movie, Trailer Trailer) Make(int index)
    {
        var movie = MovieGenerator.Core(English, 42, index);
        return (movie, TrailerGenerator.Build(TestData.Clips, English, movie, 42));
    }

    private static IEnumerable<(MovieCore Movie, Trailer Trailer)> Thousand => Enumerable.Range(1, 1000).Select(Make);

    [Fact]
    public void Text_StartsAtOnce_AndTheTitleComesLast()
    {
        Assert.All(Thousand, item =>
        {
            var cards = item.Trailer.Cards;

            Assert.Equal(0, cards[0].At);
            Assert.Contains(cards[0].Text, English.Taglines);
            Assert.Contains(cards[1].Text, item.Movie.Actors);
            Assert.Equal(item.Movie.Title, cards[^1].Text);
            Assert.Equal(item.Trailer.Duration, cards[^1].At + cards[^1].Length, 6);
            Assert.All(cards, card => Assert.True(card.Length > 0.5));
        });
    }

    [Fact]
    public void Music_FitsTheTrailer()
    {
        Assert.All(Thousand, item =>
        {
            var music = item.Trailer.Music;

            Assert.InRange(music.Bpm, 60, 150);
            Assert.Equal(8, music.Melody.Length);
            Assert.All(music.Booms, time => Assert.InRange(time, 0, item.Trailer.Duration));
        });
    }

    [Fact]
    public void Trailers_UseManyDifferentClipSets()
    {
        var sets = Thousand.Select(item => string.Join('|', item.Trailer.Shots.Select(shot => shot.File)));

        Assert.True(sets.Distinct().Count() > 500);
    }

    [Fact]
    public void SameMovie_GivesSameTrailer()
    {
        Assert.Equivalent(Make(7).Trailer, Make(7).Trailer, strict: true);
    }
}
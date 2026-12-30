using Bogus;
using MovieShowcase.Generation;

namespace MovieShowcase.Test;

public class ShotTests
{
    private static Shot[] Shots(int seed) =>
        ShotGenerator.Build(TestData.Clips, "horror", new Randomizer(seed));

    private static IEnumerable<Shot[]> Thousand => Enumerable.Range(1, 1000).Select(Shots);

    [Fact]
    public void EveryGenre_HasEnoughClips()
    {
        var moods = TestData.Locales.All.SelectMany(locale => locale.Genres).Select(genre => genre.Mood).Distinct();

        Assert.All(moods, mood => Assert.True(TestData.Clips.For(mood).Length >= 10, mood));
    }

    [Fact]
    public void Video_IsFiveToTenSeconds()
    {
        Assert.All(Thousand, shots => Assert.InRange(shots.Sum(shot => shot.Length), 5, 10));
    }

    [Fact]
    public void Shots_StayInsideTheClip_AndAlwaysMove()
    {
        Assert.All(Thousand.SelectMany(shots => shots), shot =>
        {
            Assert.True(shot.Start >= 0);
            Assert.True(shot.Start + shot.Length * shot.Speed <= 2.96);
            Assert.True(Math.Abs(shot.ZoomTo - shot.ZoomFrom) >= 0.079);
        });
    }

    [Fact]
    public void Clips_MatchTheMoodAndNeverRepeat()
    {
        var allowed = TestData.Clips.For("horror");

        Assert.All(Thousand, shots =>
        {
            var files = shots.Select(shot => shot.File).ToArray();

            Assert.Equal(files.Length, files.Distinct().Count());
            Assert.All(files, file => Assert.Contains(file, allowed));
        });
    }

    [Fact]
    public void SameSeed_GivesSameShots()
    {
        Assert.Equal(Shots(7), Shots(7));
    }
}
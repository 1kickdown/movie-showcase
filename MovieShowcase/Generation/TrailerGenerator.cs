using Bogus;

namespace MovieShowcase.Generation;

public static class TrailerGenerator
{
    private const double PosterTime = 1;
    private const double TaglineSeconds = 2;

    private static readonly string[] Animations = ["fade", "zoom", "slide", "typewriter", "glitch"];

    public static Trailer Build(ClipCatalog clips, LocaleData locale, MovieCore movie, ulong seed)
    {
        var random = new Randomizer(SeedStream.For(seed, locale.Code, movie.Index, "trailer"));
        var shots = ShotGenerator.Build(clips, movie.Mood, random);
        var duration = shots.Sum(shot => shot.Length);
        var titleAt = duration - random.Double(1.8, 2.2);

        Card[] cards = [
            MakeCard(random.ArrayElement(locale.Taglines), 0 , TaglineSeconds, random),
            MakeCard(random.ArrayElement(movie.Actors), TaglineSeconds, titleAt - TaglineSeconds, random),
            MakeCard(movie.Title, titleAt, duration - titleAt, random),
        ];
        var music = MusicGenerator.Build(movie.Mood, [0, titleAt], random);

        return new Trailer(duration, PosterTime, shots, cards, music);
    }

    private static Card MakeCard(string text, double at, double length, Randomizer random) => new(text, at, length, random.ArrayElement(Animations), random.Double());
}
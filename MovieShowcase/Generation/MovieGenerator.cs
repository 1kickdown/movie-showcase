using Bogus;
using Bogus.DataSets;


namespace MovieShowcase.Generation;

public record MovieCore(long Index, string Title, string[] Actors, int Year, string Genre, string Mood);

public static class MovieGenerator
{
    private const int FirstYear = 1960;
    private const int LastYear = 2026;

    public static MovieCore Core(LocaleData locale, ulong seed, long index)
    {
        var faker = CreateFaker(locale, seed, index, "core");

        var genre = faker.PickRandom(locale.Genres);
        var title = TextPattern.Fill(faker.PickRandom(locale.TitlePatterns), locale, faker);
        var actors = Enumerable.Range(0, faker.Random.Int(2, 4)).Select(_ => PersonName(faker)).ToArray();
        var year = faker.Random.Int(FirstYear, LastYear);


        return new MovieCore(index, title, actors, year, genre.Name, genre.Mood );
    }

    public static Faker CreateFaker(LocaleData locale, ulong seed, long index, string stream) => new (locale.Bogus) {Random = new Randomizer(SeedStream.For(seed, locale.Code, index, stream))};

    public static string PersonName(Faker faker) => faker.Name.FullName(faker.PickRandom<Name.Gender>());
}
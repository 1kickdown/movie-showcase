namespace MovieShowcase.Generation;


public record Review(string Author, string Text);

public static class ReviewGenerator
{
    public static int Likes(ulong seed, string locale, long index, double average) => Counts.From(average, Draw(seed, locale, index, "likes"));

    public static Review[] Reviews(LocaleData locale, ulong seed, long index, double average)
    {
        var count = Counts.From(average, Draw(seed, locale.Code, index, "review-count"));

        return Enumerable.Range(1, count).Select(number => One(locale, seed, index, number)).ToArray();
    }

    private static Review One(LocaleData locale, ulong seed, long index, int number)
    {
        var faker = MovieGenerator.CreateFaker(locale, seed, index, $"review-{number}");
        
        var author = MovieGenerator.PersonName(faker);
        var text = TextPattern.Fill(faker.PickRandom(locale.Reviews), locale, faker);

        return new Review(author, text);
    }

    private static double Draw(ulong seed, string locale, long index, string stream) => new Random(SeedStream.For(seed, locale, index, stream)).NextDouble();
}
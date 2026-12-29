namespace MovieShowcase.Generation;

public record  GenreData(string Name, string Mood);

public record LocaleData(
    string Code,
    string Name,
    string Bogus,
    string[] TitlePatterns,
    Dictionary<string, string[]> Words,
    GenreData[] Genres,
    string[] Reviews,
    string[] Taglines
);
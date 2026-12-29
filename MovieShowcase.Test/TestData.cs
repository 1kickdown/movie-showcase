using MovieShowcase.Generation;

namespace MovieShowcase.Test;

public static class TestData
{
    public static LocaleCatalog Locales { get; } = new(Path.Combine(
        AppContext.BaseDirectory, "..", "..", "..", "..", "MovieShowcase", "data", "locales"));
}
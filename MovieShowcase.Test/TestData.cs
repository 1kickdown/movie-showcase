using MovieShowcase.Generation;

namespace MovieShowcase.Test;

public static class TestData
{
    private static readonly string Data = Path.Combine(
        AppContext.BaseDirectory, "..", "..", "..", "..", "MovieShowcase", "data");

    public static LocaleCatalog Locales { get; } = new(Path.Combine(Data, "locales"));

    public static ClipCatalog Clips { get; } = new(Path.Combine(Data, "clips.json"));
}
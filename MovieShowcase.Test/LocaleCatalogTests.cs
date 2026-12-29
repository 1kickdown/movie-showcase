using MovieShowcase.Generation;

namespace MovieShowcase.Test;

public class LocaleCatalogTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;

    private void AddLocale(string code) => File.WriteAllText(Path.Combine(_folder, $"{code}.json"), $$"""
        {
          "code": "{{code}}", "name": "Test", "bogus": "en_US",
          "titlePatterns": ["{noun}"], "words": { "noun": ["Night"] },
          "genres": [{ "name": "Drama", "mood": "drama" }],
          "reviews": ["Good."], "taglines": ["This fall"]
        }
        """);

    [Fact]
    public void EveryJsonFile_IsALanguage()
    {
        AddLocale("bb-BB");
        AddLocale("aa-AA");

        var codes = new LocaleCatalog(_folder).All.Select(locale => locale.Code);

        Assert.Equal(["aa-AA", "bb-BB"], codes);
    }

    [Fact]
    public void Find_ReadsWordListsAndGenres()
    {
        AddLocale("aa-AA");

        var locale = new LocaleCatalog(_folder).Find("aa-AA")!;

        Assert.Equal("Night", locale.Words["noun"][0]);
        Assert.Equal("drama", locale.Genres[0].Mood);
    }

    [Fact]
    public void Find_UnknownCode_ReturnsNull()
    {
        Assert.Null(new LocaleCatalog(_folder).Find("xx-XX"));
    }

    public void Dispose() => Directory.Delete(_folder, true);
}
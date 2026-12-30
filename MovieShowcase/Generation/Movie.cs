using Bogus.DataSets;

namespace MovieShowcase.Generation;

public record Movie(long Index, string Title, string[] Actors, int Year, string Genre, int Likes, Review[] Reviews, Trailer Trailer)
{
    public static Movie Create(LocaleData locale, ClipCatalog clips, MovieRequest request, long index)
    {
        var core = MovieGenerator.Core(locale, request.Seed, index);

        return new Movie(index, core.Title, core.Actors, core.Year, core.Genre,
            ReviewGenerator.Likes(request.Seed, locale.Code, index, request.Likes),
            ReviewGenerator.Reviews(locale, request.Seed, index, request.Reviews),
            TrailerGenerator.Build(clips, locale, core, request.Seed));
    }
}
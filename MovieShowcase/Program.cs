using MovieShowcase.Generation;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var locales = new LocaleCatalog(Path.Combine(app.Environment.ContentRootPath, "data", "locales"));

app.MapGet("/api/locales", () => locales.All.Select(locale => new {locale.Code, locale.Name}));

app.MapGet("/api/movies", ([AsParameters] MovieRequest request) =>
{
    var locale = locales.Find(request.Locale);

    if (locale is null || !request.IsValid)
    {
        return Results.BadRequest();
    }

    var movies = request.Indexes().Select(index => Movie.Create(locale, request, index));

    return Results.Ok(new {movies});
});

app.Run();

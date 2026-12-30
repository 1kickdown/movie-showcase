using MovieShowcase.Generation;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var data = Path.Combine(app.Environment.ContentRootPath, "data");
var locales = new LocaleCatalog(Path.Combine(data, "locales"));
var clips = new ClipCatalog(Path.Combine(data, "clips.json"));

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/locales", () => locales.All.Select(locale => new { locale.Code, locale.Name }));

app.MapGet("/api/movies", ([AsParameters] MovieRequest request) =>
{
    var locale = locales.Find(request.Locale);
    if (locale is null || !request.IsValid)
    {
        return Results.BadRequest();
    }

    var movies = request.Indexes().Select(index => Movie.Create(locale, clips, request, index));

    return Results.Ok(new { movies });
});

app.Run();
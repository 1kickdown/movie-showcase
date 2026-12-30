using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MovieShowcase.Test;

public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static string Url(string locale = "en-US", string seed = "42", long page = 1, int size = 10, string likes = "3.7", string reviews = "2") =>
        $"/api/movies?locale={locale}&seed={seed}&page={page}&size={size}&likes={likes}&reviews={reviews}";
    private async Task<JsonElement[]> Movies(string url)
    {
        var body = await _client.GetFromJsonAsync<JsonElement>(url);
        return body.GetProperty("movies").EnumerateArray().ToArray();
    }

    public static TheoryData<string> BadUrls => new()
    {
        Url(seed: "abc"),
        Url(seed: "18446744073709551616"),
        Url(likes: "11"),
        Url(page: 0),
        Url(size: 51),
        Url(locale: "xx-XX"),
    };

    [Theory]
    [MemberData(nameof(BadUrls))]
    public async Task BadInput_Gives400(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Locales_ListsAllLanguages()
    {
        var locales = await _client.GetFromJsonAsync<JsonElement[]>("/api/locales");

        Assert.Equal(["de-DE", "en-US", "ru-RU"], locales!.Select(locale => locale.GetProperty("code").GetString()));
    }

    [Fact]
    public async Task SecondPage_StartsAtEleven()
    {
        var movies = await Movies(Url(page: 2));

        Assert.Equal(11, movies[0].GetProperty("index").GetInt64());
    }

    [Fact]
    public async Task Movie_DoesNotDependOnPageSize()
    {
        var fromSecondPage = (await Movies(Url(page: 2)))[0];
        var fromBigPage = (await Movies(Url(size: 20)))[10];

        Assert.Equal(fromSecondPage.GetRawText(), fromBigPage.GetRawText());
    }

    [Fact]
    public async Task Likes_DoNotChangeTitles()
    {
        var without = await Movies(Url(likes: "0"));
        var full = await Movies(Url(likes: "10"));

        Assert.Equal(
            without.Select(movie => movie.GetProperty("title").GetString()),
            full.Select(movie => movie.GetProperty("title").GetString()));

        Assert.All(full, movie => Assert.Equal(10, movie.GetProperty("likes").GetInt32()));
    }

    [Fact]
    public async Task HugePage_Works()
    {
        var response = await _client.GetAsync(Url(page: 1_000_000_000));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task RussianServerCulture_StillReadsTheDot()
    {
        factory.Server.PreserveExecutionContext = true;
        CultureInfo.CurrentCulture = new CultureInfo("ru-RU");
        using var client = factory.CreateClient();

        var response = await client.GetAsync(Url(likes: "3.7"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Trailer_DoesNotDependOnLikesAndReviews()
    {
        var quiet = (await Movies(Url(likes: "0", reviews: "0")))[0];
        var loud = (await Movies(Url(likes: "10", reviews: "10")))[0];

        Assert.Equal(quiet.GetProperty("trailer").GetRawText(), loud.GetProperty("trailer").GetRawText());
    }

    [Fact]
    public async Task TrailerClip_IsServed()
    {
        var movie = (await Movies(Url()))[0];
        var file = movie.GetProperty("trailer").GetProperty("shots")[0].GetProperty("file").GetString();

        var response = await _client.GetAsync("/" + file);

        Assert.Equal("video/mp4", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Root_ServesThePage()
    {
        var response = await _client.GetAsync("/");

        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }
}
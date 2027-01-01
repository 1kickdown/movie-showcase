# Movie Showcase

A single-page "movie store" that shows an endless catalog of made-up movies, each with its own trailer. Everything is generated from a seed, so the same settings give the same movies on any machine.

**Live demo:** https://movie-showcase-42u7.onrender.com

**Demo video:** https://drive.google.com/file/d/1m7C1H_gUn7oZLJVaByNi7p5OE6nqI_TZ/view?usp=sharing

The demo runs on a free server that goes to sleep when nobody visits it, so the first load can take about a minute.

## Features

- Three languages: English (US), Russian and German.
- A 64-bit seed: type your own or press **Random**.
- Average likes and reviews from 0 to 10, fractions included. For example, 3.7 likes means that every movie gets 3 or 4, and about 70% get 4.
- Changes apply at once, without a submit button.
- Table view with pagination and expandable rows.
- Gallery view with infinite scrolling.
- A trailer for every movie: video clips, animated text and music.

## How it works

The server is an ASP.NET Core Minimal API on .NET 10. The page is plain JavaScript with Bootstrap and has no build step. There is no database: nothing that is generated gets stored.

### Seeds

Every part of a movie has its own random stream. The seed of a stream is taken from the SHA-256 hash of the user's seed, the language, the movie number and the stream name.

Because the streams are independent:

- changing the likes changes only the likes;
- changing the number of reviews only adds or removes reviews;
- the table and the gallery show the same movie under the same number.

Fake names come from [Bogus](https://github.com/bchavez/Bogus).

### Trailers

There are no ready-made trailers in the project. The server writes a recipe for each movie: which clips to use, how to crop, speed up and colour them, the transitions, the text animations and the music. The browser follows the recipe: it draws the video and the text on two canvases and plays the music with [Tone.js](https://tonejs.github.io/).

### Languages

Each language is one file in `MovieShowcase/data/locales`: title patterns, word lists, genres, review phrases and taglines. To add a language, add a file. The code stays the same.

## API

| Request | Answer |
|---|---|
| `GET /api/locales` | the list of languages |
| `GET /api/movies?locale=en-US&seed=42&page=1&size=10&likes=3.7&reviews=2` | one page of movies |

`page` starts at 1, `size` is from 1 to 50, `likes` and `reviews` are from 0 to 10. Wrong values get status 400.

## Run locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project MovieShowcase
```

Then open http://localhost:5067.

Or with Docker:

```bash
docker build -t movie-showcase .
docker run --rm -p 8080:8080 movie-showcase
```

Then open http://localhost:8080.

## Tests

```bash
dotnet test
```

## Deployment

The app is deployed to [Render](https://render.com) as a Docker web service. It needs no environment variables.

## Video clips

The clips come from [Pixabay](https://pixabay.com/) and are served by the app itself. They are already in the repository. `tools/fetch-clips.py` downloads missing ones; it needs Python 3, FFmpeg and your own Pixabay API key.

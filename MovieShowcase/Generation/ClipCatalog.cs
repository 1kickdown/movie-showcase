using System.Text.Json;

namespace MovieShowcase.Generation;

public record Clip(string File, string[] Moods);

public class ClipCatalog
{
    private readonly Clip[] _clips;

    public ClipCatalog(string path)
    {
        _clips = JsonSerializer.Deserialize<Clip[]>(File.ReadAllText(path), JsonSerializerOptions.Web)!;
    }

    public string[] For(string mood) => _clips.Where(clip => clip.Moods.Contains(mood)).Select(clip => clip.File).ToArray();
}
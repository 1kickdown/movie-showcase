using Bogus;

namespace MovieShowcase.Generation;

public record Music(int Bpm, int Root, int[] Melody, int[] Bass, String Drums, double[] Booms);


public static class MusicGenerator
{
    private record Style(int Slowest, int Fastest, int[] Scale, string[] Drums);

    private static readonly int[] Major = [0, 2, 4, 7, 9, 12];
    private static readonly int[] Minor = [0, 3, 5, 7, 10, 12];
    private static readonly int[] Dark = [0, 1, 3, 6, 7, 8];

    private static readonly Dictionary<string, Style> Styles = new()
    {
        ["action"] = new(120, 150, Minor, ["march", "break"]),
        ["drama"] = new(70, 90, Minor, ["none", "pulse"]),
        ["comedy"] = new(105, 130, Major, ["break", "pulse"]),
        ["horror"] = new(60, 85, Dark, ["none", "pulse"]),
        ["scifi"] = new(85, 115, Minor, ["pulse", "march"]),
        ["romance"] = new(70, 95, Major, ["none", "pulse"]),
    };

    public static Music Build(string mood, double[] booms, Randomizer random)
    {
        var style = Styles.GetValueOrDefault(mood, Styles["drama"]);
        var melody = Enumerable.Range(0, 8).Select(_ => random.ArrayElement(style.Scale)).ToArray();
        var bass = Enumerable.Range(0, 4).Select(_ => random.ArrayElement(style.Scale)).ToArray();

        return new Music(
            random.Int(style.Slowest, style.Fastest),random.Int(45, 46),
            melody, bass, random.ArrayElement(style.Drums), booms);
    }
}
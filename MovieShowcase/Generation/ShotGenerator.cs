using Bogus;
using Bogus.DataSets;
using Microsoft.Extensions.WebEncoders.Testing;

namespace MovieShowcase.Generation;

public record Shot(string File, double Length, double Start, double Speed, 
    double ZoomFrom, double ZoomTo, double PanX, double PanY, string Filter, string Transition);

public static class ShotGenerator
{
    private const double ClipSeconds = 2.95;

    private static readonly string[] Filters = ["none", "noir", "warm", "cold", "punch", "faded"];
    private static readonly string[] Transitions = ["cut", "fade", "flash", "wipe"];

    public static Shot[] Build(ClipCatalog clips, string mood, Randomizer random)
    {
        
        var count = random.Int(2, 3);
        
        double shortest = 0.0;
        if (count == 2)
        {
            shortest = 2.5;
        }
        else
        {
            shortest = 2.0;
        }

        return random.Shuffle(clips.For(mood))
            .Take(count)
            .Select(file => One(file, random.Double(shortest, 3), random))
            .ToArray();
    }

    private static Shot One(string file, double length, Randomizer random)
    {
        var speed = random.Double(0.8, Math.Min(1.2, ClipSeconds / length));
        var start = random.Double(0, ClipSeconds - length * speed);
        var near = random.Double(1, 1.1);
        var far = near + random.Double(0.08, 0.15);
        var zoomIn = random.Bool();

        return new Shot(file, length, start, speed, zoomIn ? near : far, zoomIn ? far : near,
            random.Double(-1, 1), random.Double(-1,1), random.ArrayElement(Filters), random.ArrayElement(Transitions));
            
    }
}
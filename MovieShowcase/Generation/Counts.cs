namespace MovieShowcase.Generation;

public static class Counts
{
    public static int From(double average, double u)
    {
        var whole = Math.Floor(average);
        return (int)whole + (u < average - whole ? 1 : 0);
    }
}
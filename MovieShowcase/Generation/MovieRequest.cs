namespace MovieShowcase.Generation;

public record MovieRequest(string Locale, ulong Seed, long Page, int Size, double Likes, double Reviews)
{
    private const long MaxPage = 1_000_000_000;
    private const int MaxSize = 50;
    private const double MaxAverage = 10;

    public bool IsValid => 
        Page >= 1 && Page <= MaxPage 
        && Size >= 1 && Size <= MaxSize
        && Likes >= 0 && Likes <= MaxAverage
        && Reviews >= 0 && Reviews <= MaxAverage;

    public IEnumerable<long> Indexes()
    {
        var before = (Page - 1) * Size;
        return Enumerable.Range(1, Size).Select(number => before + number);
    }

}
using MovieShowcase.Generation;

namespace MovieShowcase.Test;

public class SeedStreamTests
{
    [Fact]
    public void KnownInput_GivesKnownSeed()
    {
        Assert.Equal(unchecked((int)0xe72f86de), SeedStream.For(42, "en-US", 1, "core"));
    }

    [Theory]
    [InlineData(43UL, "en-US", 1L, "core")]
    [InlineData(42UL, "ru-RU", 1L, "core")]
    [InlineData(42UL, "en-US", 2L, "core")]
    [InlineData(42UL, "en-US", 1L, "likes")]
    
    public void AnyChangedPart_ChangesSeed(ulong seed, string locale, long index, string stream)
    {
        Assert.NotEqual(SeedStream.For(42, "en-US", 1, "core"), SeedStream.For(seed, locale, index, stream));
    }
}
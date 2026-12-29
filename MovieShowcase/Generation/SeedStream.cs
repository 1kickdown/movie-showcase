using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace MovieShowcase.Generation;

public static class SeedStream
{
    public static int For(ulong seed, string locale, long index, string stream)
    {
        var key = Encoding.UTF8.GetBytes($"{seed}|{locale}|{index}|{stream}");
        return BinaryPrimitives.ReadInt32BigEndian(SHA256.HashData(key));
    }
}
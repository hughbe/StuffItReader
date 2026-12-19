using MacOSRoman;

namespace StuffItReader.Utilities;

/// <summary>
/// Provides small helpers for reading values from spans not covered by BinaryPrimitives.
/// </summary>
internal static class SpanUtilities
{
    public static string ReadString(ReadOnlySpan<byte> data, int offset, int length)
    {
        return MacRoman.GetString(data.Slice(offset, length));
    }
}

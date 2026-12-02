namespace CourseShare.Services.Utils;

public static class FileSignatures
{
    public const int HeaderLength = 12;

    private const int Mp4BoxTypeOffset = 4;
    private const int WebpMarkerOffset = 8;

    private static readonly byte[] Mp4BoxType = "ftyp"u8.ToArray();
    private static readonly byte[] WebmMagicNumber = { 0x1A, 0x45, 0xDF, 0xA3 };
    private static readonly byte[] JpegMagicNumber = { 0xFF, 0xD8, 0xFF };
    private static readonly byte[] PngMagicNumber = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
    private static readonly byte[] RiffMarker = "RIFF"u8.ToArray();
    private static readonly byte[] WebpMarker = "WEBP"u8.ToArray();

    public static bool IsMp4(byte[] header)
    {
        return HasBytesAt(header, Mp4BoxTypeOffset, Mp4BoxType);
    }

    public static bool IsWebm(byte[] header)
    {
        return HasBytesAt(header, 0, WebmMagicNumber);
    }

    public static bool IsJpeg(byte[] header)
    {
        return HasBytesAt(header, 0, JpegMagicNumber);
    }

    public static bool IsPng(byte[] header)
    {
        return HasBytesAt(header, 0, PngMagicNumber);
    }

    public static bool IsWebp(byte[] header)
    {
        return HasBytesAt(header, 0, RiffMarker) && HasBytesAt(header, WebpMarkerOffset, WebpMarker);
    }

    private static bool HasBytesAt(byte[] header, int offset, byte[] expected)
    {
        return header.Length >= offset + expected.Length && header.AsSpan(offset, expected.Length).SequenceEqual(expected);
    }
}

namespace CourseShare.Service.Storage;

public sealed class FileKind
{
    private FileKind(string extension, string contentType, Func<byte[], bool> matchesSignature)
    {
        Extension = extension;
        ContentType = contentType;
        MatchesSignature = matchesSignature;
    }

    public string Extension { get; }
    public string ContentType { get; }
    public Func<byte[], bool> MatchesSignature { get; }

    public static readonly IReadOnlyList<FileKind> Videos = new[]
    {
        new FileKind(".mp4", "video/mp4", FileSignatures.IsMp4),
        new FileKind(".webm", "video/webm", FileSignatures.IsWebm)
    };

    public static readonly IReadOnlyList<FileKind> Images = new[]
    {
        new FileKind(".jpg", "image/jpeg", FileSignatures.IsJpeg),
        new FileKind(".jpeg", "image/jpeg", FileSignatures.IsJpeg),
        new FileKind(".png", "image/png", FileSignatures.IsPng),
        new FileKind(".webp", "image/webp", FileSignatures.IsWebp)
    };

    public static FileKind? FindByExtension(IEnumerable<FileKind> allowedKinds, string fileName)
    {
        var extension = Path.GetExtension(fileName);
        return allowedKinds.FirstOrDefault(kind => string.Equals(kind.Extension, extension, StringComparison.OrdinalIgnoreCase));
    }
}

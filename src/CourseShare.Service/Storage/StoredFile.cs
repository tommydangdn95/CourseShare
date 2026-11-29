namespace CourseShare.Service.Storage;

public sealed record StoredFile(string RelativePath, string ContentType, long SizeInBytes, string OriginalFileName);

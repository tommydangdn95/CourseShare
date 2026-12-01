namespace CourseShare.Services.Dtos.ApplicationDtos._Media;

public sealed record StoredFile(string RelativePath, string ContentType, long SizeInBytes, string OriginalFileName);

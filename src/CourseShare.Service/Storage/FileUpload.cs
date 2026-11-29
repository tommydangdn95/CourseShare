namespace CourseShare.Service.Storage;

public sealed record FileUpload(Stream Content, string FileName, long LengthInBytes);

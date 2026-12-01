namespace CourseShare.Services.Dtos.ApplicationDtos._Lesson;

public sealed class LessonItem
{
    public Guid LessonId { get; init; }
    public Guid CourseId { get; init; }
    public string Title { get; init; } = string.Empty;
    public int DurationSeconds { get; init; }
    public long FileSizeBytes { get; init; }
    public bool IsPreview { get; init; }
    public int OrderIndex { get; init; }
}

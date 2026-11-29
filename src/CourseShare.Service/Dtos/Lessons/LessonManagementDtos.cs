using CourseShare.Domain.Enums;
using CourseShare.Service.Storage;

namespace CourseShare.Service.Dtos.Lessons;

public sealed record LessonCourseSummary(int Id, string Title, string Slug, CourseStatus Status);

public sealed record ManagedLessonItem(
    int Id,
    string Title,
    int DurationSeconds,
    long FileSizeBytes,
    bool IsPreview,
    int OrderIndex);

public sealed record ManagedLessonList(LessonCourseSummary Course, IReadOnlyList<ManagedLessonItem> Lessons);

public sealed record LessonEditModel(
    int Id,
    LessonCourseSummary Course,
    string Title,
    string? Content,
    bool IsPreview,
    int DurationSeconds,
    string OriginalFileName,
    long FileSizeBytes,
    string VideoUrl);

public sealed record LessonInput(string Title, string? Content, bool IsPreview, int DurationSeconds, FileUpload? Video);

public sealed record LessonDeletionOutcome(bool CourseWasHidden);

using CourseShare.Domain.Enums;
using CourseShare.Service.Storage;

namespace CourseShare.Service.Dtos.Courses;

public sealed record ManagedCourseQuery(string? Search, CourseStatus? Status, string? InstructorId, int Page);

public sealed record ManagedCourseItem(
    int Id,
    string Title,
    string Slug,
    string? ThumbnailUrl,
    string CategoryName,
    string InstructorName,
    CourseStatus Status,
    int LessonCount,
    int EnrollmentCount,
    DateTime UpdatedAt);

public sealed record CourseEditModel(
    int Id,
    string Title,
    string Slug,
    string ShortDescription,
    string? Description,
    CourseLevel Level,
    CourseStatus Status,
    int CategoryId,
    string InstructorId,
    string? ThumbnailUrl,
    int LessonCount,
    int EnrollmentCount);

public sealed record CourseInput(
    string Title,
    int CategoryId,
    string ShortDescription,
    string? Description,
    CourseLevel Level,
    string? InstructorId,
    FileUpload? Thumbnail);

public sealed record CourseStatusOutcome(CourseStatus Status, DateTime? PublishedAt);

public sealed record InstructorOption(string Id, string FullName, string Email);

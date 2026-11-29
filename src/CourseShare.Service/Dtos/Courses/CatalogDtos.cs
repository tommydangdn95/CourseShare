using CourseShare.Domain.Enums;
using CourseShare.Service.Dtos.Categories;

namespace CourseShare.Service.Dtos.Courses;

public enum CourseSortOrder
{
    Newest = 0,
    MostPopular = 1,
    TitleAscending = 2
}

public sealed record CourseSearchQuery(
    string? Keyword,
    int? CategoryId,
    CourseLevel? Level,
    CourseSortOrder SortOrder,
    int Page);

public sealed record CourseCard(
    int Id,
    string Title,
    string Slug,
    string? ThumbnailUrl,
    string CategoryName,
    string InstructorName,
    CourseLevel Level,
    int LessonCount,
    int TotalDurationSeconds,
    int EnrollmentCount);

public sealed record CourseLessonOutline(int Id, string Title, int DurationSeconds, bool IsPreview);

public sealed record CourseDetail(
    int Id,
    string Title,
    string Slug,
    string ShortDescription,
    string? Description,
    string? ThumbnailUrl,
    CourseLevel Level,
    CourseStatus Status,
    int CategoryId,
    string CategoryName,
    string InstructorId,
    string InstructorName,
    string? InstructorBio,
    int LessonCount,
    int TotalDurationSeconds,
    int EnrollmentCount,
    DateTime? PublishedAt,
    IReadOnlyList<CourseLessonOutline> Lessons);

public sealed record CourseViewerState(
    bool IsAuthenticated,
    bool IsStudent,
    bool IsEnrolled,
    bool HasStartedLearning,
    bool CanManage);

public sealed record CourseDetailView(CourseDetail Course, CourseViewerState Viewer);

public sealed record HomePage(
    int PublishedCourseCount,
    IReadOnlyList<CategoryOption> Categories,
    IReadOnlyList<CourseCard> NewestCourses,
    IReadOnlyList<CourseCard> PopularCourses,
    IReadOnlyList<CourseCard> RecentlyViewedCourses);

public sealed record InstructorProfile(
    string Id,
    string FullName,
    string? Bio,
    string? AvatarUrl,
    IReadOnlyList<CourseCard> Courses);

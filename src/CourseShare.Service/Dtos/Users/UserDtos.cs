namespace CourseShare.Service.Dtos.Users;

public enum UserStatusFilter
{
    All = 0,
    Active = 1,
    Locked = 2
}

public sealed record CreateUserCommand(string FullName, string Email, string Role, string Password);

public sealed record UserQuery(string? Search, string? Role, UserStatusFilter Status, int Page);

public sealed record UserListItem(
    string Id,
    string FullName,
    string Email,
    string Role,
    bool IsLocked,
    bool IsCurrentUser,
    string? AvatarUrl,
    DateTime CreatedAt);

public sealed record DashboardSummary(
    int UserCount,
    int StudentCount,
    int InstructorCount,
    int CourseCount,
    int PublishedCourseCount,
    int LessonCount,
    int EnrollmentCount,
    int CategoryCount);

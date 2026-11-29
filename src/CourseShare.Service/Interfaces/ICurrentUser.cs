namespace CourseShare.Service.Interfaces;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    string? UserId { get; }
    bool IsAdmin { get; }
    bool IsInstructor { get; }
    bool IsStudent { get; }
}

using CourseShare.Domain.Enums;
using CourseShare.Service.Interfaces;

namespace CourseShare.Service.Access;

public sealed class CourseAccessPolicy
{
    private readonly ICurrentUser _currentUser;

    public CourseAccessPolicy(ICurrentUser currentUser)
    {
        _currentUser = currentUser;
    }

    public bool CanManage(string instructorId) =>
        _currentUser.IsAdmin || (_currentUser.UserId is not null && _currentUser.UserId == instructorId);

    public bool CanView(CourseStatus status, string instructorId) =>
        status == CourseStatus.Published || CanManage(instructorId);
}

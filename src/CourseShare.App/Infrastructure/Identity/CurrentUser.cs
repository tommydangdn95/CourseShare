using System.Security.Claims;
using CourseShare.Domain.Common;
using CourseShare.Service.Interfaces;

namespace CourseShare.App.Infrastructure.Identity;

public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;
    public string? UserId => IsAuthenticated ? Principal!.FindFirstValue(ClaimTypes.NameIdentifier) : null;
    public bool IsAdmin => IsInRole(Roles.Admin);
    public bool IsInstructor => IsInRole(Roles.Instructor);
    public bool IsStudent => IsInRole(Roles.Student);

    private bool IsInRole(string role) => Principal?.IsInRole(role) == true;
}

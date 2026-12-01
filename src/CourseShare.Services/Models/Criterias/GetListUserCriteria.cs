using CourseShare.Services.Enums;

namespace CourseShare.Services.Models.Criterias;

public sealed class GetListUserCriteria : PagedCriteria
{
    public string? Keyword { get; set; }
    public string? Role { get; set; }
    public UserStatusFilter Status { get; set; } = UserStatusFilter.All;
}

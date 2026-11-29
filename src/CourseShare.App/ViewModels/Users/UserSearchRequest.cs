using CourseShare.Service.Dtos.Users;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.ViewModels.Users;

public sealed class UserSearchRequest
{
    [FromQuery(Name = "q")]
    public string? Search { get; set; }

    [FromQuery(Name = "role")]
    public string? Role { get; set; }

    [FromQuery(Name = "status")]
    public UserStatusFilter Status { get; set; } = UserStatusFilter.All;

    [FromQuery(Name = "page")]
    public int Page { get; set; } = 1;

    public UserQuery ToQuery() => new(Search, Role, Status, Page);
}

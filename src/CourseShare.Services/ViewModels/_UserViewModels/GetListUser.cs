using CourseShare.Services.Enums;

namespace CourseShare.Services.ViewModels._UserViewModels;

public class GetListUser
{
    public const int DefaultRowsPerPage = 20;

    public string? Keyword { get; set; }
    public string? Role { get; set; }
    public UserStatusFilter Status { get; set; } = UserStatusFilter.All;
    public int Page { get; set; } = 1;
    public int RowsPerPage { get; set; } = DefaultRowsPerPage;
}

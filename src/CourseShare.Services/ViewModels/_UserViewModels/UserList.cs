using CourseShare.Services.Dtos;

namespace CourseShare.Services.ViewModels._UserViewModels;

public class UserList
{
    public List<UserViewItem> Items { get; set; } = new();
    public Paging Paging { get; set; } = Paging.Empty;
}

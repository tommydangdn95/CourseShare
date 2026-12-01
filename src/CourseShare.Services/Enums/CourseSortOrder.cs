using System.ComponentModel.DataAnnotations;

namespace CourseShare.Services.Enums;

public enum CourseSortOrder
{
    [Display(Name = "Mới nhất")]
    Newest = 0,

    [Display(Name = "Nhiều học viên nhất")]
    MostPopular = 1,

    [Display(Name = "Tên A–Z")]
    TitleAscending = 2,

    [Display(Name = "Cập nhật gần nhất")]
    RecentlyUpdated = 3
}

using System.ComponentModel.DataAnnotations;

namespace CourseShare.Services.Enums;

public enum UserStatusFilter
{
    [Display(Name = "Tất cả trạng thái")]
    All = 0,

    [Display(Name = "Đang hoạt động")]
    Active = 1,

    [Display(Name = "Bị khóa")]
    Locked = 2
}

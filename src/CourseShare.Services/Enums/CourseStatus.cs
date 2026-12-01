using System.ComponentModel.DataAnnotations;

namespace CourseShare.Services.Enums;

public enum CourseStatus : byte
{
    [Display(Name = "Nháp")]
    Draft = 0,

    [Display(Name = "Đang xuất bản")]
    Published = 1,

    [Display(Name = "Đã ẩn")]
    Hidden = 2
}

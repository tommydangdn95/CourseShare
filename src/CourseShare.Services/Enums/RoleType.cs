using System.ComponentModel.DataAnnotations;

namespace CourseShare.Services.Enums;

public enum RoleType
{
    [Display(Name = "Admin")]
    Admin = 0,

    [Display(Name = "Giảng viên")]
    Instructor = 1,

    [Display(Name = "Học viên")]
    Student = 2
}

using System.ComponentModel.DataAnnotations;

namespace CourseShare.Services.Enums;

public enum CourseLevel : byte
{
    [Display(Name = "Cơ bản")]
    Beginner = 0,

    [Display(Name = "Trung cấp")]
    Intermediate = 1,

    [Display(Name = "Nâng cao")]
    Advanced = 2
}

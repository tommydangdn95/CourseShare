using System.ComponentModel.DataAnnotations;

namespace CourseShare.Services.Enums;

public enum LearningStatus
{
    [Display(Name = "Đang học")]
    Learning = 0,

    [Display(Name = "Đã hoàn thành")]
    Completed = 1
}

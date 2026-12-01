using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CourseShare.Services.ViewModels._LessonViewModels;

public class CreateLesson : LessonForm
{
    [Display(Name = "File video")]
    [Required(ErrorMessage = "Vui lòng chọn file video.")]
    public IFormFile? Video { get; set; }
}

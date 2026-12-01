namespace CourseShare.Services.Models;

public class LessonProgress : BaseModel
{
    public Guid UserId { get; set; }
    public Guid CourseId { get; set; }
    public Guid LessonId { get; set; }
    public DateTime CompletedDate { get; set; }
}

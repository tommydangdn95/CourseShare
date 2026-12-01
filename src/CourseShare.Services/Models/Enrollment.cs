namespace CourseShare.Services.Models;

public class Enrollment : BaseModel
{
    public Guid UserId { get; set; }
    public Guid CourseId { get; set; }
    public Guid? LastAccessedLessonId { get; set; }
    public DateTime? LastAccessedDate { get; set; }
    public DateTime? CompletedDate { get; set; }
}

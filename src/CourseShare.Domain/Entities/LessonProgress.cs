using CourseShare.Domain.Common;

namespace CourseShare.Domain.Entities;

public class LessonProgress : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public int LessonId { get; set; }
    public DateTime CompletedAt { get; set; }

    public void MarkCompletedAgain(DateTime completedAt)
    {
        Restore();
        CompletedAt = completedAt;
    }
}

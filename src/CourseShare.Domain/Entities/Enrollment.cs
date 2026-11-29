using CourseShare.Domain.Common;

namespace CourseShare.Domain.Entities;

public class Enrollment : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public int? LastAccessedLessonId { get; set; }
    public DateTime? LastAccessedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public void RestoreAsNewEnrollment(DateTime enrolledAt)
    {
        Restore();
        CreatedAt = enrolledAt;
        LastAccessedLessonId = null;
        LastAccessedAt = null;
        CompletedAt = null;
    }

    public void RecordAccess(int lessonId, DateTime accessedAt)
    {
        LastAccessedLessonId = lessonId;
        LastAccessedAt = accessedAt;
    }
}

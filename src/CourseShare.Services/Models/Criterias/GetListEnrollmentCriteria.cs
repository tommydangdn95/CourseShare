using CourseShare.Services.Enums;

namespace CourseShare.Services.Models.Criterias;

public sealed class GetListEnrollmentCriteria
{
    public Guid UserId { get; set; }
    public LearningStatus Status { get; set; } = LearningStatus.Learning;
}

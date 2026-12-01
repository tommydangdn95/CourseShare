using CourseShare.Services.Enums;

namespace CourseShare.Services.ViewModels.Clients._LearningViewModels;

public class GetListLearning
{
    public LearningStatus Status { get; set; } = LearningStatus.Learning;
}

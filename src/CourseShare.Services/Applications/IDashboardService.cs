using CourseShare.Services.ViewModels._DashboardViewModels;

namespace CourseShare.Services.Applications;

public interface IDashboardService
{
    Task<AdminDashboardSummary> GetAdminSummaryAsync();
    Task<InstructorDashboardSummary> GetInstructorSummaryAsync(Guid instructorId);
}

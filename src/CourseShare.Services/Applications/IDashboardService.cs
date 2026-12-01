using CourseShare.Services.ViewModels._DashboardViewModels;

namespace CourseShare.Services.Applications;

public interface IDashboardService
{
    Task<AdminDashboardSummary> GetAdminSummaryAsync(CancellationToken cancellationToken);
    Task<InstructorDashboardSummary> GetInstructorSummaryAsync(Guid instructorId, CancellationToken cancellationToken);
}

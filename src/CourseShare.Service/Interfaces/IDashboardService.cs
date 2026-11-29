using CourseShare.Service.Dtos.Users;

namespace CourseShare.Service.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync(CancellationToken cancellationToken);
}

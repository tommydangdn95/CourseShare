using CourseShare.Domain.Common;
using CourseShare.Domain.Data;
using CourseShare.Domain.Enums;
using CourseShare.Service.Dtos.Users;
using CourseShare.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Service.Implementations;

public sealed class DashboardService : IDashboardService
{
    private readonly AppDbContext _dbContext;

    public DashboardService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DashboardSummary> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var userCount = await _dbContext.Users.CountAsync(cancellationToken);
        var studentCount = await CountUsersInRoleAsync(Roles.Student, cancellationToken);
        var instructorCount = await CountUsersInRoleAsync(Roles.Instructor, cancellationToken);
        var courseCount = await _dbContext.Courses.CountAsync(cancellationToken);
        var publishedCourseCount = await _dbContext.Courses.CountAsync(course => course.Status == CourseStatus.Published, cancellationToken);
        var lessonCount = await _dbContext.Lessons.CountAsync(cancellationToken);
        var enrollmentCount = await _dbContext.Enrollments
            .CountAsync(enrollment => _dbContext.Courses.Any(course => course.Id == enrollment.CourseId), cancellationToken);
        var categoryCount = await _dbContext.Categories.CountAsync(cancellationToken);

        return new DashboardSummary(userCount, studentCount, instructorCount, courseCount, publishedCourseCount,
            lessonCount, enrollmentCount, categoryCount);
    }

    private Task<int> CountUsersInRoleAsync(string roleName, CancellationToken cancellationToken) =>
        _dbContext.UserRoles.CountAsync(userRole =>
            _dbContext.Roles.Any(role => role.Id == userRole.RoleId && role.Name == roleName), cancellationToken);
}

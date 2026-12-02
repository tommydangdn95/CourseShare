using CourseShare.Services.Consts;
using CourseShare.Services.Enums;
using CourseShare.Services.Repositories;
using CourseShare.Services.ViewModels._DashboardViewModels;

namespace CourseShare.Services.Applications;

public class DashboardService : IDashboardService
{
    private readonly IUserRepository _userRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ILessonRepository _lessonRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly ICategoryRepository _categoryRepository;

    public DashboardService(IUserRepository userRepository, ICourseRepository courseRepository, ILessonRepository lessonRepository,
        IEnrollmentRepository enrollmentRepository, ICategoryRepository categoryRepository)
    {
        _userRepository = userRepository;
        _courseRepository = courseRepository;
        _lessonRepository = lessonRepository;
        _enrollmentRepository = enrollmentRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<AdminDashboardSummary> GetAdminSummaryAsync()
    {
        var userCount = await _userRepository.CountAsync();
        var studentCount = await _userRepository.CountByRoleAsync(RoleConst.Student);
        var instructorCount = await _userRepository.CountByRoleAsync(RoleConst.Instructor);
        var courseCount = await _courseRepository.CountAsync(null, null);
        var publishedCourseCount = await _courseRepository.CountAsync(null, CourseStatus.Published);
        var lessonCount = await _lessonRepository.CountAsync(null);
        var enrollmentCount = await _enrollmentRepository.CountAsync();
        var categoryCount = await _categoryRepository.CountAsync();

        var summary = new AdminDashboardSummary
        {
            UserCount = userCount,
            StudentCount = studentCount,
            InstructorCount = instructorCount,
            CourseCount = courseCount,
            PublishedCourseCount = publishedCourseCount,
            LessonCount = lessonCount,
            EnrollmentCount = enrollmentCount,
            CategoryCount = categoryCount
        };
        return summary;
    }

    public async Task<InstructorDashboardSummary> GetInstructorSummaryAsync(Guid instructorId)
    {
        var courseCount = await _courseRepository.CountAsync(instructorId, null);
        var publishedCourseCount = await _courseRepository.CountAsync(instructorId, CourseStatus.Published);
        var draftCourseCount = await _courseRepository.CountAsync(instructorId, CourseStatus.Draft);
        var lessonCount = await _lessonRepository.CountAsync(instructorId);
        var enrollmentCount = await _courseRepository.SumEnrollmentsAsync(instructorId);

        var summary = new InstructorDashboardSummary
        {
            CourseCount = courseCount,
            PublishedCourseCount = publishedCourseCount,
            DraftCourseCount = draftCourseCount,
            LessonCount = lessonCount,
            EnrollmentCount = enrollmentCount
        };
        return summary;
    }
}

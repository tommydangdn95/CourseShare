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

    public async Task<AdminDashboardSummary> GetAdminSummaryAsync() =>
        new()
        {
            UserCount = await _userRepository.CountAsync(),
            StudentCount = await _userRepository.CountByRoleAsync(RoleConst.Student),
            InstructorCount = await _userRepository.CountByRoleAsync(RoleConst.Instructor),
            CourseCount = await _courseRepository.CountAsync(null, null),
            PublishedCourseCount = await _courseRepository.CountAsync(null, CourseStatus.Published),
            LessonCount = await _lessonRepository.CountAsync(null),
            EnrollmentCount = await _enrollmentRepository.CountAsync(),
            CategoryCount = await _categoryRepository.CountAsync()
        };

    public async Task<InstructorDashboardSummary> GetInstructorSummaryAsync(Guid instructorId) =>
        new()
        {
            CourseCount = await _courseRepository.CountAsync(instructorId, null),
            PublishedCourseCount = await _courseRepository.CountAsync(instructorId, CourseStatus.Published),
            DraftCourseCount = await _courseRepository.CountAsync(instructorId, CourseStatus.Draft),
            LessonCount = await _lessonRepository.CountAsync(instructorId),
            EnrollmentCount = await _courseRepository.SumEnrollmentsAsync(instructorId)
        };
}

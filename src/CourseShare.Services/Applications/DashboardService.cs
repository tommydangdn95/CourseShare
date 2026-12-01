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

    public async Task<AdminDashboardSummary> GetAdminSummaryAsync(CancellationToken cancellationToken) =>
        new()
        {
            UserCount = await _userRepository.CountAsync(cancellationToken),
            StudentCount = await _userRepository.CountByRoleAsync(RoleConst.Student, cancellationToken),
            InstructorCount = await _userRepository.CountByRoleAsync(RoleConst.Instructor, cancellationToken),
            CourseCount = await _courseRepository.CountAsync(null, null, cancellationToken),
            PublishedCourseCount = await _courseRepository.CountAsync(null, CourseStatus.Published, cancellationToken),
            LessonCount = await _lessonRepository.CountAsync(null, cancellationToken),
            EnrollmentCount = await _enrollmentRepository.CountAsync(cancellationToken),
            CategoryCount = await _categoryRepository.CountAsync(cancellationToken)
        };

    public async Task<InstructorDashboardSummary> GetInstructorSummaryAsync(Guid instructorId, CancellationToken cancellationToken) =>
        new()
        {
            CourseCount = await _courseRepository.CountAsync(instructorId, null, cancellationToken),
            PublishedCourseCount = await _courseRepository.CountAsync(instructorId, CourseStatus.Published, cancellationToken),
            DraftCourseCount = await _courseRepository.CountAsync(instructorId, CourseStatus.Draft, cancellationToken),
            LessonCount = await _lessonRepository.CountAsync(instructorId, cancellationToken),
            EnrollmentCount = await _courseRepository.SumEnrollmentsAsync(instructorId, cancellationToken)
        };
}

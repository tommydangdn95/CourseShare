using CourseShare.Services.Caching;
using CourseShare.Services.Dtos;
using CourseShare.Services.Enums;
using CourseShare.Services.Models;
using CourseShare.Services.Repositories;
using CourseShare.Services.ViewModels.Clients._EnrollmentViewModels;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Services.Applications;

public class EnrollmentService : IEnrollmentService
{
    private const string AlreadyEnrolledMessage = "Bạn đã đăng ký khóa học này.";

    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ICatalogCache _catalogCache;

    public EnrollmentService(IEnrollmentRepository enrollmentRepository, ICourseRepository courseRepository,
        ICatalogCache catalogCache)
    {
        _enrollmentRepository = enrollmentRepository;
        _courseRepository = courseRepository;
        _catalogCache = catalogCache;
    }

    public async Task<IResultData<EnrollmentResult>> CreateAsync(CreateEnrollment model, Guid userId, bool isStudent,
        CancellationToken cancellationToken)
    {
        if (!isStudent)
        {
            return ResultData<EnrollmentResult>.From(Result.Forbidden("Chỉ tài khoản học viên mới đăng ký được khóa học."));
        }

        var course = await _courseRepository.GetByIdAsync(model.CourseId, cancellationToken);
        if (course is null || course.Status != CourseStatus.Published)
        {
            return ResultData<EnrollmentResult>.From(Result.NotFound("Khóa học không tồn tại hoặc chưa được công khai."));
        }

        var enrollment = await _enrollmentRepository.GetIncludingDeletedAsync(userId, course.Id, cancellationToken);
        if (enrollment is { IsDeleted: false })
        {
            return ResultData<EnrollmentResult>.SuccessData(AlreadyEnrolledMessage, ToResult(course));
        }

        var isNewEnrollment = enrollment is null;
        enrollment ??= new Enrollment { UserId = userId, CourseId = course.Id };
        PrepareEnrollment(enrollment, isNewEnrollment, userId);
        course.EnrollmentCount += 1;

        try
        {
            await _enrollmentRepository.EnrollAsync(enrollment, isNewEnrollment, course, cancellationToken);
        }
        catch (DbUpdateException)
        {
            return ResultData<EnrollmentResult>.SuccessData(AlreadyEnrolledMessage,
                new EnrollmentResult { EnrollmentCount = course.EnrollmentCount - 1 });
        }

        _catalogCache.InvalidateCourse(course.Id, course.Slug);
        return ResultData<EnrollmentResult>.SuccessData("Đã đăng ký khóa học.", ToResult(course));
    }

    public async Task<IResultData<EnrollmentResult>> DeleteAsync(DeleteEnrollment model, Guid userId,
        CancellationToken cancellationToken)
    {
        var enrollment = await _enrollmentRepository.GetAsync(userId, model.CourseId, cancellationToken);
        if (enrollment is null)
        {
            return ResultData<EnrollmentResult>.From(Result.NotFound("Bạn chưa đăng ký khóa học này."));
        }

        var course = await _courseRepository.GetByIdAsync(model.CourseId, cancellationToken);
        if (course is null)
        {
            return ResultData<EnrollmentResult>.From(Result.NotFound("Không tìm thấy khóa học."));
        }

        enrollment.MarkDeleted(userId);
        course.EnrollmentCount = Math.Max(0, course.EnrollmentCount - 1);

        if (!await _enrollmentRepository.CancelAsync(enrollment, course, userId, cancellationToken))
        {
            return ResultData<EnrollmentResult>.From(Result.Failed("Không hủy được đăng ký."));
        }

        _catalogCache.InvalidateCourse(course.Id, course.Slug);
        return ResultData<EnrollmentResult>.SuccessData("Đã hủy đăng ký khóa học.", ToResult(course));
    }

    private static void PrepareEnrollment(Enrollment enrollment, bool isNewEnrollment, Guid userId)
    {
        if (isNewEnrollment)
        {
            enrollment.MarkCreated(userId);
            return;
        }

        enrollment.Restore(userId);
        enrollment.CreatedDate = DateTime.UtcNow;
        enrollment.LastAccessedLessonId = null;
        enrollment.LastAccessedDate = null;
        enrollment.CompletedDate = null;
    }

    private static EnrollmentResult ToResult(Course course) => new() { EnrollmentCount = course.EnrollmentCount };
}

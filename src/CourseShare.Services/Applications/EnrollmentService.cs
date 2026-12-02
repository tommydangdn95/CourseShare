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

    public async Task<IResultData<EnrollmentResult>> CreateAsync(CreateEnrollment model, Guid userId, bool isStudent)
    {
        if (!isStudent)
        {
            return ResultData<EnrollmentResult>.Forbidden("Chỉ tài khoản học viên mới đăng ký được khóa học.");
        }

        var course = await _courseRepository.GetByIdAsync(model.CourseId);
        if (course is null || course.Status != CourseStatus.Published)
        {
            return ResultData<EnrollmentResult>.NotFound("Khóa học không tồn tại hoặc chưa được công khai.");
        }

        var enrollment = await _enrollmentRepository.GetIncludingDeletedAsync(userId, course.Id);
        if (enrollment is { IsDeleted: false })
        {
            var currentResult = ToResult(course.EnrollmentCount);
            return ResultData<EnrollmentResult>.SuccessData(AlreadyEnrolledMessage, currentResult);
        }

        var isNewEnrollment = enrollment is null;
        if (enrollment is null)
        {
            enrollment = new Enrollment
            {
                UserId = userId,
                CourseId = course.Id
            };
        }

        PrepareEnrollment(enrollment, isNewEnrollment, userId);
        course.EnrollmentCount += 1;

        try
        {
            await _enrollmentRepository.EnrollAsync(enrollment, isNewEnrollment, course);
        }
        catch (DbUpdateException)
        {
            var unchangedResult = ToResult(course.EnrollmentCount - 1);
            return ResultData<EnrollmentResult>.SuccessData(AlreadyEnrolledMessage, unchangedResult);
        }

        _catalogCache.InvalidateCourse(course.Id, course.Slug);
        var enrolledResult = ToResult(course.EnrollmentCount);
        return ResultData<EnrollmentResult>.SuccessData("Đã đăng ký khóa học.", enrolledResult);
    }

    public async Task<IResultData<EnrollmentResult>> DeleteAsync(DeleteEnrollment model, Guid userId)
    {
        var enrollment = await _enrollmentRepository.GetAsync(userId, model.CourseId);
        if (enrollment is null)
        {
            return ResultData<EnrollmentResult>.NotFound("Bạn chưa đăng ký khóa học này.");
        }

        var course = await _courseRepository.GetByIdAsync(model.CourseId);
        if (course is null)
        {
            return ResultData<EnrollmentResult>.NotFound("Không tìm thấy khóa học.");
        }

        enrollment.MarkDeleted(userId);
        course.EnrollmentCount = Math.Max(0, course.EnrollmentCount - 1);

        var isCancelled = await _enrollmentRepository.CancelAsync(enrollment, course, userId);
        if (!isCancelled)
        {
            return ResultData<EnrollmentResult>.Failed("Không hủy được đăng ký.");
        }

        _catalogCache.InvalidateCourse(course.Id, course.Slug);
        var cancelledResult = ToResult(course.EnrollmentCount);
        return ResultData<EnrollmentResult>.SuccessData("Đã hủy đăng ký khóa học.", cancelledResult);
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

    private static EnrollmentResult ToResult(int enrollmentCount)
    {
        var result = new EnrollmentResult
        {
            EnrollmentCount = enrollmentCount
        };
        return result;
    }
}

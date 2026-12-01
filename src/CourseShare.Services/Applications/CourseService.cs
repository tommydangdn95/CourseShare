using CourseShare.Services.Caching;
using CourseShare.Services.Consts;
using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Course;
using CourseShare.Services.Enums;
using CourseShare.Services.Models;
using CourseShare.Services.Models.Criterias;
using CourseShare.Services.Repositories;
using CourseShare.Services.Utils;
using CourseShare.Services.ViewModels._CourseViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseShare.Services.Applications;

public class CourseService : ICourseService
{
    private const string CourseNotFoundMessage = "Không tìm thấy khóa học.";
    private const string ForbiddenMessage = "Bạn không có quyền quản lý khóa học này.";

    private readonly ICourseRepository _courseRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICategoryService _categoryService;
    private readonly IUploadService _uploadService;
    private readonly ICatalogCache _catalogCache;

    public CourseService(ICourseRepository courseRepository, ICategoryRepository categoryRepository, IUserRepository userRepository,
        ICategoryService categoryService, IUploadService uploadService, ICatalogCache catalogCache)
    {
        _courseRepository = courseRepository;
        _categoryRepository = categoryRepository;
        _userRepository = userRepository;
        _categoryService = categoryService;
        _uploadService = uploadService;
        _catalogCache = catalogCache;
    }

    public async Task<CourseListFilter> GetListFilterAsync(bool isAdmin, CancellationToken cancellationToken)
    {
        var statusOptions = EnumHelper.ToSelectList<CourseStatus>();
        statusOptions.Insert(0, new SelectListItem("Tất cả trạng thái", string.Empty));

        var instructorOptions = isAdmin ? await GetInstructorOptionsAsync(null, cancellationToken) : new List<SelectListItem>();
        instructorOptions.Insert(0, new SelectListItem("Tất cả giảng viên", string.Empty));

        return new CourseListFilter
        {
            StatusOptions = statusOptions,
            InstructorOptions = instructorOptions,
            ShowInstructorFilter = isAdmin
        };
    }

    public async Task<IResultData<CourseList>> GetListAsync(GetListCourse query, Guid userId, bool isAdmin,
        CancellationToken cancellationToken)
    {
        var criteria = new GetListCourseCriteria
        {
            Keyword = query.Keyword.TrimToNull(),
            Status = query.Status,
            InstructorId = isAdmin ? query.InstructorId : userId,
            SortOrder = CourseSortOrder.RecentlyUpdated,
            Page = Paging.NormalizePage(query.Page),
            RowsPerPage = GetListCourse.DefaultRowsPerPage
        };

        var pagedCourses = await _courseRepository.GetListAsync(criteria, cancellationToken);
        return ResultData<CourseList>.SuccessData(new CourseList
        {
            Items = pagedCourses.Items.Select(ToViewItem).ToList(),
            Paging = pagedCourses.ToPaging(),
            ShowInstructor = isAdmin,
            HasFilter = criteria.Keyword is not null || query.Status.HasValue || (isAdmin && query.InstructorId.HasValue)
        });
    }

    public async Task<CreateCourse> GetForCreateAsync(bool isAdmin, CancellationToken cancellationToken)
    {
        var model = new CreateCourse();
        await FillOptionsAsync(model, isAdmin, cancellationToken);
        return model;
    }

    public async Task<IResultData<UpdateCourse>> GetForEditAsync(Guid courseId, Guid userId, bool isAdmin,
        CancellationToken cancellationToken)
    {
        var courseResult = await FindManageableCourseAsync(courseId, userId, isAdmin, cancellationToken);
        if (!courseResult.IsSuccess)
        {
            return ResultData<UpdateCourse>.From(courseResult);
        }

        var course = courseResult.Data!;
        var model = new UpdateCourse
        {
            CourseId = course.Id,
            Title = course.Title,
            Slug = course.Slug,
            CategoryId = course.CategoryId,
            ShortDescription = course.ShortDescription,
            Description = course.Description,
            Level = course.Level,
            InstructorId = course.InstructorId,
            Status = course.Status,
            ThumbnailUrl = MediaUrls.ForThumbnail(course.Id, course.ThumbnailPath),
            LessonCount = course.LessonCount,
            EnrollmentCount = course.EnrollmentCount
        };
        await FillOptionsAsync(model, isAdmin, cancellationToken);

        return ResultData<UpdateCourse>.SuccessData(model);
    }

    public async Task<IResultData<Guid>> CreateAsync(CreateCourse model, Guid userId, bool isAdmin,
        CancellationToken cancellationToken)
    {
        var referenceCheck = await CheckReferencesAsync(model, isAdmin, cancellationToken);
        if (!referenceCheck.IsSuccess)
        {
            return ResultData<Guid>.From(referenceCheck);
        }

        var thumbnailResult = await SaveThumbnailAsync(model, cancellationToken);
        if (!thumbnailResult.IsSuccess)
        {
            return ResultData<Guid>.From(thumbnailResult);
        }

        var title = model.Title.Trim();
        var course = new Course
        {
            Slug = await SlugGenerator.GenerateUniqueAsync(title, SlugGenerator.CourseSlugMaximumLength,
                slug => _courseRepository.SlugExistsAsync(slug, cancellationToken)),
            InstructorId = isAdmin && model.InstructorId.HasValue ? model.InstructorId.Value : userId,
            Status = CourseStatus.Draft,
            ThumbnailPath = thumbnailResult.Data
        };
        ApplyChanges(course, model);
        course.MarkCreated(userId);

        if (!await _courseRepository.CreateAsync(course, cancellationToken))
        {
            return ResultData<Guid>.From(Result.Failed("Không lưu được khóa học."));
        }

        _catalogCache.InvalidateCategories();
        return ResultData<Guid>.SuccessData("Đã tạo khóa học. Hãy thêm bài giảng để có thể xuất bản.", course.Id);
    }

    public async Task<IResult> UpdateAsync(UpdateCourse model, Guid userId, bool isAdmin, CancellationToken cancellationToken)
    {
        var courseResult = await FindManageableCourseAsync(model.CourseId, userId, isAdmin, cancellationToken);
        if (!courseResult.IsSuccess)
        {
            return courseResult;
        }

        var referenceCheck = await CheckReferencesAsync(model, isAdmin, cancellationToken);
        if (!referenceCheck.IsSuccess)
        {
            return referenceCheck;
        }

        var thumbnailResult = await SaveThumbnailAsync(model, cancellationToken);
        if (!thumbnailResult.IsSuccess)
        {
            return thumbnailResult;
        }

        var course = courseResult.Data!;
        ApplyChanges(course, model);
        course.ThumbnailPath = thumbnailResult.Data ?? course.ThumbnailPath;
        if (isAdmin && model.InstructorId.HasValue)
        {
            course.InstructorId = model.InstructorId.Value;
        }

        course.MarkUpdated(userId);

        if (!await _courseRepository.UpdateAsync(course, cancellationToken))
        {
            return Result.Failed("Không lưu được khóa học.");
        }

        _catalogCache.InvalidateCatalogFor(course.Id, course.Slug);
        return Result.Success("Đã lưu khóa học.");
    }

    public async Task<IResult> UpdateStatusAsync(UpdateCourseStatus model, Guid userId, bool isAdmin,
        CancellationToken cancellationToken)
    {
        var courseResult = await FindManageableCourseAsync(model.CourseId, userId, isAdmin, cancellationToken);
        if (!courseResult.IsSuccess)
        {
            return courseResult;
        }

        var course = courseResult.Data!;
        var transitionCheck = CheckStatusTransition(course, model.Status);
        if (!transitionCheck.IsSuccess)
        {
            return transitionCheck;
        }

        course.Status = model.Status;
        if (model.Status == CourseStatus.Published)
        {
            course.PublishedDate ??= DateTime.UtcNow;
        }

        course.MarkUpdated(userId);

        if (!await _courseRepository.UpdateAsync(course, cancellationToken))
        {
            return Result.Failed("Không đổi được trạng thái khóa học.");
        }

        _catalogCache.InvalidateCatalogFor(course.Id, course.Slug);
        return Result.Success(model.Status == CourseStatus.Published ? "Đã xuất bản khóa học." : "Đã ẩn khóa học.");
    }

    public async Task<IResult> DeleteAsync(DeleteCourse model, Guid userId, bool isAdmin, CancellationToken cancellationToken)
    {
        var courseResult = await FindManageableCourseAsync(model.CourseId, userId, isAdmin, cancellationToken);
        if (!courseResult.IsSuccess)
        {
            return courseResult;
        }

        var course = courseResult.Data!;
        if (course.EnrollmentCount > 0 && !model.IsConfirmed)
        {
            return Result.Conflict($"Khóa học có {course.EnrollmentCount} học viên, học viên sẽ không truy cập được nữa.");
        }

        if (!await _courseRepository.DeleteAsync(course.Id, userId, cancellationToken))
        {
            return Result.Failed("Không xóa được khóa học.");
        }

        _catalogCache.InvalidateCatalogFor(course.Id, course.Slug);
        return Result.Success("Đã xóa khóa học.");
    }

    private async Task<IResultData<Course>> FindManageableCourseAsync(Guid courseId, Guid userId, bool isAdmin,
        CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetByIdAsync(courseId, cancellationToken);
        if (course is null)
        {
            return ResultData<Course>.From(Result.NotFound(CourseNotFoundMessage));
        }

        return isAdmin || course.InstructorId == userId
            ? ResultData<Course>.SuccessData(course)
            : ResultData<Course>.From(Result.Forbidden(ForbiddenMessage));
    }

    private async Task<IResult> CheckReferencesAsync(CreateCourse model, bool isAdmin, CancellationToken cancellationToken)
    {
        if (!model.CategoryId.HasValue || !await _categoryRepository.ExistsAsync(model.CategoryId.Value, cancellationToken))
        {
            return Result.InvalidField(nameof(CreateCourse.CategoryId), "Vui lòng chọn danh mục hợp lệ.");
        }

        if (!isAdmin || !model.InstructorId.HasValue)
        {
            return Result.Success();
        }

        var instructor = await _userRepository.GetInRolesAsync(model.InstructorId.Value, RoleConst.CourseOwners, cancellationToken);
        return instructor is null
            ? Result.InvalidField(nameof(CreateCourse.InstructorId), "Giảng viên không hợp lệ.")
            : Result.Success();
    }

    private async Task<IResultData<string?>> SaveThumbnailAsync(CreateCourse model, CancellationToken cancellationToken)
    {
        if (model.Thumbnail is null)
        {
            return ResultData<string?>.SuccessData(null);
        }

        var saveResult = await _uploadService.SaveImageAsync(model.Thumbnail, nameof(CreateCourse.Thumbnail), cancellationToken);
        return saveResult.IsSuccess
            ? ResultData<string?>.SuccessData(saveResult.Data!.RelativePath)
            : ResultData<string?>.From(saveResult);
    }

    private static IResult CheckStatusTransition(Course course, CourseStatus requestedStatus) =>
        requestedStatus switch
        {
            CourseStatus.Published when course.Status == CourseStatus.Published =>
                Result.Failed("Khóa học đã được xuất bản."),
            CourseStatus.Published when course.LessonCount == 0 =>
                Result.Failed("Cần ít nhất 1 bài giảng để xuất bản khóa học."),
            CourseStatus.Published => Result.Success(),
            CourseStatus.Hidden when course.Status == CourseStatus.Published => Result.Success(),
            CourseStatus.Hidden => Result.Failed("Chỉ ẩn được khóa học đang xuất bản."),
            _ => Result.Failed("Không thể chuyển khóa học về trạng thái nháp.")
        };

    private async Task FillOptionsAsync(CreateCourse model, bool isAdmin, CancellationToken cancellationToken)
    {
        model.CategoryOptions = await _categoryService.GetSelectListAsync(model.CategoryId, cancellationToken);
        model.LevelOptions = EnumHelper.ToSelectList<CourseLevel>(model.Level);
        model.CanChooseInstructor = isAdmin;
        model.MaximumImageSizeInMegabytes = _uploadService.MaximumImageSizeInMegabytes;

        if (isAdmin)
        {
            model.InstructorOptions = await GetInstructorOptionsAsync(model.InstructorId, cancellationToken);
        }
    }

    private async Task<List<SelectListItem>> GetInstructorOptionsAsync(Guid? selectedInstructorId, CancellationToken cancellationToken)
    {
        var instructors = await _userRepository.GetListByRolesAsync(RoleConst.CourseOwners, cancellationToken);
        return instructors
            .Select(instructor => new SelectListItem(
                $"{instructor.FullName} ({instructor.Email})",
                instructor.UserId.ToString(),
                instructor.UserId == selectedInstructorId))
            .ToList();
    }

    private static void ApplyChanges(Course course, CreateCourse model)
    {
        course.Title = model.Title.Trim();
        course.CategoryId = model.CategoryId!.Value;
        course.ShortDescription = model.ShortDescription.Trim();
        course.Description = model.Description.TrimToNull();
        course.Level = model.Level;
    }

    private static CourseViewItem ToViewItem(CourseItem course) =>
        new()
        {
            CourseId = course.CourseId,
            Title = course.Title,
            Slug = course.Slug,
            ThumbnailUrl = MediaUrls.ForThumbnail(course.CourseId, course.ThumbnailPath),
            CategoryName = course.CategoryName,
            InstructorName = course.InstructorName,
            Status = course.Status,
            LessonCount = course.LessonCount,
            EnrollmentCount = course.EnrollmentCount,
            LastModifiedDate = course.LastModifiedDate
        };
}

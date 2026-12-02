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

    public async Task<CourseListFilter> GetListFilterAsync(bool isAdmin)
    {
        var statusOptions = EnumHelper.ToSelectList<CourseStatus>();
        var allStatusesOption = new SelectListItem("Tất cả trạng thái", string.Empty);
        statusOptions.Insert(0, allStatusesOption);

        var instructorOptions = new List<SelectListItem>();
        if (isAdmin)
        {
            instructorOptions = await GetInstructorOptionsAsync(null);
        }

        var allInstructorsOption = new SelectListItem("Tất cả giảng viên", string.Empty);
        instructorOptions.Insert(0, allInstructorsOption);

        var filter = new CourseListFilter
        {
            StatusOptions = statusOptions,
            InstructorOptions = instructorOptions,
            ShowInstructorFilter = isAdmin
        };
        return filter;
    }

    public async Task<IResultData<CourseList>> GetListAsync(GetListCourse query, Guid userId, bool isAdmin)
    {
        var instructorId = isAdmin ? query.InstructorId : userId;
        var criteria = new GetListCourseCriteria
        {
            Keyword = query.Keyword.TrimToNull(),
            Status = query.Status,
            InstructorId = instructorId,
            SortOrder = CourseSortOrder.RecentlyUpdated,
            Page = Paging.NormalizePage(query.Page),
            RowsPerPage = GetListCourse.DefaultRowsPerPage
        };

        var pagedCourses = await _courseRepository.GetListAsync(criteria);
        var hasInstructorFilter = isAdmin && query.InstructorId.HasValue;
        var courseList = new CourseList
        {
            Items = pagedCourses.Items.Select(ToViewItem).ToList(),
            Paging = pagedCourses.ToPaging(),
            ShowInstructor = isAdmin,
            HasFilter = criteria.Keyword is not null || query.Status.HasValue || hasInstructorFilter
        };
        return ResultData<CourseList>.SuccessData(courseList);
    }

    public async Task<CreateCourse> GetForCreateAsync(bool isAdmin)
    {
        var model = new CreateCourse();
        await FillOptionsAsync(model, isAdmin);
        return model;
    }

    public async Task<IResultData<UpdateCourse>> GetForEditAsync(Guid courseId, Guid userId, bool isAdmin)
    {
        var courseResult = await FindManageableCourseAsync(courseId, userId, isAdmin);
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
        await FillOptionsAsync(model, isAdmin);

        return ResultData<UpdateCourse>.SuccessData(model);
    }

    public async Task<IResultData<Guid>> CreateAsync(CreateCourse model, Guid userId, bool isAdmin)
    {
        var referenceCheck = await CheckReferencesAsync(model, isAdmin);
        if (!referenceCheck.IsSuccess)
        {
            return ResultData<Guid>.From(referenceCheck);
        }

        var thumbnailResult = await SaveThumbnailAsync(model);
        if (!thumbnailResult.IsSuccess)
        {
            return ResultData<Guid>.From(thumbnailResult);
        }

        var title = model.Title.Trim();
        var slug = await GenerateUniqueSlugAsync(title);
        var instructorId = userId;
        if (isAdmin && model.InstructorId.HasValue)
        {
            instructorId = model.InstructorId.Value;
        }

        var course = new Course
        {
            Slug = slug,
            InstructorId = instructorId,
            Status = CourseStatus.Draft,
            ThumbnailPath = thumbnailResult.Data
        };
        ApplyChanges(course, model);
        course.MarkCreated(userId);

        var isCreated = await _courseRepository.CreateAsync(course);
        if (!isCreated)
        {
            return ResultData<Guid>.Failed("Không lưu được khóa học.");
        }

        _catalogCache.InvalidateCategories();
        return ResultData<Guid>.SuccessData("Đã tạo khóa học. Hãy thêm bài giảng để có thể xuất bản.", course.Id);
    }

    public async Task<IResult> UpdateAsync(UpdateCourse model, Guid userId, bool isAdmin)
    {
        var courseResult = await FindManageableCourseAsync(model.CourseId, userId, isAdmin);
        if (!courseResult.IsSuccess)
        {
            return courseResult;
        }

        var referenceCheck = await CheckReferencesAsync(model, isAdmin);
        if (!referenceCheck.IsSuccess)
        {
            return referenceCheck;
        }

        var thumbnailResult = await SaveThumbnailAsync(model);
        if (!thumbnailResult.IsSuccess)
        {
            return thumbnailResult;
        }

        var course = courseResult.Data!;
        ApplyChanges(course, model);
        if (thumbnailResult.Data is not null)
        {
            course.ThumbnailPath = thumbnailResult.Data;
        }

        if (isAdmin && model.InstructorId.HasValue)
        {
            course.InstructorId = model.InstructorId.Value;
        }

        course.MarkUpdated(userId);

        var isUpdated = await _courseRepository.UpdateAsync(course);
        if (!isUpdated)
        {
            return Result.Failed("Không lưu được khóa học.");
        }

        _catalogCache.InvalidateCatalogFor(course.Id, course.Slug);
        return Result.Success("Đã lưu khóa học.");
    }

    public async Task<IResult> UpdateStatusAsync(UpdateCourseStatus model, Guid userId, bool isAdmin)
    {
        var courseResult = await FindManageableCourseAsync(model.CourseId, userId, isAdmin);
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
        if (model.Status == CourseStatus.Published && !course.PublishedDate.HasValue)
        {
            course.PublishedDate = DateTime.UtcNow;
        }

        course.MarkUpdated(userId);

        var isUpdated = await _courseRepository.UpdateAsync(course);
        if (!isUpdated)
        {
            return Result.Failed("Không đổi được trạng thái khóa học.");
        }

        _catalogCache.InvalidateCatalogFor(course.Id, course.Slug);
        if (model.Status == CourseStatus.Published)
        {
            return Result.Success("Đã xuất bản khóa học.");
        }

        return Result.Success("Đã ẩn khóa học.");
    }

    public async Task<IResult> DeleteAsync(DeleteCourse model, Guid userId, bool isAdmin)
    {
        var courseResult = await FindManageableCourseAsync(model.CourseId, userId, isAdmin);
        if (!courseResult.IsSuccess)
        {
            return courseResult;
        }

        var course = courseResult.Data!;
        if (course.EnrollmentCount > 0 && !model.IsConfirmed)
        {
            return Result.Conflict($"Khóa học có {course.EnrollmentCount} học viên, học viên sẽ không truy cập được nữa.");
        }

        var isDeleted = await _courseRepository.DeleteAsync(course.Id, userId);
        if (!isDeleted)
        {
            return Result.Failed("Không xóa được khóa học.");
        }

        _catalogCache.InvalidateCatalogFor(course.Id, course.Slug);
        return Result.Success("Đã xóa khóa học.");
    }

    private async Task<IResultData<Course>> FindManageableCourseAsync(Guid courseId, Guid userId, bool isAdmin)
    {
        var course = await _courseRepository.GetByIdAsync(courseId);
        if (course is null)
        {
            return ResultData<Course>.NotFound(CourseNotFoundMessage);
        }

        if (!isAdmin && course.InstructorId != userId)
        {
            return ResultData<Course>.Forbidden(ForbiddenMessage);
        }

        return ResultData<Course>.SuccessData(course);
    }

    private async Task<IResult> CheckReferencesAsync(CreateCourse model, bool isAdmin)
    {
        if (!model.CategoryId.HasValue)
        {
            return Result.InvalidField(nameof(CreateCourse.CategoryId), "Vui lòng chọn danh mục hợp lệ.");
        }

        var categoryExists = await _categoryRepository.ExistsAsync(model.CategoryId.Value);
        if (!categoryExists)
        {
            return Result.InvalidField(nameof(CreateCourse.CategoryId), "Vui lòng chọn danh mục hợp lệ.");
        }

        if (!isAdmin || !model.InstructorId.HasValue)
        {
            return Result.Success();
        }

        var instructor = await _userRepository.GetInRolesAsync(model.InstructorId.Value, RoleConst.CourseOwners);
        if (instructor is null)
        {
            return Result.InvalidField(nameof(CreateCourse.InstructorId), "Giảng viên không hợp lệ.");
        }

        return Result.Success();
    }

    private async Task<IResultData<string?>> SaveThumbnailAsync(CreateCourse model)
    {
        if (model.Thumbnail is null)
        {
            return ResultData<string?>.SuccessData(null);
        }

        var saveResult = await _uploadService.SaveImageAsync(model.Thumbnail, nameof(CreateCourse.Thumbnail));
        if (!saveResult.IsSuccess)
        {
            return ResultData<string?>.From(saveResult);
        }

        return ResultData<string?>.SuccessData(saveResult.Data!.RelativePath);
    }

    private async Task<string> GenerateUniqueSlugAsync(string title)
    {
        var baseSlug = SlugGenerator.CreateBaseSlug(title, SlugGenerator.CourseSlugMaximumLength);
        var slug = baseSlug;
        var suffix = SlugGenerator.FirstDuplicateSuffix;
        var slugExists = await _courseRepository.SlugExistsAsync(slug);
        while (slugExists)
        {
            slug = SlugGenerator.AppendSuffix(baseSlug, suffix);
            suffix++;
            slugExists = await _courseRepository.SlugExistsAsync(slug);
        }

        return slug;
    }

    private static IResult CheckStatusTransition(Course course, CourseStatus requestedStatus)
    {
        switch (requestedStatus)
        {
            case CourseStatus.Published:
                if (course.Status == CourseStatus.Published)
                {
                    return Result.Failed("Khóa học đã được xuất bản.");
                }

                if (course.LessonCount == 0)
                {
                    return Result.Failed("Cần ít nhất 1 bài giảng để xuất bản khóa học.");
                }

                return Result.Success();
            case CourseStatus.Hidden:
                if (course.Status != CourseStatus.Published)
                {
                    return Result.Failed("Chỉ ẩn được khóa học đang xuất bản.");
                }

                return Result.Success();
            default:
                return Result.Failed("Không thể chuyển khóa học về trạng thái nháp.");
        }
    }

    private async Task FillOptionsAsync(CreateCourse model, bool isAdmin)
    {
        model.CategoryOptions = await _categoryService.GetSelectListAsync(model.CategoryId);
        model.LevelOptions = EnumHelper.ToSelectList<CourseLevel>(model.Level);
        model.CanChooseInstructor = isAdmin;
        model.MaximumImageSizeInMegabytes = _uploadService.MaximumImageSizeInMegabytes;

        if (isAdmin)
        {
            model.InstructorOptions = await GetInstructorOptionsAsync(model.InstructorId);
        }
    }

    private async Task<List<SelectListItem>> GetInstructorOptionsAsync(Guid? selectedInstructorId)
    {
        var instructors = await _userRepository.GetListByRolesAsync(RoleConst.CourseOwners);
        var options = new List<SelectListItem>();
        foreach (var instructor in instructors)
        {
            var text = $"{instructor.FullName} ({instructor.Email})";
            var isSelected = instructor.UserId == selectedInstructorId;
            var option = new SelectListItem(text, instructor.UserId.ToString(), isSelected);
            options.Add(option);
        }

        return options;
    }

    private static void ApplyChanges(Course course, CreateCourse model)
    {
        course.Title = model.Title.Trim();
        course.CategoryId = model.CategoryId!.Value;
        course.ShortDescription = model.ShortDescription.Trim();
        course.Description = model.Description.TrimToNull();
        course.Level = model.Level;
    }

    private static CourseViewItem ToViewItem(CourseItem course)
    {
        var viewItem = new CourseViewItem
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
        return viewItem;
    }
}

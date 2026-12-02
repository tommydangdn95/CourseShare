using CourseShare.Services.Caching;
using CourseShare.Services.Consts;
using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Media;
using CourseShare.Services.Enums;
using CourseShare.Services.Models;
using CourseShare.Services.Repositories;
using CourseShare.Services.Utils;
using CourseShare.Services.ViewModels._LessonViewModels;

namespace CourseShare.Services.Applications;

public class LessonService : ILessonService
{
    private const string CourseNotFoundMessage = "Không tìm thấy khóa học.";
    private const string LessonNotFoundMessage = "Không tìm thấy bài giảng.";
    private const string ForbiddenMessage = "Bạn không có quyền quản lý khóa học này.";

    private readonly ILessonRepository _lessonRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IUploadService _uploadService;
    private readonly ICatalogCache _catalogCache;

    public LessonService(ILessonRepository lessonRepository, ICourseRepository courseRepository, IUploadService uploadService,
        ICatalogCache catalogCache)
    {
        _lessonRepository = lessonRepository;
        _courseRepository = courseRepository;
        _uploadService = uploadService;
        _catalogCache = catalogCache;
    }

    public async Task<IResultData<LessonList>> GetListAsync(Guid courseId, Guid userId, bool isAdmin)
    {
        var courseResult = await FindManageableCourseAsync(courseId, userId, isAdmin);
        if (!courseResult.IsSuccess)
        {
            return ResultData<LessonList>.From(courseResult);
        }

        var course = courseResult.Data!;
        var lessons = await _lessonRepository.GetListByCourseAsync(courseId);
        var lessonViewItems = lessons
            .Select(lesson => new LessonViewItem
            {
                LessonId = lesson.LessonId,
                Title = lesson.Title,
                DurationSeconds = lesson.DurationSeconds,
                FileSizeBytes = lesson.FileSizeBytes,
                IsPreview = lesson.IsPreview,
                OrderIndex = lesson.OrderIndex
            })
            .ToList();

        var lessonList = new LessonList
        {
            CourseId = course.Id,
            CourseTitle = course.Title,
            CourseSlug = course.Slug,
            CourseStatus = course.Status,
            Items = lessonViewItems
        };
        return ResultData<LessonList>.SuccessData(lessonList);
    }

    public async Task<IResultData<CreateLesson>> GetForCreateAsync(Guid courseId, Guid userId, bool isAdmin)
    {
        var courseResult = await FindManageableCourseAsync(courseId, userId, isAdmin);
        if (!courseResult.IsSuccess)
        {
            return ResultData<CreateLesson>.From(courseResult);
        }

        var model = new CreateLesson
        {
            CourseId = courseId,
            CourseTitle = courseResult.Data!.Title,
            MaximumVideoSizeInMegabytes = _uploadService.MaximumVideoSizeInMegabytes
        };
        return ResultData<CreateLesson>.SuccessData(model);
    }

    public async Task<IResultData<UpdateLesson>> GetForEditAsync(Guid lessonId, Guid userId, bool isAdmin)
    {
        var lessonResult = await FindManageableLessonAsync(lessonId, userId, isAdmin);
        if (!lessonResult.IsSuccess)
        {
            return ResultData<UpdateLesson>.From(lessonResult);
        }

        var (lesson, course) = lessonResult.Data;
        var model = new UpdateLesson
        {
            LessonId = lesson.Id,
            CourseId = course.Id,
            CourseTitle = course.Title,
            Title = lesson.Title,
            Content = lesson.Content,
            IsPreview = lesson.IsPreview,
            DurationSeconds = lesson.DurationSeconds,
            OriginalFileName = lesson.OriginalFileName,
            FileSizeBytes = lesson.FileSizeBytes,
            VideoUrl = MediaUrls.ForLessonVideo(lesson.Id),
            MaximumVideoSizeInMegabytes = _uploadService.MaximumVideoSizeInMegabytes
        };
        return ResultData<UpdateLesson>.SuccessData(model);
    }

    public async Task<IResultData<Guid>> CreateAsync(CreateLesson model, Guid userId, bool isAdmin)
    {
        var courseResult = await FindManageableCourseAsync(model.CourseId, userId, isAdmin);
        if (!courseResult.IsSuccess)
        {
            return ResultData<Guid>.From(courseResult);
        }

        if (model.Video is null)
        {
            return ResultData<Guid>.InvalidField(nameof(CreateLesson.Video), "Vui lòng chọn file video.");
        }

        var videoResult = await _uploadService.SaveVideoAsync(model.Video, nameof(CreateLesson.Video));
        if (!videoResult.IsSuccess)
        {
            return ResultData<Guid>.From(videoResult);
        }

        var course = courseResult.Data!;
        var highestOrderIndex = await _lessonRepository.GetMaxOrderIndexAsync(course.Id);
        var lesson = new Lesson
        {
            CourseId = course.Id,
            OrderIndex = highestOrderIndex + 1
        };
        ApplyChanges(lesson, model);
        ApplyVideo(lesson, videoResult.Data!, model.DurationSeconds);
        lesson.MarkCreated(userId);

        course.LessonCount += 1;
        course.TotalDurationSeconds += lesson.DurationSeconds;
        course.MarkUpdated(userId);

        var isCreated = await _lessonRepository.CreateAsync(lesson, course);
        if (!isCreated)
        {
            return ResultData<Guid>.Failed("Không lưu được bài giảng.");
        }

        _catalogCache.InvalidateCatalogFor(course.Id, course.Slug);
        return ResultData<Guid>.SuccessData("Đã thêm bài giảng.", lesson.Id);
    }

    public async Task<IResultData<Guid>> UpdateAsync(UpdateLesson model, Guid userId, bool isAdmin)
    {
        var lessonResult = await FindManageableLessonAsync(model.LessonId, userId, isAdmin);
        if (!lessonResult.IsSuccess)
        {
            return ResultData<Guid>.From(lessonResult);
        }

        var (lesson, course) = lessonResult.Data;
        if (model.Video is not null)
        {
            var videoResult = await _uploadService.SaveVideoAsync(model.Video, nameof(UpdateLesson.Video));
            if (!videoResult.IsSuccess)
            {
                return ResultData<Guid>.From(videoResult);
            }

            var previousDurationSeconds = lesson.DurationSeconds;
            ApplyVideo(lesson, videoResult.Data!, model.DurationSeconds);
            var newTotalDurationSeconds = course.TotalDurationSeconds - previousDurationSeconds + lesson.DurationSeconds;
            course.TotalDurationSeconds = Math.Max(0, newTotalDurationSeconds);
        }

        ApplyChanges(lesson, model);
        lesson.MarkUpdated(userId);
        course.MarkUpdated(userId);

        var isUpdated = await _lessonRepository.UpdateAsync(lesson, course);
        if (!isUpdated)
        {
            return ResultData<Guid>.Failed("Không lưu được bài giảng.");
        }

        _catalogCache.InvalidateCatalogFor(course.Id, course.Slug);
        return ResultData<Guid>.SuccessData("Đã lưu bài giảng.", course.Id);
    }

    public async Task<IResult> DeleteAsync(DeleteLesson model, Guid userId, bool isAdmin)
    {
        var lessonResult = await FindManageableLessonAsync(model.LessonId, userId, isAdmin);
        if (!lessonResult.IsSuccess)
        {
            return lessonResult;
        }

        var (lesson, course) = lessonResult.Data;
        lesson.MarkDeleted(userId);
        course.LessonCount = Math.Max(0, course.LessonCount - 1);
        course.TotalDurationSeconds = Math.Max(0, course.TotalDurationSeconds - lesson.DurationSeconds);

        var courseWasHidden = course.Status == CourseStatus.Published && course.LessonCount == 0;
        if (courseWasHidden)
        {
            course.Status = CourseStatus.Hidden;
        }

        course.MarkUpdated(userId);

        var isDeleted = await _lessonRepository.DeleteAsync(lesson, course, userId);
        if (!isDeleted)
        {
            return Result.Failed("Không xóa được bài giảng.");
        }

        _catalogCache.InvalidateCatalogFor(course.Id, course.Slug);
        if (courseWasHidden)
        {
            return Result.Success("Đã xóa bài giảng. Khóa học không còn bài nào nên đã được chuyển sang trạng thái ẩn.");
        }

        return Result.Success("Đã xóa bài giảng.");
    }

    public async Task<IResult> ReorderAsync(ReorderLesson model, Guid userId, bool isAdmin)
    {
        var courseResult = await FindManageableCourseAsync(model.CourseId, userId, isAdmin);
        if (!courseResult.IsSuccess)
        {
            return courseResult;
        }

        var lessons = await _lessonRepository.GetTrackedByCourseAsync(model.CourseId);
        var containsExactlyCourseLessons = model.LessonIds.Count == lessons.Count &&
            model.LessonIds.Distinct().Count() == lessons.Count &&
            lessons.All(lesson => model.LessonIds.Contains(lesson.Id));
        if (!containsExactlyCourseLessons)
        {
            return Result.Failed("Danh sách bài giảng không khớp với khóa học. Vui lòng tải lại trang.");
        }

        var lessonsById = lessons.ToDictionary(lesson => lesson.Id);
        for (var position = 0; position < model.LessonIds.Count; position++)
        {
            var lesson = lessonsById[model.LessonIds[position]];
            lesson.OrderIndex = position + 1;
            lesson.MarkUpdated(userId);
        }

        var isReordered = await _lessonRepository.ReorderAsync(lessons);
        if (!isReordered)
        {
            return Result.Failed("Không lưu được thứ tự bài giảng.");
        }

        var course = courseResult.Data!;
        _catalogCache.InvalidateCatalogFor(course.Id, course.Slug);
        return Result.Success("Đã lưu thứ tự bài giảng.");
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

    private async Task<IResultData<(Lesson Lesson, Course Course)>> FindManageableLessonAsync(Guid lessonId, Guid userId,
        bool isAdmin)
    {
        var lesson = await _lessonRepository.GetByIdAsync(lessonId);
        if (lesson is null)
        {
            return ResultData<(Lesson, Course)>.NotFound(LessonNotFoundMessage);
        }

        var courseResult = await FindManageableCourseAsync(lesson.CourseId, userId, isAdmin);
        if (!courseResult.IsSuccess)
        {
            return ResultData<(Lesson, Course)>.From(courseResult);
        }

        return ResultData<(Lesson, Course)>.SuccessData((lesson, courseResult.Data!));
    }

    private static void ApplyChanges(Lesson lesson, LessonForm model)
    {
        lesson.Title = model.Title.Trim();
        lesson.Content = model.Content.TrimToNull();
        lesson.IsPreview = model.IsPreview;
    }

    private static void ApplyVideo(Lesson lesson, StoredFile video, int durationSeconds)
    {
        lesson.VideoPath = video.RelativePath;
        lesson.VideoContentType = video.ContentType;
        lesson.OriginalFileName = video.OriginalFileName;
        lesson.FileSizeBytes = video.SizeInBytes;
        lesson.DurationSeconds = Math.Clamp(durationSeconds, 0, UploadConst.MaximumDurationSeconds);
    }
}

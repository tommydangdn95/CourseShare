using CourseShare.Services.Applications;
using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[AllowAnonymous]
[Route("[controller]")]
public sealed class MediaController : BaseController
{
    private const int ImageCacheSeconds = 7 * 24 * 60 * 60;

    private readonly IMediaService _mediaService;

    public MediaController(IMediaService mediaService)
    {
        _mediaService = mediaService;
    }

    [HttpGet("video/{lessonId:guid}")]
    public async Task<IActionResult> Video(Guid lessonId)
    {
        var result = await _mediaService.GetLessonVideoAsync(lessonId, CurrentUserIdOrNull, IsAdmin);
        if (!result.IsSuccess)
        {
            return ErrorResponse(result);
        }

        Response.Headers.CacheControl = "private, no-store";
        return PhysicalFile(result.Data!.PhysicalPath, result.Data.ContentType, enableRangeProcessing: true);
    }

    [HttpGet("thumbnail/{courseId:guid}")]
    [ResponseCache(Duration = ImageCacheSeconds, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Thumbnail(Guid courseId)
    {
        var result = await _mediaService.GetThumbnailAsync(courseId);
        return ImageOrNotFound(result);
    }

    [HttpGet("avatar/{userId:guid}")]
    [ResponseCache(Duration = ImageCacheSeconds, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Avatar(Guid userId)
    {
        var result = await _mediaService.GetAvatarAsync(userId);
        return ImageOrNotFound(result);
    }

    private IActionResult ImageOrNotFound(IResultData<MediaFile> result)
    {
        if (!result.IsSuccess)
        {
            return NotFound();
        }

        return PhysicalFile(result.Data!.PhysicalPath, result.Data.ContentType);
    }
}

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
    public async Task<IActionResult> Video(Guid lessonId, CancellationToken cancellationToken)
    {
        var result = await _mediaService.GetLessonVideoAsync(lessonId, CurrentUserIdOrNull, IsAdmin, cancellationToken);
        if (!result.IsSuccess)
        {
            return ErrorResponse(result);
        }

        Response.Headers.CacheControl = "private, no-store";
        return PhysicalFile(result.Data!.PhysicalPath, result.Data.ContentType, enableRangeProcessing: true);
    }

    [HttpGet("thumbnail/{courseId:guid}")]
    [ResponseCache(Duration = ImageCacheSeconds, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Thumbnail(Guid courseId, CancellationToken cancellationToken) =>
        ImageOrNotFound(await _mediaService.GetThumbnailAsync(courseId, cancellationToken));

    [HttpGet("avatar/{userId:guid}")]
    [ResponseCache(Duration = ImageCacheSeconds, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Avatar(Guid userId, CancellationToken cancellationToken) =>
        ImageOrNotFound(await _mediaService.GetAvatarAsync(userId, cancellationToken));

    private IActionResult ImageOrNotFound(IResultData<MediaFile> result) =>
        result.IsSuccess ? PhysicalFile(result.Data!.PhysicalPath, result.Data.ContentType) : NotFound();
}

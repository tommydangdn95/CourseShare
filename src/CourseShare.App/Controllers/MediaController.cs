using CourseShare.App.Infrastructure.Http;
using CourseShare.Service.Common;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[AllowAnonymous]
[Route("media")]
public sealed class MediaController : Controller
{
    private const int ImageCacheSeconds = 7 * 24 * 60 * 60;

    private readonly IMediaService _mediaService;

    public MediaController(IMediaService mediaService)
    {
        _mediaService = mediaService;
    }

    [HttpGet("lessons/{lessonId:int}/video")]
    public async Task<IActionResult> LessonVideo(int lessonId, CancellationToken cancellationToken)
    {
        var result = await _mediaService.GetLessonVideoAsync(lessonId, cancellationToken);
        if (!result.Succeeded)
        {
            return StatusCode(result.Error.ToStatusCode());
        }

        Response.Headers.CacheControl = "private, no-store";
        return PhysicalFile(result.Value!.PhysicalPath, result.Value.ContentType, enableRangeProcessing: true);
    }

    [HttpGet("images/{fileName}")]
    [ResponseCache(Duration = ImageCacheSeconds, Location = ResponseCacheLocation.Any)]
    public IActionResult Image(string fileName)
    {
        var result = _mediaService.GetImage(fileName);
        return result.Succeeded
            ? PhysicalFile(result.Value!.PhysicalPath, result.Value.ContentType)
            : StatusCode(result.Error.ToStatusCode());
    }
}

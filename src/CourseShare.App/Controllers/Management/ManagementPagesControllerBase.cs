using CourseShare.App.Infrastructure.Http;
using CourseShare.App.ViewModels.Management;
using CourseShare.Domain.Common;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Management;

[Route("[area]")]
public abstract class ManagementPagesControllerBase : Controller
{
    private const string ViewFolder = "~/Views/Shared/Management/";

    private readonly ICourseManagementService _courseService;
    private readonly ILessonManagementService _lessonService;

    protected ManagementPagesControllerBase(ICourseManagementService courseService, ILessonManagementService lessonService)
    {
        _courseService = courseService;
        _lessonService = lessonService;
    }

    private string AreaBasePath => "/" + ((string?)RouteData.Values["area"] ?? string.Empty).ToLowerInvariant();

    private bool IsAdminArea => string.Equals((string?)RouteData.Values["area"], Roles.Admin, StringComparison.OrdinalIgnoreCase);

    [HttpGet("courses")]
    public IActionResult Index() =>
        ManagementView("CourseList", new ManagementPage(IsAdminArea ? "Tất cả khóa học" : "Khóa học của tôi", AreaBasePath, IsAdminArea));

    [HttpGet("courses/create")]
    public IActionResult Create() =>
        ManagementView("CourseForm", new ManagementPage("Tạo khóa học", AreaBasePath, IsAdminArea));

    [HttpGet("courses/{courseId:int}/edit")]
    public async Task<IActionResult> Edit(int courseId, CancellationToken cancellationToken)
    {
        var result = await _courseService.GetCourseAsync(courseId, cancellationToken);
        return result.ToErrorPage() ??
            ManagementView("CourseForm", new ManagementPage("Sửa khóa học", AreaBasePath, IsAdminArea, courseId));
    }

    [HttpGet("courses/{courseId:int}/lessons")]
    public async Task<IActionResult> Lessons(int courseId, CancellationToken cancellationToken)
    {
        var result = await _courseService.GetCourseAsync(courseId, cancellationToken);
        return result.ToErrorPage() ??
            ManagementView("LessonList", new ManagementPage("Bài giảng", AreaBasePath, IsAdminArea, courseId));
    }

    [HttpGet("courses/{courseId:int}/lessons/create")]
    public async Task<IActionResult> CreateLesson(int courseId, CancellationToken cancellationToken)
    {
        var result = await _courseService.GetCourseAsync(courseId, cancellationToken);
        return result.ToErrorPage() ??
            ManagementView("LessonForm", new ManagementPage("Thêm bài giảng", AreaBasePath, IsAdminArea, courseId));
    }

    [HttpGet("lessons/{lessonId:int}/edit")]
    public async Task<IActionResult> EditLesson(int lessonId, CancellationToken cancellationToken)
    {
        var result = await _lessonService.GetLessonAsync(lessonId, cancellationToken);
        return result.ToErrorPage() ??
            ManagementView("LessonForm",
                new ManagementPage("Sửa bài giảng", AreaBasePath, IsAdminArea, result.Value!.Course.Id, lessonId));
    }

    private ViewResult ManagementView(string viewName, ManagementPage page) => View(ViewFolder + viewName + ".cshtml", page);
}

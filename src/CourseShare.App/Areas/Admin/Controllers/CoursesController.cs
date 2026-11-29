using CourseShare.App.Controllers.Management;
using CourseShare.Domain.Common;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public sealed class CoursesController : ManagementPagesControllerBase
{
    public CoursesController(ICourseManagementService courseService, ILessonManagementService lessonService)
        : base(courseService, lessonService)
    {
    }
}

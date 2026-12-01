using CourseShare.App.Controllers.Management;
using CourseShare.Services.Applications;
using CourseShare.Services.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleConst.Admin)]
[Route("admin/[controller]")]
public sealed class CourseController : CourseManagementControllerBase
{
    public CourseController(ICourseService courseService) : base(courseService)
    {
    }
}

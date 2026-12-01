using CourseShare.App.Controllers.Management;
using CourseShare.Services.Applications;
using CourseShare.Services.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Areas.Instructor.Controllers;

[Area("Instructor")]
[Authorize(Roles = RoleConst.InstructorOrAdmin)]
[Route("instructor/[controller]")]
public sealed class CourseController : CourseManagementControllerBase
{
    public CourseController(ICourseService courseService) : base(courseService)
    {
    }
}

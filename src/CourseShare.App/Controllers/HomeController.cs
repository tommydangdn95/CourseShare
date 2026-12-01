using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[Route("")]
[Route("[controller]")]
public sealed class HomeController : BaseController
{
    [HttpGet("")]
    public IActionResult Index() => View();
}

using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

public sealed class HomeController : Controller
{
    [HttpGet("/")]
    public IActionResult Index() => View();
}

using CourseShare.App.Infrastructure.Presentation;

namespace CourseShare.App.Controllers.Management;

public abstract class ManagementControllerBase : BaseController
{
    protected string ManagementBasePath
    {
        get
        {
            return ManagementArea.BasePathFor(RouteData.Values["area"] as string);
        }
    }
}

using CourseShare.Services.ViewModels._CategoryViewModels;

namespace CourseShare.Services.ViewModels.Clients._CourseViewModels;

public class HomePage
{
    public int PublishedCourseCount { get; set; }
    public List<CategoryViewItem> Categories { get; set; } = new();
    public CourseGrid NewestCourses { get; set; } = new();
    public CourseGrid PopularCourses { get; set; } = new();
    public CourseGrid RecentlyViewedCourses { get; set; } = new();
}

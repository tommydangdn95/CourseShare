using CourseShare.Services.ViewModels._CategoryViewModels;

namespace CourseShare.Services.ViewModels.Clients._CourseViewModels;

public class HomePage
{
    public int PublishedCourseCount { get; set; }
    public List<CategoryViewItem> Categories { get; set; } = new();
    public List<CourseCardViewItem> NewestCourses { get; set; } = new();
    public List<CourseCardViewItem> PopularCourses { get; set; } = new();
    public List<CourseCardViewItem> RecentlyViewedCourses { get; set; } = new();
}

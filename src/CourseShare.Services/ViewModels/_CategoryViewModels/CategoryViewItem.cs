namespace CourseShare.Services.ViewModels._CategoryViewModels;

public class CategoryViewItem
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public int CourseCount { get; set; }
    public int PublishedCourseCount { get; set; }
}

namespace CourseShare.Services.Dtos.ApplicationDtos._Category;

public sealed class CategoryItem
{
    public Guid CategoryId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Description { get; init; }
    public int DisplayOrder { get; init; }
    public int CourseCount { get; init; }
    public int PublishedCourseCount { get; init; }
}

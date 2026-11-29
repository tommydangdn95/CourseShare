namespace CourseShare.Service.Dtos.Categories;

public sealed record CategorySummary(
    int Id,
    string Name,
    string Slug,
    string? Description,
    int DisplayOrder,
    int PublishedCourseCount,
    int CourseCount);

public sealed record CategoryOption(int Id, string Name, string Slug, int PublishedCourseCount);

public sealed record CategoryInput(string Name, string? Description, int DisplayOrder);

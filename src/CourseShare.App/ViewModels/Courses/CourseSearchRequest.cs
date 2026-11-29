using CourseShare.Domain.Enums;
using CourseShare.Service.Dtos.Courses;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.ViewModels.Courses;

public sealed class CourseSearchRequest
{
    [FromQuery(Name = "q")]
    public string? Keyword { get; set; }

    [FromQuery(Name = "categoryId")]
    public int? CategoryId { get; set; }

    [FromQuery(Name = "level")]
    public CourseLevel? Level { get; set; }

    [FromQuery(Name = "sort")]
    public CourseSortOrder SortOrder { get; set; } = CourseSortOrder.Newest;

    [FromQuery(Name = "page")]
    public int Page { get; set; } = 1;

    public CourseSearchQuery ToQuery() => new(Keyword, CategoryId, Level, SortOrder, Page);
}

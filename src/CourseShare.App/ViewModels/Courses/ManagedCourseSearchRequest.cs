using CourseShare.Domain.Enums;
using CourseShare.Service.Dtos.Courses;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.ViewModels.Courses;

public sealed class ManagedCourseSearchRequest
{
    [FromQuery(Name = "q")]
    public string? Search { get; set; }

    [FromQuery(Name = "status")]
    public CourseStatus? Status { get; set; }

    [FromQuery(Name = "instructorId")]
    public string? InstructorId { get; set; }

    [FromQuery(Name = "page")]
    public int Page { get; set; } = 1;

    public ManagedCourseQuery ToQuery() => new(Search, Status, InstructorId, Page);
}

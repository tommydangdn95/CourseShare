using CourseShare.Domain.Data;
using CourseShare.Domain.Entities;
using CourseShare.Domain.Enums;
using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Courses;

namespace CourseShare.Service.Implementations.Queries;

public static class CourseCardQueries
{
    public static IQueryable<Course> PublishedCourses(this AppDbContext dbContext) =>
        dbContext.Courses.Where(course => course.Status == CourseStatus.Published);

    public static IQueryable<CourseCard> SelectCards(this IQueryable<Course> courses, AppDbContext dbContext) =>
        from course in courses
        join category in dbContext.Categories on course.CategoryId equals category.Id
        join instructor in dbContext.Users on course.InstructorId equals instructor.Id
        select new CourseCard(
            course.Id,
            course.Title,
            course.Slug,
            course.ThumbnailPath == null ? null : MediaUrls.MediaPrefix + course.ThumbnailPath,
            category.Name,
            instructor.FullName,
            course.Level,
            course.LessonCount,
            course.TotalDurationSeconds,
            course.EnrollmentCount);

    public static IOrderedQueryable<Course> ApplySortOrder(this IQueryable<Course> courses, CourseSortOrder sortOrder) =>
        sortOrder switch
        {
            CourseSortOrder.MostPopular => courses
                .OrderByDescending(course => course.EnrollmentCount)
                .ThenByDescending(course => course.PublishedAt),
            CourseSortOrder.TitleAscending => courses.OrderBy(course => course.Title),
            _ => courses.OrderByDescending(course => course.PublishedAt).ThenByDescending(course => course.Id)
        };
}

using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Course;
using CourseShare.Services.Enums;
using CourseShare.Services.Models;
using CourseShare.Services.Models.Criterias;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Services.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly AppDbContext _dbContext;

    public CourseRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> CreateAsync(Course course)
    {
        _dbContext.Courses.Add(course);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(Course course)
    {
        _dbContext.Courses.Update(course);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(Guid courseId, Guid deletedBy)
    {
        var now = DateTime.UtcNow;
        var affectedRows = await _dbContext.Courses
            .Where(course => course.Id == courseId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(course => course.IsDeleted, true)
                .SetProperty(course => course.DeletedDate, now)
                .SetProperty(course => course.DeletedBy, deletedBy)
                .SetProperty(course => course.UpdatedDate, now)
                .SetProperty(course => course.UpdatedBy, deletedBy));

        return affectedRows > 0;
    }

    public Task<Course?> GetByIdAsync(Guid courseId)
    {
        return _dbContext.Courses.FirstOrDefaultAsync(course => course.Id == courseId);
    }

    public Task<Course?> GetBySlugAsync(string slug)
    {
        return _dbContext.Courses.AsNoTracking().FirstOrDefaultAsync(course => course.Slug == slug);
    }

    public Task<Guid?> GetIdBySlugAsync(string slug)
    {
        return _dbContext.Courses.AsNoTracking()
            .Where(course => course.Slug == slug)
            .Select(course => (Guid?)course.Id)
            .FirstOrDefaultAsync();
    }

    public Task<bool> SlugExistsAsync(string slug)
    {
        return _dbContext.Courses.IgnoreQueryFilters().AnyAsync(course => course.Slug == slug);
    }

    public Task<int> CountByCategoryAsync(Guid categoryId)
    {
        return _dbContext.Courses.CountAsync(course => course.CategoryId == categoryId);
    }

    public Task<int> CountAsync(Guid? instructorId, CourseStatus? status)
    {
        var query = _dbContext.Courses.AsNoTracking();

        if (instructorId.HasValue)
        {
            query = query.Where(course => course.InstructorId == instructorId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(course => course.Status == status.Value);
        }

        return query.CountAsync();
    }

    public Task<int> SumEnrollmentsAsync(Guid instructorId)
    {
        return _dbContext.Courses.AsNoTracking()
            .Where(course => course.InstructorId == instructorId)
            .SumAsync(course => course.EnrollmentCount);
    }

    public async Task<PagedResult<CourseItem>> GetListAsync(GetListCourseCriteria criteria)
    {
        var query = FilterCourses(criteria);

        var totalCount = await query.CountAsync();
        var items = await SelectItems(Sort(query, criteria.SortOrder)
                .Skip((criteria.Page - 1) * criteria.RowsPerPage)
                .Take(criteria.RowsPerPage))
            .ToListAsync();

        return new PagedResult<CourseItem>(items, totalCount, criteria.Page, criteria.RowsPerPage);
    }

    public Task<List<CourseItem>> GetPublishedByIdsAsync(IReadOnlyCollection<Guid> courseIds)
    {
        return SelectItems(_dbContext.Courses.AsNoTracking()
            .Where(course => course.Status == CourseStatus.Published && courseIds.Contains(course.Id)))
            .ToListAsync();
    }

    public Task<CourseDetailItem?> GetDetailBySlugAsync(string slug)
    {
        return (from course in _dbContext.Courses.AsNoTracking()
            join category in _dbContext.Categories on course.CategoryId equals category.Id
            join instructor in _dbContext.Users on course.InstructorId equals instructor.Id
            where course.Slug == slug
            select new CourseDetailItem
            {
                CourseId = course.Id,
                Title = course.Title,
                Slug = course.Slug,
                ShortDescription = course.ShortDescription,
                Description = course.Description,
                ThumbnailPath = course.ThumbnailPath,
                Level = course.Level,
                Status = course.Status,
                CategoryName = category.Name,
                InstructorId = instructor.Id,
                InstructorName = instructor.FullName,
                InstructorBio = instructor.Bio,
                InstructorAvatarPath = instructor.AvatarPath,
                LessonCount = course.LessonCount,
                TotalDurationSeconds = course.TotalDurationSeconds,
                EnrollmentCount = course.EnrollmentCount,
                PublishedDate = course.PublishedDate
            })
            .FirstOrDefaultAsync();
    }

    private IQueryable<Course> FilterCourses(GetListCourseCriteria criteria)
    {
        var query = _dbContext.Courses.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(criteria.Keyword))
        {
            var keyword = criteria.Keyword.Trim();
            query = query.Where(course => course.Title.Contains(keyword) || course.ShortDescription.Contains(keyword));
        }

        if (criteria.CategorySlug is not null)
        {
            query = query.Where(course => _dbContext.Categories
                .Any(category => category.Id == course.CategoryId && category.Slug == criteria.CategorySlug));
        }

        if (criteria.Level.HasValue)
        {
            query = query.Where(course => course.Level == criteria.Level.Value);
        }

        if (criteria.Status.HasValue)
        {
            query = query.Where(course => course.Status == criteria.Status.Value);
        }

        if (criteria.InstructorId.HasValue)
        {
            query = query.Where(course => course.InstructorId == criteria.InstructorId.Value);
        }

        return query;
    }

    private static IQueryable<Course> Sort(IQueryable<Course> query, CourseSortOrder sortOrder)
    {
        switch (sortOrder)
        {
            case CourseSortOrder.MostPopular:
                return query
                    .OrderByDescending(course => course.EnrollmentCount)
                    .ThenByDescending(course => course.PublishedDate)
                    .ThenBy(course => course.Id);
            case CourseSortOrder.TitleAscending:
                return query
                    .OrderBy(course => course.Title)
                    .ThenBy(course => course.Id);
            case CourseSortOrder.RecentlyUpdated:
                return query
                    .OrderByDescending(course => course.UpdatedDate ?? course.CreatedDate)
                    .ThenBy(course => course.Id);
            default:
                return query
                    .OrderByDescending(course => course.PublishedDate ?? course.CreatedDate)
                    .ThenByDescending(course => course.CreatedDate)
                    .ThenBy(course => course.Id);
        }
    }

    private IQueryable<CourseItem> SelectItems(IQueryable<Course> courses)
    {
        return from course in courses
            join category in _dbContext.Categories on course.CategoryId equals category.Id
            join instructor in _dbContext.Users on course.InstructorId equals instructor.Id
            select new CourseItem
            {
                CourseId = course.Id,
                Title = course.Title,
                Slug = course.Slug,
                ShortDescription = course.ShortDescription,
                ThumbnailPath = course.ThumbnailPath,
                CategoryId = category.Id,
                CategoryName = category.Name,
                InstructorId = instructor.Id,
                InstructorName = instructor.FullName,
                Level = course.Level,
                Status = course.Status,
                LessonCount = course.LessonCount,
                TotalDurationSeconds = course.TotalDurationSeconds,
                EnrollmentCount = course.EnrollmentCount,
                PublishedDate = course.PublishedDate,
                LastModifiedDate = course.UpdatedDate ?? course.CreatedDate
            };
    }
}

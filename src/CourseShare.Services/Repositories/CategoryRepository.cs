using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Category;
using CourseShare.Services.Enums;
using CourseShare.Services.Models;
using CourseShare.Services.Models.Criterias;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Services.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _dbContext;

    public CategoryRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> CreateAsync(Category category, CancellationToken cancellationToken)
    {
        _dbContext.Categories.Add(category);
        return await _dbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> UpdateAsync(Category category, CancellationToken cancellationToken)
    {
        _dbContext.Categories.Update(category);
        return await _dbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteAsync(Guid categoryId, Guid deletedBy, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var affectedRows = await _dbContext.Categories
            .Where(category => category.Id == categoryId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(category => category.IsDeleted, true)
                .SetProperty(category => category.DeletedDate, now)
                .SetProperty(category => category.DeletedBy, deletedBy)
                .SetProperty(category => category.UpdatedDate, now)
                .SetProperty(category => category.UpdatedBy, deletedBy), cancellationToken);

        return affectedRows > 0;
    }

    public Task<Category?> GetByIdAsync(Guid categoryId, CancellationToken cancellationToken) =>
        _dbContext.Categories.FirstOrDefaultAsync(category => category.Id == categoryId, cancellationToken);

    public Task<bool> ExistsAsync(Guid categoryId, CancellationToken cancellationToken) =>
        _dbContext.Categories.AnyAsync(category => category.Id == categoryId, cancellationToken);

    public Task<bool> NameExistsAsync(string name, Guid? excludedCategoryId, CancellationToken cancellationToken) =>
        _dbContext.Categories.AnyAsync(category => category.Name == name && category.Id != excludedCategoryId, cancellationToken);

    public Task<bool> SlugExistsAsync(string slug, Guid? excludedCategoryId, CancellationToken cancellationToken) =>
        _dbContext.Categories.IgnoreQueryFilters()
            .AnyAsync(category => category.Slug == slug && category.Id != excludedCategoryId, cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken) =>
        _dbContext.Categories.CountAsync(cancellationToken);

    public async Task<PagedResult<CategoryItem>> GetListAsync(GetListCategoryCriteria criteria, CancellationToken cancellationToken)
    {
        var query = _dbContext.Categories.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(criteria.Keyword))
        {
            var keyword = criteria.Keyword.Trim();
            query = query.Where(category => category.Name.Contains(keyword));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await SelectItems(query
                .OrderBy(category => category.DisplayOrder)
                .ThenBy(category => category.Name)
                .Skip((criteria.Page - 1) * criteria.RowsPerPage)
                .Take(criteria.RowsPerPage))
            .ToListAsync(cancellationToken);

        return new PagedResult<CategoryItem>(items, totalCount, criteria.Page, criteria.RowsPerPage);
    }

    public Task<List<CategoryItem>> GetAllAsync(CancellationToken cancellationToken) =>
        SelectItems(_dbContext.Categories.AsNoTracking()
                .OrderBy(category => category.DisplayOrder)
                .ThenBy(category => category.Name))
            .ToListAsync(cancellationToken);

    private IQueryable<CategoryItem> SelectItems(IQueryable<Category> categories) =>
        categories.Select(category => new CategoryItem
        {
            CategoryId = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            DisplayOrder = category.DisplayOrder,
            CourseCount = _dbContext.Courses.Count(course => course.CategoryId == category.Id),
            PublishedCourseCount = _dbContext.Courses
                .Count(course => course.CategoryId == category.Id && course.Status == CourseStatus.Published)
        });
}

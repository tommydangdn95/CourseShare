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

    public async Task<bool> CreateAsync(Category category)
    {
        _dbContext.Categories.Add(category);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        _dbContext.Categories.Update(category);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(Guid categoryId, Guid deletedBy)
    {
        var now = DateTime.UtcNow;
        var affectedRows = await _dbContext.Categories
            .Where(category => category.Id == categoryId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(category => category.IsDeleted, true)
                .SetProperty(category => category.DeletedDate, now)
                .SetProperty(category => category.DeletedBy, deletedBy)
                .SetProperty(category => category.UpdatedDate, now)
                .SetProperty(category => category.UpdatedBy, deletedBy));

        return affectedRows > 0;
    }

    public Task<Category?> GetByIdAsync(Guid categoryId)
    {
        return _dbContext.Categories.FirstOrDefaultAsync(category => category.Id == categoryId);
    }

    public Task<bool> ExistsAsync(Guid categoryId)
    {
        return _dbContext.Categories.AnyAsync(category => category.Id == categoryId);
    }

    public Task<bool> NameExistsAsync(string name, Guid? excludedCategoryId)
    {
        return _dbContext.Categories.AnyAsync(category => category.Name == name && category.Id != excludedCategoryId);
    }

    public Task<bool> SlugExistsAsync(string slug, Guid? excludedCategoryId)
    {
        return _dbContext.Categories.IgnoreQueryFilters()
            .AnyAsync(category => category.Slug == slug && category.Id != excludedCategoryId);
    }

    public Task<int> CountAsync()
    {
        return _dbContext.Categories.CountAsync();
    }

    public async Task<PagedResult<CategoryItem>> GetListAsync(GetListCategoryCriteria criteria)
    {
        var query = _dbContext.Categories.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(criteria.Keyword))
        {
            var keyword = criteria.Keyword.Trim();
            query = query.Where(category => category.Name.Contains(keyword));
        }

        var totalCount = await query.CountAsync();
        var items = await SelectItems(query
                .OrderBy(category => category.DisplayOrder)
                .ThenBy(category => category.Name)
                .Skip((criteria.Page - 1) * criteria.RowsPerPage)
                .Take(criteria.RowsPerPage))
            .ToListAsync();

        return new PagedResult<CategoryItem>(items, totalCount, criteria.Page, criteria.RowsPerPage);
    }

    public Task<List<CategoryItem>> GetAllAsync()
    {
        return SelectItems(_dbContext.Categories.AsNoTracking()
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Name))
            .ToListAsync();
    }

    private IQueryable<CategoryItem> SelectItems(IQueryable<Category> categories)
    {
        return categories.Select(category => new CategoryItem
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
}

using CourseShare.Domain.Common;
using CourseShare.Domain.Data;
using CourseShare.Domain.Entities;
using CourseShare.Domain.Enums;
using CourseShare.Service.Caching;
using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Categories;
using CourseShare.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Service.Implementations;

public sealed class CategoryService : ICategoryService
{
    private const int SlugMaximumLength = 120;

    private readonly AppDbContext _dbContext;
    private readonly ICatalogCache _catalogCache;

    public CategoryService(AppDbContext dbContext, ICatalogCache catalogCache)
    {
        _dbContext = dbContext;
        _catalogCache = catalogCache;
    }

    public async Task<IReadOnlyList<CategoryOption>> GetPublicCategoriesAsync(CancellationToken cancellationToken)
    {
        var categories = await GetCachedSummariesAsync(cancellationToken);
        return categories
            .Select(category => new CategoryOption(category.Id, category.Name, category.Slug, category.PublishedCourseCount))
            .ToList();
    }

    public async Task<IReadOnlyList<CategorySummary>> GetCategoriesAsync(string? search, CancellationToken cancellationToken)
    {
        var categories = await GetCachedSummariesAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(search))
        {
            return categories;
        }

        var keyword = search.Trim();
        return categories
            .Where(category => category.Name.Contains(keyword, StringComparison.CurrentCultureIgnoreCase))
            .ToList();
    }

    public async Task<Result<CategorySummary>> GetCategoryAsync(int categoryId, CancellationToken cancellationToken)
    {
        var categories = await GetCachedSummariesAsync(cancellationToken);
        var category = categories.FirstOrDefault(summary => summary.Id == categoryId);

        return category is null
            ? Result<CategorySummary>.From(Result.NotFound("Không tìm thấy danh mục."))
            : Result<CategorySummary>.Success(category);
    }

    public async Task<Result<CategorySummary>> CreateAsync(CategoryInput input, CancellationToken cancellationToken)
    {
        var name = input.Name.Trim();
        var validation = await ValidateNameAsync(name, excludedCategoryId: null, cancellationToken);
        if (!validation.Succeeded)
        {
            return Result<CategorySummary>.From(validation);
        }

        var category = new Category
        {
            Name = name,
            Slug = await GenerateUniqueSlugAsync(name),
            Description = NormalizeOptionalText(input.Description),
            DisplayOrder = input.DisplayOrder
        };

        _dbContext.Categories.Add(category);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _catalogCache.InvalidateCategories();

        return await SummaryResultAsync(category.Id, "Đã thêm danh mục.", cancellationToken);
    }

    public async Task<Result<CategorySummary>> UpdateAsync(int categoryId, CategoryInput input, CancellationToken cancellationToken)
    {
        var category = await _dbContext.Categories.FirstOrDefaultAsync(existing => existing.Id == categoryId, cancellationToken);
        if (category is null)
        {
            return Result<CategorySummary>.From(Result.NotFound("Không tìm thấy danh mục."));
        }

        var name = input.Name.Trim();
        var validation = await ValidateNameAsync(name, categoryId, cancellationToken);
        if (!validation.Succeeded)
        {
            return Result<CategorySummary>.From(validation);
        }

        if (!string.Equals(category.Name, name, StringComparison.Ordinal))
        {
            category.Slug = await GenerateUniqueSlugAsync(name, categoryId);
        }

        category.Name = name;
        category.Description = NormalizeOptionalText(input.Description);
        category.DisplayOrder = input.DisplayOrder;

        await _dbContext.SaveChangesAsync(cancellationToken);
        _catalogCache.InvalidateCategories();
        _catalogCache.InvalidateCourseListings();

        return await SummaryResultAsync(category.Id, "Đã cập nhật danh mục.", cancellationToken);
    }

    public async Task<Result> DeleteAsync(int categoryId, CancellationToken cancellationToken)
    {
        var category = await _dbContext.Categories.FirstOrDefaultAsync(existing => existing.Id == categoryId, cancellationToken);
        if (category is null)
        {
            return Result.NotFound("Không tìm thấy danh mục.");
        }

        var courseCount = await _dbContext.Courses.CountAsync(course => course.CategoryId == categoryId, cancellationToken);
        if (courseCount > 0)
        {
            return Result.Conflict($"Danh mục đang có {courseCount} khóa học.");
        }

        _dbContext.Categories.Remove(category);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _catalogCache.InvalidateCategories();

        return Result.Success("Đã xóa danh mục.");
    }

    private Task<IReadOnlyList<CategorySummary>> GetCachedSummariesAsync(CancellationToken cancellationToken) =>
        _catalogCache.GetOrCreateAsync(CacheEntry.Categories(), () => LoadSummariesAsync(cancellationToken));

    private async Task<IReadOnlyList<CategorySummary>> LoadSummariesAsync(CancellationToken cancellationToken) =>
        await _dbContext.Categories
            .AsNoTracking()
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Name)
            .Select(category => new CategorySummary(
                category.Id,
                category.Name,
                category.Slug,
                category.Description,
                category.DisplayOrder,
                _dbContext.Courses.Count(course => course.CategoryId == category.Id && course.Status == CourseStatus.Published),
                _dbContext.Courses.Count(course => course.CategoryId == category.Id)))
            .ToListAsync(cancellationToken);

    private async Task<Result<CategorySummary>> SummaryResultAsync(int categoryId, string message, CancellationToken cancellationToken)
    {
        var result = await GetCategoryAsync(categoryId, cancellationToken);
        return result.Succeeded ? Result<CategorySummary>.Success(result.Value!, message) : result;
    }

    private async Task<Result> ValidateNameAsync(string name, int? excludedCategoryId, CancellationToken cancellationToken)
    {
        if (name.Length == 0)
        {
            return Result.InvalidField(nameof(CategoryInput.Name), "Vui lòng nhập tên danh mục.");
        }

        var nameIsTaken = await _dbContext.Categories.AnyAsync(
            category => category.Name == name && category.Id != excludedCategoryId, cancellationToken);

        return nameIsTaken
            ? Result.InvalidField(nameof(CategoryInput.Name), $"Danh mục \"{name}\" đã tồn tại.")
            : Result.Success();
    }

    private Task<string> GenerateUniqueSlugAsync(string name, int? excludedCategoryId = null) =>
        SlugGenerator.GenerateUniqueAsync(name, SlugMaximumLength, slug =>
            _dbContext.Categories.IgnoreQueryFilters()
                .AnyAsync(category => category.Slug == slug && category.Id != excludedCategoryId));

    private static string? NormalizeOptionalText(string? text) =>
        string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}

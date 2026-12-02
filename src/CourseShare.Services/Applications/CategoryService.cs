using CourseShare.Services.Caching;
using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Category;
using CourseShare.Services.Models;
using CourseShare.Services.Models.Criterias;
using CourseShare.Services.Repositories;
using CourseShare.Services.Utils;
using CourseShare.Services.ViewModels._CategoryViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseShare.Services.Applications;

public class CategoryService : ICategoryService
{
    private const string CategoryNotFoundMessage = "Không tìm thấy danh mục.";

    private readonly ICategoryRepository _categoryRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ICatalogCache _catalogCache;

    public CategoryService(ICategoryRepository categoryRepository, ICourseRepository courseRepository, ICatalogCache catalogCache)
    {
        _categoryRepository = categoryRepository;
        _courseRepository = courseRepository;
        _catalogCache = catalogCache;
    }

    public async Task<IResultData<CategoryList>> GetListAsync(GetListCategory query)
    {
        var criteria = new GetListCategoryCriteria
        {
            Keyword = query.Keyword.TrimToNull(),
            Page = Paging.NormalizePage(query.Page),
            RowsPerPage = GetListCategory.DefaultRowsPerPage
        };

        var pagedCategories = await _categoryRepository.GetListAsync(criteria);
        var categoryList = new CategoryList
        {
            Items = pagedCategories.Items.Select(ToViewItem).ToList(),
            Paging = pagedCategories.ToPaging(),
            Keyword = criteria.Keyword
        };
        return ResultData<CategoryList>.SuccessData(categoryList);
    }

    public async Task<IReadOnlyList<CategoryViewItem>> GetAllAsync()
    {
        var cacheEntry = CacheEntry.Categories();
        if (_catalogCache.TryGetValue(cacheEntry, out List<CategoryViewItem>? cachedCategories))
        {
            return cachedCategories;
        }

        var categoryItems = await _categoryRepository.GetAllAsync();
        var categories = categoryItems.Select(ToViewItem).ToList();
        _catalogCache.Set(cacheEntry, categories);
        return categories;
    }

    public async Task<List<SelectListItem>> GetSelectListAsync(Guid? selectedCategoryId)
    {
        var categories = await GetAllAsync();
        var options = new List<SelectListItem>();
        foreach (var category in categories)
        {
            var isSelected = category.CategoryId == selectedCategoryId;
            var option = new SelectListItem(category.Name, category.CategoryId.ToString(), isSelected);
            options.Add(option);
        }

        return options;
    }

    public async Task<IResultData<UpdateCategory>> GetForEditAsync(Guid categoryId)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId);
        if (category is null)
        {
            return ResultData<UpdateCategory>.NotFound(CategoryNotFoundMessage);
        }

        var model = new UpdateCategory
        {
            CategoryId = category.Id,
            Name = category.Name,
            Description = category.Description,
            DisplayOrder = category.DisplayOrder
        };
        return ResultData<UpdateCategory>.SuccessData(model);
    }

    public async Task<IResultData<Guid>> CreateAsync(CreateCategory model, Guid userId)
    {
        var name = model.Name.Trim();
        var nameCheck = await CheckNameAvailableAsync(name, null);
        if (!nameCheck.IsSuccess)
        {
            return ResultData<Guid>.From(nameCheck);
        }

        var slug = await GenerateUniqueSlugAsync(name, null);
        var category = new Category
        {
            Name = name,
            Slug = slug,
            Description = model.Description.TrimToNull(),
            DisplayOrder = model.DisplayOrder
        };
        category.MarkCreated(userId);

        var isCreated = await _categoryRepository.CreateAsync(category);
        if (!isCreated)
        {
            return ResultData<Guid>.Failed("Không lưu được danh mục.");
        }

        _catalogCache.InvalidateCategories();
        return ResultData<Guid>.SuccessData("Đã thêm danh mục.", category.Id);
    }

    public async Task<IResult> UpdateAsync(UpdateCategory model, Guid userId)
    {
        var category = await _categoryRepository.GetByIdAsync(model.CategoryId);
        if (category is null)
        {
            return Result.NotFound(CategoryNotFoundMessage);
        }

        var name = model.Name.Trim();
        var nameCheck = await CheckNameAvailableAsync(name, category.Id);
        if (!nameCheck.IsSuccess)
        {
            return nameCheck;
        }

        if (!string.Equals(category.Name, name, StringComparison.Ordinal))
        {
            category.Slug = await GenerateUniqueSlugAsync(name, category.Id);
        }

        category.Name = name;
        category.Description = model.Description.TrimToNull();
        category.DisplayOrder = model.DisplayOrder;
        category.MarkUpdated(userId);

        var isUpdated = await _categoryRepository.UpdateAsync(category);
        if (!isUpdated)
        {
            return Result.Failed("Không lưu được danh mục.");
        }

        _catalogCache.InvalidateCategories();
        _catalogCache.InvalidateCourseListings();
        return Result.Success("Đã cập nhật danh mục.");
    }

    public async Task<IResult> DeleteAsync(DeleteCategory model, Guid userId)
    {
        var categoryExists = await _categoryRepository.ExistsAsync(model.CategoryId);
        if (!categoryExists)
        {
            return Result.NotFound(CategoryNotFoundMessage);
        }

        var courseCount = await _courseRepository.CountByCategoryAsync(model.CategoryId);
        if (courseCount > 0)
        {
            return Result.Failed($"Danh mục đang có {courseCount} khóa học.");
        }

        var isDeleted = await _categoryRepository.DeleteAsync(model.CategoryId, userId);
        if (!isDeleted)
        {
            return Result.Failed("Không xóa được danh mục.");
        }

        _catalogCache.InvalidateCategories();
        return Result.Success("Đã xóa danh mục.");
    }

    private async Task<IResult> CheckNameAvailableAsync(string name, Guid? excludedCategoryId)
    {
        var nameIsTaken = await _categoryRepository.NameExistsAsync(name, excludedCategoryId);
        if (nameIsTaken)
        {
            return Result.InvalidField(nameof(CreateCategory.Name), $"Danh mục \"{name}\" đã tồn tại.");
        }

        return Result.Success();
    }

    private async Task<string> GenerateUniqueSlugAsync(string name, Guid? excludedCategoryId)
    {
        var baseSlug = SlugGenerator.CreateBaseSlug(name, SlugGenerator.CategorySlugMaximumLength);
        var slug = baseSlug;
        var suffix = SlugGenerator.FirstDuplicateSuffix;
        var slugExists = await _categoryRepository.SlugExistsAsync(slug, excludedCategoryId);
        while (slugExists)
        {
            slug = SlugGenerator.AppendSuffix(baseSlug, suffix);
            suffix++;
            slugExists = await _categoryRepository.SlugExistsAsync(slug, excludedCategoryId);
        }

        return slug;
    }

    private static CategoryViewItem ToViewItem(CategoryItem category)
    {
        var viewItem = new CategoryViewItem
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            DisplayOrder = category.DisplayOrder,
            CourseCount = category.CourseCount,
            PublishedCourseCount = category.PublishedCourseCount
        };
        return viewItem;
    }
}

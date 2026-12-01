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

    public async Task<IResultData<CategoryList>> GetListAsync(GetListCategory query, CancellationToken cancellationToken)
    {
        var criteria = new GetListCategoryCriteria
        {
            Keyword = query.Keyword.TrimToNull(),
            Page = Paging.NormalizePage(query.Page),
            RowsPerPage = GetListCategory.DefaultRowsPerPage
        };

        var pagedCategories = await _categoryRepository.GetListAsync(criteria, cancellationToken);
        return ResultData<CategoryList>.SuccessData(new CategoryList
        {
            Items = pagedCategories.Items.Select(ToViewItem).ToList(),
            Paging = pagedCategories.ToPaging(),
            Keyword = criteria.Keyword
        });
    }

    public async Task<IReadOnlyList<CategoryViewItem>> GetAllAsync(CancellationToken cancellationToken) =>
        await _catalogCache.GetOrCreateAsync(CacheEntry.Categories(), async () =>
            (IReadOnlyList<CategoryViewItem>)(await _categoryRepository.GetAllAsync(cancellationToken)).Select(ToViewItem).ToList());

    public async Task<List<SelectListItem>> GetSelectListAsync(Guid? selectedCategoryId, CancellationToken cancellationToken)
    {
        var categories = await GetAllAsync(cancellationToken);
        return categories
            .Select(category => new SelectListItem(category.Name, category.CategoryId.ToString(), category.CategoryId == selectedCategoryId))
            .ToList();
    }

    public async Task<IResultData<UpdateCategory>> GetForEditAsync(Guid categoryId, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken);
        if (category is null)
        {
            return ResultData<UpdateCategory>.From(Result.NotFound(CategoryNotFoundMessage));
        }

        return ResultData<UpdateCategory>.SuccessData(new UpdateCategory
        {
            CategoryId = category.Id,
            Name = category.Name,
            Description = category.Description,
            DisplayOrder = category.DisplayOrder
        });
    }

    public async Task<IResultData<Guid>> CreateAsync(CreateCategory model, Guid userId, CancellationToken cancellationToken)
    {
        var name = model.Name.Trim();
        var nameCheck = await CheckNameAvailableAsync(name, null, cancellationToken);
        if (!nameCheck.IsSuccess)
        {
            return ResultData<Guid>.From(nameCheck);
        }

        var category = new Category
        {
            Name = name,
            Slug = await GenerateUniqueSlugAsync(name, null, cancellationToken),
            Description = model.Description.TrimToNull(),
            DisplayOrder = model.DisplayOrder
        };
        category.MarkCreated(userId);

        if (!await _categoryRepository.CreateAsync(category, cancellationToken))
        {
            return ResultData<Guid>.From(Result.Failed("Không lưu được danh mục."));
        }

        _catalogCache.InvalidateCategories();
        return ResultData<Guid>.SuccessData("Đã thêm danh mục.", category.Id);
    }

    public async Task<IResult> UpdateAsync(UpdateCategory model, Guid userId, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(model.CategoryId, cancellationToken);
        if (category is null)
        {
            return Result.NotFound(CategoryNotFoundMessage);
        }

        var name = model.Name.Trim();
        var nameCheck = await CheckNameAvailableAsync(name, category.Id, cancellationToken);
        if (!nameCheck.IsSuccess)
        {
            return nameCheck;
        }

        if (!string.Equals(category.Name, name, StringComparison.Ordinal))
        {
            category.Slug = await GenerateUniqueSlugAsync(name, category.Id, cancellationToken);
        }

        category.Name = name;
        category.Description = model.Description.TrimToNull();
        category.DisplayOrder = model.DisplayOrder;
        category.MarkUpdated(userId);

        if (!await _categoryRepository.UpdateAsync(category, cancellationToken))
        {
            return Result.Failed("Không lưu được danh mục.");
        }

        _catalogCache.InvalidateCategories();
        _catalogCache.InvalidateCourseListings();
        return Result.Success("Đã cập nhật danh mục.");
    }

    public async Task<IResult> DeleteAsync(DeleteCategory model, Guid userId, CancellationToken cancellationToken)
    {
        if (!await _categoryRepository.ExistsAsync(model.CategoryId, cancellationToken))
        {
            return Result.NotFound(CategoryNotFoundMessage);
        }

        var courseCount = await _courseRepository.CountByCategoryAsync(model.CategoryId, cancellationToken);
        if (courseCount > 0)
        {
            return Result.Failed($"Danh mục đang có {courseCount} khóa học.");
        }

        if (!await _categoryRepository.DeleteAsync(model.CategoryId, userId, cancellationToken))
        {
            return Result.Failed("Không xóa được danh mục.");
        }

        _catalogCache.InvalidateCategories();
        return Result.Success("Đã xóa danh mục.");
    }

    private async Task<IResult> CheckNameAvailableAsync(string name, Guid? excludedCategoryId, CancellationToken cancellationToken)
    {
        var nameIsTaken = await _categoryRepository.NameExistsAsync(name, excludedCategoryId, cancellationToken);
        return nameIsTaken
            ? Result.InvalidField(nameof(CreateCategory.Name), $"Danh mục \"{name}\" đã tồn tại.")
            : Result.Success();
    }

    private Task<string> GenerateUniqueSlugAsync(string name, Guid? excludedCategoryId, CancellationToken cancellationToken) =>
        SlugGenerator.GenerateUniqueAsync(name, SlugGenerator.CategorySlugMaximumLength,
            slug => _categoryRepository.SlugExistsAsync(slug, excludedCategoryId, cancellationToken));

    private static CategoryViewItem ToViewItem(CategoryItem category) =>
        new()
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            DisplayOrder = category.DisplayOrder,
            CourseCount = category.CourseCount,
            PublishedCourseCount = category.PublishedCourseCount
        };
}

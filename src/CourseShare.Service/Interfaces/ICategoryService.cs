using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Categories;

namespace CourseShare.Service.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryOption>> GetPublicCategoriesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<CategorySummary>> GetCategoriesAsync(string? search, CancellationToken cancellationToken);

    Task<Result<CategorySummary>> GetCategoryAsync(int categoryId, CancellationToken cancellationToken);

    Task<Result<CategorySummary>> CreateAsync(CategoryInput input, CancellationToken cancellationToken);

    Task<Result<CategorySummary>> UpdateAsync(int categoryId, CategoryInput input, CancellationToken cancellationToken);

    Task<Result> DeleteAsync(int categoryId, CancellationToken cancellationToken);
}

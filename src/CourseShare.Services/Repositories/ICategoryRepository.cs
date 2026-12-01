using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Category;
using CourseShare.Services.Models;
using CourseShare.Services.Models.Criterias;

namespace CourseShare.Services.Repositories;

public interface ICategoryRepository
{
    Task<bool> CreateAsync(Category category, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Category category, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid categoryId, Guid deletedBy, CancellationToken cancellationToken);
    Task<Category?> GetByIdAsync(Guid categoryId, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid categoryId, CancellationToken cancellationToken);
    Task<bool> NameExistsAsync(string name, Guid? excludedCategoryId, CancellationToken cancellationToken);
    Task<bool> SlugExistsAsync(string slug, Guid? excludedCategoryId, CancellationToken cancellationToken);
    Task<int> CountAsync(CancellationToken cancellationToken);
    Task<PagedResult<CategoryItem>> GetListAsync(GetListCategoryCriteria criteria, CancellationToken cancellationToken);
    Task<List<CategoryItem>> GetAllAsync(CancellationToken cancellationToken);
}

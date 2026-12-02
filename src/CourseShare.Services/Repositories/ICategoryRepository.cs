using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Category;
using CourseShare.Services.Models;
using CourseShare.Services.Models.Criterias;

namespace CourseShare.Services.Repositories;

public interface ICategoryRepository
{
    Task<bool> CreateAsync(Category category);
    Task<bool> UpdateAsync(Category category);
    Task<bool> DeleteAsync(Guid categoryId, Guid deletedBy);
    Task<Category?> GetByIdAsync(Guid categoryId);
    Task<bool> ExistsAsync(Guid categoryId);
    Task<bool> NameExistsAsync(string name, Guid? excludedCategoryId);
    Task<bool> SlugExistsAsync(string slug, Guid? excludedCategoryId);
    Task<int> CountAsync();
    Task<PagedResult<CategoryItem>> GetListAsync(GetListCategoryCriteria criteria);
    Task<List<CategoryItem>> GetAllAsync();
}

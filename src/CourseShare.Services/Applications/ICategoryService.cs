using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels._CategoryViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseShare.Services.Applications;

public interface ICategoryService
{
    Task<IResultData<CategoryList>> GetListAsync(GetListCategory query);
    Task<IReadOnlyList<CategoryViewItem>> GetAllAsync();
    Task<List<SelectListItem>> GetSelectListAsync(Guid? selectedCategoryId);

    Task<List<SelectListItem>> GetSlugSelectListAsync();
    Task<IResultData<UpdateCategory>> GetForEditAsync(Guid categoryId);
    Task<IResultData<Guid>> CreateAsync(CreateCategory model, Guid userId);
    Task<IResult> UpdateAsync(UpdateCategory model, Guid userId);
    Task<IResult> DeleteAsync(DeleteCategory model, Guid userId);
}

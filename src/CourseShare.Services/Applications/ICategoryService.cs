using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels._CategoryViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseShare.Services.Applications;

public interface ICategoryService
{
    Task<IResultData<CategoryList>> GetListAsync(GetListCategory query, CancellationToken cancellationToken);
    Task<IReadOnlyList<CategoryViewItem>> GetAllAsync(CancellationToken cancellationToken);
    Task<List<SelectListItem>> GetSelectListAsync(Guid? selectedCategoryId, CancellationToken cancellationToken);
    Task<IResultData<UpdateCategory>> GetForEditAsync(Guid categoryId, CancellationToken cancellationToken);
    Task<IResultData<Guid>> CreateAsync(CreateCategory model, Guid userId, CancellationToken cancellationToken);
    Task<IResult> UpdateAsync(UpdateCategory model, Guid userId, CancellationToken cancellationToken);
    Task<IResult> DeleteAsync(DeleteCategory model, Guid userId, CancellationToken cancellationToken);
}

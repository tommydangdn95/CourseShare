using CourseShare.Service.Storage;

namespace CourseShare.App.Infrastructure.Http;

public static class FormFileExtensions
{
    public static FileUpload? ToFileUpload(this IFormFile? formFile) =>
        formFile is null || formFile.Length == 0
            ? null
            : new FileUpload(formFile.OpenReadStream(), formFile.FileName, formFile.Length);
}

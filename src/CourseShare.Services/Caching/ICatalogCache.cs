namespace CourseShare.Services.Caching;

public interface ICatalogCache
{
    Task<TValue> GetOrCreateAsync<TValue>(CacheEntry entry, Func<Task<TValue>> valueFactory);

    void InvalidateCategories();

    void InvalidateCourseListings();

    void InvalidateCourse(Guid courseId, string slug);

    void InvalidateCatalogFor(Guid courseId, string slug);
}

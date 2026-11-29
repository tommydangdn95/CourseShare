namespace CourseShare.Service.Caching;

public interface ICatalogCache
{
    Task<TValue> GetOrCreateAsync<TValue>(CacheEntry entry, Func<Task<TValue>> valueFactory);

    void InvalidateCategories();

    void InvalidateCourseListings();

    void InvalidateCourse(int courseId, string slug);
}

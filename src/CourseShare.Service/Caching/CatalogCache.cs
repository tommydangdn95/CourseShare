using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;

namespace CourseShare.Service.Caching;

public sealed class CatalogCache : ICatalogCache
{
    private readonly IMemoryCache _memoryCache;
    private readonly object _listingsTokenLock = new();
    private CancellationTokenSource _listingsTokenSource = new();

    public CatalogCache(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }

    public async Task<TValue> GetOrCreateAsync<TValue>(CacheEntry entry, Func<Task<TValue>> valueFactory)
    {
        if (_memoryCache.TryGetValue(entry.Key, out TValue? cachedValue) && cachedValue is not null)
        {
            return cachedValue;
        }

        var value = await valueFactory();
        _memoryCache.Set(entry.Key, value, CreateOptions(entry));
        return value;
    }

    public void InvalidateCategories() => _memoryCache.Remove(CacheKeys.CategoriesAll);

    public void InvalidateCourseListings()
    {
        CancellationTokenSource expiredTokenSource;
        lock (_listingsTokenLock)
        {
            expiredTokenSource = _listingsTokenSource;
            _listingsTokenSource = new CancellationTokenSource();
        }

        expiredTokenSource.Cancel();
        expiredTokenSource.Dispose();
    }

    public void InvalidateCourse(int courseId, string slug)
    {
        _memoryCache.Remove(CacheKeys.CourseDetail(slug));
        _memoryCache.Remove(CacheKeys.CourseLessons(courseId));
    }

    private MemoryCacheEntryOptions CreateOptions(CacheEntry entry)
    {
        var options = new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = entry.AbsoluteExpiration };

        if (entry.SlidingExpiration.HasValue)
        {
            options.SlidingExpiration = entry.SlidingExpiration;
        }

        if (entry.BelongsToCourseListings)
        {
            lock (_listingsTokenLock)
            {
                options.AddExpirationToken(new CancellationChangeToken(_listingsTokenSource.Token));
            }
        }

        return options;
    }
}

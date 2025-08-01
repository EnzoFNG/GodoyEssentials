namespace GodoyEssentials.Redis.Services;

public interface IRedisCacheService
{
    Task SetAsync(string key, object value, TimeSpan? expirationTime = null);

    Task<T?> GetAsync<T>(string key);

    Task<T?> CreateAndGetAsync<T>(string key, Func<Task<T>> onCacheIsNullAsync, TimeSpan? expirationTime = null);

    Task RemoveAsync(string key);
}
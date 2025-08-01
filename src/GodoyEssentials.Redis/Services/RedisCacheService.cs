using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace GodoyEssentials.Redis.Services;

public sealed class RedisCacheService(IDistributedCache cache, string instanceName)
    : IRedisCacheService
{
    private static readonly TimeSpan DefaultExpirationTime = TimeSpan.FromHours(2);

    public async Task<T?> GetAsync<T>(string key)
    {
        var jsonResponse = await cache.GetStringAsync(GetKey(key));

        if (string.IsNullOrWhiteSpace(jsonResponse))
            return default;

        return JsonSerializer.Deserialize<T>(jsonResponse);
    }

    public async Task SetAsync(string key, object value, TimeSpan? expirationTime = null)
    {
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expirationTime ?? DefaultExpirationTime,
            SlidingExpiration = expirationTime / 3
        };

        var valueAsJson = JsonSerializer.Serialize(value);

        await cache.SetStringAsync(GetKey(key), valueAsJson, options);
    }

    public async Task RemoveAsync(string key)
    {
        await cache.RemoveAsync(GetKey(key));
    }

    private string GetKey(string key)
    {
        return $"{instanceName}:{key}";
    }

    public async Task<T?> CreateAndGetAsync<T>(string key, Func<Task<T>> onCacheIsNullAsync, TimeSpan? expirationTime = null)
    {
        var cacheResponse = await GetAsync<T>(key);
        var typeDefaultValue = default(T);

        if (cacheResponse is null || cacheResponse.Equals(typeDefaultValue))
        {
            var value = await onCacheIsNullAsync();
            await SetAsync(key, value!, expirationTime);
            return value;
        }

        return cacheResponse;
    }
}
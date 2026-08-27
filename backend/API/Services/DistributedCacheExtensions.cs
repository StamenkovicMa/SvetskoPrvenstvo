using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace API.Services;

public static class DistributedCacheExtensions
{
    public static async Task<T?> GetOrCreateAsync<T>(
        this IDistributedCache cache,
        string key,
        TimeSpan absoluteExpiration,
        Func<Task<T?>> factory,
        CancellationToken ct = default)
    {
        var cached = await cache.GetStringAsync(key, ct);
        if (cached is not null)
            return JsonSerializer.Deserialize<T>(cached);

        var value = await factory();
        await cache.SetStringAsync(
            key,
            JsonSerializer.Serialize(value),
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = absoluteExpiration },
            ct);

        return value;
    }
}

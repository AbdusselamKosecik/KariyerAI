using System.Text.Json;
using KariyerAI.Domain.Common;
using KariyerAI.Domain.Interfaces;
using KariyerAI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace KariyerAI.Infrastructure.Caching;

public class RedisCacheService : ICacheService
{
    private readonly IDatabase _database;
    private readonly IServiceProvider _serviceProvider;
    private static readonly TimeSpan DefaultExpiration = TimeSpan.FromHours(24);

    public RedisCacheService(
        IConnectionMultiplexer connectionMultiplexer,
        IServiceProvider serviceProvider)
    {
        _database = connectionMultiplexer.GetDatabase();
        _serviceProvider = serviceProvider;
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        var value = await _database.StringGetAsync(key);

        if (value.IsNullOrEmpty)
            return default;

        return JsonSerializer.Deserialize<T>(value.ToString());
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
    {
        var serialized = JsonSerializer.Serialize(value);
        await _database.StringSetAsync(key, serialized, expiration ?? DefaultExpiration);
    }

    public async Task RemoveAsync(string key)
    {
        await _database.KeyDeleteAsync(key);
    }

    public async Task<IEnumerable<string>> GetProhibitedWordsAsync()
    {
        var cacheKey = CacheKeys.ProhibitedWords;

        var cached = await GetAsync<IEnumerable<string>>(cacheKey);
        if (cached is not null)
            return cached;

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var wordList = await context.ProhibitedWords.Select(w => w.Word).ToListAsync();

        await SetAsync(cacheKey, wordList);

        return wordList;
    }
}

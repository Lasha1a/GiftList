using System.Text.Json;
using GiftList.Application.Common.Managers;
using GiftList.Domain.Common.Options;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace GiftList.Infrastructure.Managers;

public class RedisManager : IRedisManager
{
    private readonly IConnectionMultiplexer _connectionMultiplexer;
    private readonly ILogger<RedisManager> _logger;
    private const string RefreshTokenPrefix = "refresh_token:";
    private const string UserSessionPrefix = "user_session:";
    private const string OnlineUserPrefix = "online:user:";

    public RedisManager(
        IConnectionMultiplexer connectionMultiplexer,
        ILogger<RedisManager> logger,
        RedisOptions redisOptions)
    {
        _connectionMultiplexer = connectionMultiplexer;
        _logger = logger;
    }

    public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var db = _connectionMultiplexer.GetDatabase();
            var serializedValue = JsonSerializer.Serialize(value);
            return await db.StringSetAsync(key, serializedValue, expiry, When.Always);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting value in Redis for key {Key}", key);
            return false;
        }
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var db = _connectionMultiplexer.GetDatabase();
            var value = await db.StringGetAsync(key);

            if (value.IsNullOrEmpty)
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(value!.ToString());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting value from Redis for key {Key}", key);
            return default;
        }
    }

    public async Task<List<T>> GetSessionValuesAsync<T>()
    {
        var results = new List<T>();

        try
        {
            var endpoints = _connectionMultiplexer.GetEndPoints();
            var server = _connectionMultiplexer.GetServer(endpoints.First());

            var db = _connectionMultiplexer.GetDatabase();

            foreach (var key in server.Keys(pattern: "user_session:*"))
            {
                var value = await db.StringGetAsync(key);

                if (!value.IsNullOrEmpty)
                {
                    try
                    {
                        var deserialized = JsonSerializer.Deserialize<T>(value!.ToString());
                        if (deserialized != null)
                        {
                            results.Add(deserialized);
                        }
                    }
                    catch (JsonException jsonEx)
                    {
                        _logger.LogWarning(jsonEx, "Failed to deserialize value for key {Key}", key);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching session keys from Redis");
        }

        return results;
    }
    
    public async Task<bool> RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var db = _connectionMultiplexer.GetDatabase();
            return await db.KeyDeleteAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing key {Key} from Redis", key);
            return false;
        }
    }

    public async Task<bool> KeyExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var db = _connectionMultiplexer.GetDatabase();
            return await db.KeyExistsAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if key {Key} exists in Redis", key);
            return false;
        }
    }

    public Task<bool> SetRefreshTokenAsync(Guid userId, string refreshToken, string? additionalPrefix,
        DateTimeOffset expiryTime,
        CancellationToken cancellationToken = default)
    {
        var key = $"{additionalPrefix}{RefreshTokenPrefix}{userId}";
        var expiry = expiryTime.DateTime - DateTime.UtcNow;
        return SetAsync(key, refreshToken, expiry, cancellationToken);
    }

    public Task<string?> GetRefreshTokenAsync(Guid userId, string? additionalPrefix,
        CancellationToken cancellationToken = default)
    {
        var key = $"{additionalPrefix}{RefreshTokenPrefix}{userId}";
        return GetAsync<string>(key, cancellationToken);
    }


    public async Task<bool> InvalidateUserSessionsAsync(Guid userId, string? additionalPrefix,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var db = _connectionMultiplexer.GetDatabase();
            var sessionKey = $"{UserSessionPrefix}{userId}";
            var refreshTokenKey = $"{additionalPrefix}{RefreshTokenPrefix}{userId}";

            var tasks = new Task<bool>[]
            {
                db.KeyDeleteAsync(sessionKey),
                db.KeyDeleteAsync(refreshTokenKey)
            };

            await Task.WhenAll(tasks);
            return tasks.All(t => t.Result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invalidating sessions for user {UserId}", userId);
            return false;
        }
    }

    public Task<bool> InvalidateRefreshTokenAsync(Guid userId, string? additionalPrefix,
        CancellationToken cancellationToken = default)
    {
        var key = $"{additionalPrefix}{RefreshTokenPrefix}{userId}";
        return RemoveAsync(key, cancellationToken);
    }
    
    public async Task<bool> MarkUserOnlineAsync(
        Guid userId,
        int minutes,
        CancellationToken cancellationToken = default)
    {
        var key = $"{OnlineUserPrefix}{userId}";
        return await SetAsync(key, "", TimeSpan.FromMinutes(minutes), cancellationToken); 
    }
    
    public async Task<bool> IsUserOnlineAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var key = $"{OnlineUserPrefix}{userId}";
        return await KeyExistsAsync(key, cancellationToken);
    }
    
    public async Task<bool> RemoveUserOnlineAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var key = $"{OnlineUserPrefix}{userId}";
        return await RemoveAsync(key, cancellationToken);
    }
    public async Task<HashSet<Guid>> GetOnlineUserIdsAsync(
        IEnumerable<Guid> userIds,
        CancellationToken cancellationToken = default)
    {
        var db = _connectionMultiplexer.GetDatabase();
        var idList = userIds.ToList();
    
        var tasks = idList.Select(uid => 
            db.KeyExistsAsync($"{OnlineUserPrefix}{uid}"));
    
        var results = await Task.WhenAll(tasks);
    
        return idList
            .Zip(results, (uid, exists) => (uid, exists))
            .Where(x => x.exists)
            .Select(x => x.uid)
            .ToHashSet();
    }
}
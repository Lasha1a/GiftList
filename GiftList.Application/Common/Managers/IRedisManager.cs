namespace GiftList.Application.Common.Managers;

public interface IRedisManager
{
    Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken cancellationToken = default);
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);
    Task<List<T>> GetSessionValuesAsync<T>();
    Task<bool> RemoveAsync(string key, CancellationToken cancellationToken = default);
    Task<bool> KeyExistsAsync(string key, CancellationToken cancellationToken = default);

    Task<bool> SetRefreshTokenAsync(Guid userId, string refreshToken, string? additionalPrefix,
        DateTimeOffset expiryTime,
        CancellationToken cancellationToken = default);
    Task<string?> GetRefreshTokenAsync(Guid userId, string? additionalPrefix,
        CancellationToken cancellationToken = default);

    Task<bool> InvalidateUserSessionsAsync(Guid userId,string? additionalPrefix, CancellationToken cancellationToken = default);

    Task<bool> InvalidateRefreshTokenAsync(Guid userId, string? additionalPrefix,
        CancellationToken cancellationToken = default);

    Task<bool> MarkUserOnlineAsync(
        Guid userId,
        int minutes,
        CancellationToken cancellationToken = default);

    Task<bool> IsUserOnlineAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<bool> RemoveUserOnlineAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<HashSet<Guid>> GetOnlineUserIdsAsync(
        IEnumerable<Guid> userIds,
        CancellationToken cancellationToken = default);
}
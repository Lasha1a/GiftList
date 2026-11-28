using GiftList.Application.Common.Abstractions.Services.Email;
using GiftList.Application.Common.Managers;

namespace GiftList.Infrastructure.Services.Email;

public sealed class EmailVerificationService(IRedisManager redisManager) : IEmailVerificationService
{
    private const string Prefix = "email_verify:";
    private static readonly TimeSpan Ttl = TimeSpan.FromHours(24);

    public async Task<string> GenerateTokenAsync(Guid vendorId, CancellationToken cancellationToken = default)
    {
        var token = Guid.NewGuid().ToString("N");
        await redisManager.SetAsync($"{Prefix}{token}", vendorId.ToString(), Ttl, cancellationToken);
        return token;
    }

    public async Task<Guid?> ConsumeTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        var value = await redisManager.GetAsync<string>($"{Prefix}{token}", cancellationToken);
        if (value is null || !Guid.TryParse(value, out var vendorId))
            return null;

        await redisManager.RemoveAsync($"{Prefix}{token}", cancellationToken);   // one-time
        return vendorId;
    }
}
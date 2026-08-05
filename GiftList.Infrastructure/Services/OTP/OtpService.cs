using System.Security.Cryptography;
using GiftList.Application.Common.Abstractions.Services.OTP;
using GiftList.Application.Common.Abstractions.Services.Sms;
using GiftList.Application.Common.Managers;
using Microsoft.Extensions.Logging;

namespace GiftList.Infrastructure.Services.OTP;

public sealed class OtpService(
    IRedisManager redisManager,
    ISmsSender smsSender,
    ILogger<OtpService> logger)
    : IOtpService
{
    private const string OtpPrefix = "otp:phone:";
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);

    public async Task SendAsync(string phone, CancellationToken cancellationToken = default)
    {
        var code = GenerateCode();
        var key = $"{OtpPrefix}{phone}";

        await redisManager.SetAsync(key, code, Ttl, cancellationToken);
        await smsSender.SendAsync(phone, $"Your GiftList verification code is {code}", cancellationToken);
    }

    public async Task<bool> VerifyAsync(string phone, string code, CancellationToken cancellationToken = default)
    {
        var key = $"{OtpPrefix}{phone}";
        var stored = await redisManager.GetAsync<string>(key, cancellationToken);

        if (stored is null || stored != code)
            return false;

        await redisManager.RemoveAsync(key, cancellationToken);   // one-time use
        return true;
    }

    private static string GenerateCode()
    {
        var number = RandomNumberGenerator.GetInt32(0, 1_000_000);
        return number.ToString("D6");   // always 6 digits, zero-padded
    }
}
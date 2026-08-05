using GiftList.Application.Common.Abstractions.Services.Sms;
using Microsoft.Extensions.Logging;

namespace GiftList.Infrastructure.Services.Sms;

// DEV STUB — logs the code instead of sending a real SMS.
// Swap for a real provider (Twilio / Georgian gateway) later; OTP logic stays unchanged.
public sealed class LoggingSmsSender(ILogger<LoggingSmsSender> logger) : ISmsSender
{
    public Task SendAsync(string phone, string message, CancellationToken cancellationToken = default)
    {
        logger.LogWarning("📱 [SMS STUB] To {Phone}: {Message}", phone, message);
        return Task.CompletedTask;
    }
}
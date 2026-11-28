using GiftList.Application.Common.Abstractions.Services.Email;
using Microsoft.Extensions.Logging;

namespace GiftList.Infrastructure.Services.Email;

public sealed class LoggingEmailSender(ILogger<LoggingEmailSender> logger) : IEmailService
{
    public Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        logger.LogWarning("📧 [EMAIL STUB] To {To} | Subject: {Subject}\n{Body}", to, subject, body);
        return Task.CompletedTask;
    }
}
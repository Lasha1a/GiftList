namespace GiftList.Application.Common.Abstractions.Services.OTP;

public interface IOtpService
{
    Task SendAsync(string phone, CancellationToken cancellationToken = default);
    Task<bool> VerifyAsync(string phone, string code, CancellationToken cancellationToken = default);
}
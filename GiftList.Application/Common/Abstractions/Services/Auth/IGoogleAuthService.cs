namespace GiftList.Application.Common.Abstractions.Services.Auth;

public interface IGoogleAuthService
{
    string BuildAuthorizationUrl(string state);
    Task<ExternalUserInfo?> ExchangeCodeAsync(string code, CancellationToken cancellationToken);
}
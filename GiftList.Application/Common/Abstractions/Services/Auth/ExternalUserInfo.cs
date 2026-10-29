namespace GiftList.Application.Common.Abstractions.Services.Auth;

public sealed record ExternalUserInfo(
    string ProviderId,
    string Email,
    string FirstName,
    string LastName,
    bool EmailVerified);
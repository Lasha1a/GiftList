namespace GiftList.Application.Features.Auth.Enums;

public sealed record LoginVendorResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset RefreshTokenValidTill);
namespace GiftList.Application.Features.Auth.Enums;

public sealed record RefreshStaffTokenResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset RefreshTokenValidTill);
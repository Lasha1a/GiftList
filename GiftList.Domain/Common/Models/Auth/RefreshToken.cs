namespace GiftList.Domain.Common.Models.Auth;

public sealed record RefreshToken(string Token, DateTimeOffset ValidTill);
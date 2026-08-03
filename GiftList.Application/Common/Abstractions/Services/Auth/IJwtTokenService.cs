using System.Security.Claims;
using GiftList.Application.Common.Abstractions.Users.Enums;
using GiftList.Domain.Common.Models.Auth;
using Microsoft.IdentityModel.Tokens;

namespace GiftList.Application.Common.Abstractions.Services.Auth;

public interface IJwtTokenService
{
    string GenerateToken(Guid id, string email, string role, IdentityType identityType);
    RefreshToken GenerateRefreshToken();
    ClaimsPrincipal? ValidateToken(string token, out SecurityToken? validatedToken);
}
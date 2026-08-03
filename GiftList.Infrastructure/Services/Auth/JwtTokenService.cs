using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Application.Common.Abstractions.Users.Enums;
using GiftList.Domain.Common.Models.Auth;
using GiftList.Domain.Common.Options;
using Microsoft.IdentityModel.Tokens;

namespace GiftList.Infrastructure.Services.Auth;

public class JwtTokenService(JwtOptions jwtOptions) : IJwtTokenService
{
    public string GenerateToken(Guid id, string email, string role, IdentityType identityType)
    {
        byte[] privateKeyBytes = Convert.FromBase64String(jwtOptions.PrivateKey);
        using RSA rsaPrivateKey = RSA.Create();
        rsaPrivateKey.ImportPkcs8PrivateKey(privateKeyBytes, out _);

        var creds = new SigningCredentials(
            new RsaSecurityKey(rsaPrivateKey),
            SecurityAlgorithms.RsaSha256)
        {
            CryptoProviderFactory = new CryptoProviderFactory { CacheSignatureProviders = false }
        };

        var expirationTime = DateTime.UtcNow.AddMinutes(jwtOptions.AccessTokenValidityInMinutes);

        var tokenClaims = new List<Claim>
        {
            new("Uid", id.ToString()),
            new(JwtRegisteredClaimNames.Sub, id.ToString()),
            new("Email", email),
            new("Role", role),
            new("identity_type", identityType.ToString()),
            new("exp", new DateTimeOffset(expirationTime).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
            new("expire_at", expirationTime.ToString("O"), ClaimValueTypes.DateTime)
        };

        var token = new JwtSecurityToken(
            issuer: jwtOptions.Issuer,
            audience: jwtOptions.Audience,
            claims: tokenClaims,
            expires: expirationTime,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public RefreshToken GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);

        return new(Convert.ToBase64String(randomNumber),
            DateTimeOffset.UtcNow.AddMinutes(jwtOptions.RefreshTokenValidityInMinutes));
    }

    public ClaimsPrincipal? ValidateToken(string token, out SecurityToken? validatedToken)
    {
        validatedToken = null;
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            byte[] publicKeyBytes = Convert.FromBase64String(jwtOptions.PublicKey);
            RSA rsaPublicKey = RSA.Create();
            rsaPublicKey.ImportSubjectPublicKeyInfo(publicKeyBytes, out _);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = false,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtOptions.Issuer,
                ValidAudience = jwtOptions.Audience,
                IssuerSigningKey = new RsaSecurityKey(rsaPublicKey),
                ClockSkew = TimeSpan.Zero
            };

            return tokenHandler.ValidateToken(token, validationParameters, out validatedToken);
        }
        catch (SecurityTokenException)
        {
            return null;
        }
    }
}
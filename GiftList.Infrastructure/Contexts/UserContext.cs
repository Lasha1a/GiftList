using System.Net;
using GiftList.Application.Common.Abstractions.Users;
using GiftList.Application.Common.Abstractions.Users.Enums;
using Microsoft.AspNetCore.Http;

namespace GiftList.Infrastructure.Contexts;

public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    public Guid Id => GetUserId();

    public IdentityType Type => GetIdentityType();

    public string? UserName => httpContextAccessor.HttpContext?.User.Identity?.Name;

    public string? Email => httpContextAccessor.HttpContext?.User.Claims
        .FirstOrDefault(c => c.Type == "Email")?.Value;

    public bool IsAuthenticated => httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;

    public string Role => GetRole();

    public string? IpAddress => GetUserIpAddress(httpContextAccessor.HttpContext);

    private string GetRole()
    {
        return httpContextAccessor.HttpContext?.User.Claims
            .FirstOrDefault(c => c.Type == "Role")?.Value ?? string.Empty;
    }

    private IdentityType GetIdentityType()
    {
        var claim = httpContextAccessor.HttpContext?.User.Claims
            .FirstOrDefault(c => string.Equals(c.Type, "identity_type", StringComparison.OrdinalIgnoreCase));

        if (claim is not null && Enum.TryParse<IdentityType>(claim.Value, ignoreCase: true, out var type))
            return type;

        return IdentityType.None;
    }

    private static string GetUserIpAddress(HttpContext? context)
    {
        if (context == null)
            return "Unknown";

        var request = context.Request;

        var forwardedFor = request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            var firstIp = forwardedFor.Split(',')[0].Trim();
            if (IsValidIpAddress(firstIp))
                return firstIp;
        }

        var realIp = request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(realIp) && IsValidIpAddress(realIp))
            return realIp;

        var cfConnectingIp = request.Headers["CF-Connecting-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(cfConnectingIp) && IsValidIpAddress(cfConnectingIp))
            return cfConnectingIp;

        var clientIp = request.Headers["X-Client-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(clientIp) && IsValidIpAddress(clientIp))
            return clientIp;

        var forwarded = request.Headers["Forwarded"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwarded))
        {
            var forMatch = System.Text.RegularExpressions.Regex.Match(
                forwarded, @"for=([^;,\s]+)");
            if (forMatch.Success)
            {
                var forValue = forMatch.Groups[1].Value.Trim('"', '[', ']');
                if (IsValidIpAddress(forValue))
                    return forValue;
            }
        }

        var remoteIp = context.Connection.RemoteIpAddress;
        if (remoteIp != null)
        {
            if (remoteIp.ToString() == "::1")
                return "127.0.0.1";

            if (remoteIp.IsIPv4MappedToIPv6)
                return remoteIp.MapToIPv4().ToString();

            return remoteIp.ToString();
        }

        return "Unknown";
    }

    private static bool IsValidIpAddress(string ipString)
    {
        if (string.IsNullOrWhiteSpace(ipString))
            return false;

        var cleanIp = ipString.Split(':')[0];
        return IPAddress.TryParse(cleanIp, out _);
    }

    private Guid GetUserId()
    {
        var userIdClaim = httpContextAccessor.HttpContext?.User.Claims
            .FirstOrDefault(c =>
                string.Equals(c.Type, "Uid", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c.Type, "sub", StringComparison.OrdinalIgnoreCase) ||
                c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

        if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
            return userId;

        return Guid.Empty;
    }
}
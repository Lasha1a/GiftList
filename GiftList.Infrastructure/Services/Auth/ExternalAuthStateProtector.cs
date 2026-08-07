using System.Text.Json;
using GiftList.Application.Common.Abstractions.Services.Auth;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Logging;

namespace GiftList.Infrastructure.Services.Auth;

public sealed class ExternalAuthStateProtector : IExternalAuthStateProtector
{
    private const string Purpose = "ExternalAuth.State";
    private readonly IDataProtector _protector;
    private readonly ILogger<ExternalAuthStateProtector> _logger;

    public ExternalAuthStateProtector(
        IDataProtectionProvider dataProtectionProvider,
        ILogger<ExternalAuthStateProtector> logger)
    {
        _protector = dataProtectionProvider.CreateProtector(Purpose);
        _logger = logger;
    }

    public string Protect(ExternalAuthState state)
    {
        var json = JsonSerializer.Serialize(state);
        return _protector.Protect(json);
    }

    public ExternalAuthState? Unprotect(string protectedState)
    {
        try
        {
            var json = _protector.Unprotect(protectedState);
            return JsonSerializer.Deserialize<ExternalAuthState>(json);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to unprotect external auth state — possible tampering or expiry");
            return null;
        }
    }
}
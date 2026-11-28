using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Domain.Common.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GiftList.Infrastructure.Services.Auth;

public sealed class GoogleAuthService : IGoogleAuthService
{
    private const string AuthEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";
    private const string TokenEndpoint = "https://oauth2.googleapis.com/token";
    private const string UserInfoEndpoint = "https://www.googleapis.com/oauth2/v3/userinfo";
    private const string Scope = "openid email profile";

    private readonly OAuthProviderOptions _options;
    private readonly HttpClient _httpClient;
    private readonly ILogger<GoogleAuthService> _logger;

    public GoogleAuthService(
        IOptions<ExternalAuthOptions> options,
        IHttpClientFactory httpClientFactory,
        ILogger<GoogleAuthService> logger)
    {
        _options = options.Value.Google;
        _httpClient = httpClientFactory.CreateClient("Google");
        _logger = logger;
    }

    public string BuildAuthorizationUrl(string state)
    {
        var query = System.Web.HttpUtility.ParseQueryString(string.Empty);
        query["client_id"] = _options.ClientId;
        query["redirect_uri"] = _options.RedirectUri;
        query["response_type"] = "code";
        query["scope"] = Scope;
        query["state"] = state;
        query["access_type"] = "offline";
        query["prompt"] = "consent";

        return $"{AuthEndpoint}?{query}";
    }

    public async Task<ExternalUserInfo?> ExchangeCodeAsync(string code, CancellationToken cancellationToken)
    {
        var tokenRequest = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["code"] = code,
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
            ["redirect_uri"] = _options.RedirectUri,
            ["grant_type"] = "authorization_code"
        });

        var tokenResponse = await _httpClient.PostAsync(TokenEndpoint, tokenRequest, cancellationToken);
        if (!tokenResponse.IsSuccessStatusCode)
        {
            _logger.LogWarning("Google token exchange failed: {StatusCode}", tokenResponse.StatusCode);
            return null;
        }

        var tokenResult = await tokenResponse.Content.ReadFromJsonAsync<GoogleTokenResponse>(cancellationToken: cancellationToken);
        if (tokenResult?.AccessToken is null)
            return null;

        var userRequest = new HttpRequestMessage(HttpMethod.Get, UserInfoEndpoint);
        userRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenResult.AccessToken);

        var userResponse = await _httpClient.SendAsync(userRequest, cancellationToken);
        if (!userResponse.IsSuccessStatusCode)
            return null;

        var userResult = await userResponse.Content.ReadFromJsonAsync<GoogleUserInfoResponse>(cancellationToken: cancellationToken);
        if (userResult?.Sub is null || userResult.Email is null)
            return null;

        return new ExternalUserInfo(
            userResult.Sub, userResult.Email,
            userResult.GivenName ?? string.Empty,
            userResult.FamilyName ?? string.Empty,
            userResult.EmailVerified == true);
    }

    private sealed record GoogleTokenResponse(
        [property: JsonPropertyName("access_token")] string? AccessToken);

    private sealed record GoogleUserInfoResponse(
        [property: JsonPropertyName("sub")] string? Sub,
        [property: JsonPropertyName("email")] string? Email,
        [property: JsonPropertyName("email_verified")] bool? EmailVerified,
        [property: JsonPropertyName("given_name")] string? GivenName,
        [property: JsonPropertyName("family_name")] string? FamilyName);
}
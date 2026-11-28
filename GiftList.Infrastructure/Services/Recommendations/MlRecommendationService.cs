using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using GiftList.Application.Common.Abstractions.Services.Recommendations;
using GiftList.Domain.Common.Models;
using GiftList.Domain.Common.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GiftList.Infrastructure.Services.Recommendations;

/// <summary>
/// Calls the ML service (X-API-Key is added by the typed HttpClient registration).
/// A 503 is retried once after its Retry-After, as the ML API reference asks.
/// </summary>
public sealed class MlRecommendationService(
    HttpClient httpClient,
    IOptions<MlServiceOptions> options,
    ILogger<MlRecommendationService> logger)
    : IRecommendationService
{
    private const string UnavailableMessage = "Gift recommendations are temporarily unavailable. Please try again shortly.";
    private const string ServiceUnavailable = "ServiceUnavailable";

    private static readonly TimeSpan DefaultRetryDelay = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan MaxRetryDelay = TimeSpan.FromSeconds(10);

    // The ML API speaks snake_case JSON
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public Task<Result<IReadOnlyList<InterestTag>>> GetInterestTagsAsync(CancellationToken cancellationToken)
        => SendAsync<IReadOnlyList<InterestTag>>(HttpMethod.Get, "interest-tags", null, cancellationToken);

    public async Task<Result<RecommendationResult>> GetGuidedAsync(
        GuidedRecommendationCriteria criteria,
        CancellationToken cancellationToken)
        => Normalize(await SendAsync<RecommendationResult>(HttpMethod.Post, "recommend/guided", criteria, cancellationToken));

    public async Task<Result<RecommendationResult>> GetSimilarAsync(
        int productId,
        SimilarProductsCriteria criteria,
        CancellationToken cancellationToken)
        => Normalize(await SendAsync<RecommendationResult>(
            HttpMethod.Post, $"products/{productId}/similar", criteria, cancellationToken));

    public async Task<Result<RecommendationResult>> GetFromTextAsync(
        string query,
        decimal? budget,
        CancellationToken cancellationToken)
        => Normalize(await SendAsync<RecommendationResult>(
            HttpMethod.Post, "recommend", new { Query = query, Budget = budget }, cancellationToken));

    public async Task<Result<RecommendationResult>> GetFromChatAsync(
        string message,
        IReadOnlyList<ChatTurn> history,
        IReadOnlyList<string> excludeStores,
        CancellationToken cancellationToken)
        => Normalize(await SendAsync<RecommendationResult>(
            HttpMethod.Post,
            "chat",
            new { Message = message, History = history, ExcludeStores = excludeStores },
            cancellationToken));

    private async Task<Result<T>> SendAsync<T>(
        HttpMethod method,
        string path,
        object? body,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(options.Value.BaseUrl) || string.IsNullOrWhiteSpace(options.Value.ApiKey))
        {
            logger.LogError("ML service is not configured — set MlService:BaseUrl and MlService:ApiKey");
            return Result.Failure<T>(UnavailableMessage, ServiceUnavailable);
        }

        for (var attempt = 1; ; attempt++)
        {
            HttpResponseMessage response;
            try
            {
                using var request = new HttpRequestMessage(method, path);
                if (body is not null)
                    request.Content = JsonContent.Create(body, body.GetType(), options: JsonOptions);

                response = await httpClient.SendAsync(request, cancellationToken);
            }
            catch (Exception ex) when ((ex is HttpRequestException || ex is TaskCanceledException)
                                       && !cancellationToken.IsCancellationRequested)
            {
                // TaskCanceledException here means our HttpClient timeout fired, not the caller cancelling
                logger.LogError(ex, "ML service call {Method} /{Path} failed or timed out", method, path);
                return Result.Failure<T>(UnavailableMessage, ServiceUnavailable);
            }

            using (response)
            {
                if (response.IsSuccessStatusCode)
                    return await ReadBodyAsync<T>(response, path, cancellationToken);

                if (response.StatusCode == HttpStatusCode.ServiceUnavailable && attempt == 1)
                {
                    var delay = GetRetryDelay(response);
                    logger.LogWarning("ML service returned 503 for /{Path}; retrying once in {Delay}s",
                        path, delay.TotalSeconds);
                    await Task.Delay(delay, cancellationToken);
                    continue;
                }

                return await MapErrorAsync<T>(response, path, cancellationToken);
            }
        }
    }

    private async Task<Result<T>> ReadBodyAsync<T>(
        HttpResponseMessage response,
        string path,
        CancellationToken cancellationToken)
    {
        try
        {
            var value = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
            if (value is not null)
                return Result.Success(value);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "ML service returned an unreadable body for /{Path}", path);
            return Result.Failure<T>(UnavailableMessage, ServiceUnavailable);
        }

        logger.LogError("ML service returned an empty body for /{Path}", path);
        return Result.Failure<T>(UnavailableMessage, ServiceUnavailable);
    }

    private async Task<Result<T>> MapErrorAsync<T>(
        HttpResponseMessage response,
        string path,
        CancellationToken cancellationToken)
    {
        var detail = await ReadDetailAsync(response, cancellationToken);

        switch (response.StatusCode)
        {
            case HttpStatusCode.NotFound:
                return Result.Failure<T>("Product not found.", "NotFound");

            case HttpStatusCode.BadRequest:
            case HttpStatusCode.UnprocessableEntity:
                // Input the ML side rejected (e.g. an unknown age_bracket) — the caller can fix it
                return Result.Failure<T>(detail ?? "Invalid recommendation request.", "BadRequest");

            case HttpStatusCode.Unauthorized:
            case HttpStatusCode.Forbidden:
                // Our API key is wrong or missing — a config problem, not the caller's fault
                logger.LogError("ML service rejected our API key ({Status}) for /{Path}",
                    (int)response.StatusCode, path);
                return Result.Failure<T>(UnavailableMessage, ServiceUnavailable);

            default:
                logger.LogError("ML service returned {Status} for /{Path}: {Detail}",
                    (int)response.StatusCode, path, detail);
                return Result.Failure<T>(UnavailableMessage, ServiceUnavailable);
        }
    }

    // FastAPI errors: {"detail": "text"} or {"detail": [{"loc": [...], "msg": "..."}]}
    private static async Task<string?> ReadDetailAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(content))
                return null;

            using var document = JsonDocument.Parse(content);
            if (document.RootElement.ValueKind != JsonValueKind.Object
                || !document.RootElement.TryGetProperty("detail", out var detail))
                return null;

            if (detail.ValueKind == JsonValueKind.String)
                return detail.GetString();

            if (detail.ValueKind != JsonValueKind.Array)
                return null;

            var messages = detail.EnumerateArray()
                .Where(e => e.ValueKind == JsonValueKind.Object && e.TryGetProperty("msg", out _))
                .Select(e =>
                {
                    var msg = e.GetProperty("msg").GetString();
                    var field = e.TryGetProperty("loc", out var loc) && loc.ValueKind == JsonValueKind.Array
                        ? loc.EnumerateArray().LastOrDefault().ToString()
                        : null;
                    return string.IsNullOrEmpty(field) ? msg : $"{field}: {msg}";
                })
                .Where(m => !string.IsNullOrEmpty(m))
                .ToList();

            return messages.Count > 0 ? string.Join("; ", messages) : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static TimeSpan GetRetryDelay(HttpResponseMessage response)
    {
        var retryAfter = response.Headers.RetryAfter;
        var delay = retryAfter?.Delta
                    ?? (retryAfter?.Date is { } date ? date - DateTimeOffset.UtcNow : DefaultRetryDelay);

        if (delay < TimeSpan.Zero)
            delay = TimeSpan.Zero;

        return delay > MaxRetryDelay ? MaxRetryDelay : delay;
    }

    // /chat has no "categories"; never hand nulls to the frontend
    private static Result<RecommendationResult> Normalize(Result<RecommendationResult> result)
        => result.IsSuccess
            ? Result.Success(new RecommendationResult(
                result.Value!.Categories ?? [],
                result.Value.Products ?? []))
            : result;
}

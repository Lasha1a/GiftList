using GiftList.Domain.Common.Models;

namespace GiftList.Application.Common.Abstractions.Services.Recommendations;

/// <summary>
/// Client for the ML recommendation service. Failures come back as Result errors
/// ("BadRequest", "NotFound", "ServiceUnavailable"), never as exceptions.
/// </summary>
public interface IRecommendationService
{
    Task<Result<IReadOnlyList<InterestTag>>> GetInterestTagsAsync(CancellationToken cancellationToken);

    Task<Result<RecommendationResult>> GetGuidedAsync(
        GuidedRecommendationCriteria criteria,
        CancellationToken cancellationToken);

    Task<Result<RecommendationResult>> GetSimilarAsync(
        int productId,
        SimilarProductsCriteria criteria,
        CancellationToken cancellationToken);

    Task<Result<RecommendationResult>> GetFromTextAsync(
        string query,
        decimal? budget,
        CancellationToken cancellationToken);

    Task<Result<RecommendationResult>> GetFromChatAsync(
        string message,
        IReadOnlyList<ChatTurn> history,
        IReadOnlyList<string> excludeStores,
        CancellationToken cancellationToken);
}

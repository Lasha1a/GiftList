namespace GiftList.Application.Common.Abstractions.Services.Recommendations;

// Product shape returned by every ML recommendation endpoint
public sealed record RecommendedProduct(
    int Id,
    string StoreName,
    string? ExternalId,
    string Name,
    string? Description,
    string? Category,
    decimal? Price,
    string? Currency,
    string? ImageUrl,
    string? SourceUrl,
    bool InStock);

public sealed record RecommendationResult(
    IReadOnlyList<string> Categories,
    IReadOnlyList<RecommendedProduct> Products);

public sealed record InterestTag(string Id, string Label);

public sealed record ChatTurn(string Role, string Content);

public sealed record GuidedRecommendationCriteria(
    string? Occasion,
    string? Relationship,
    string? Gender,
    string? AgeBracket,
    IReadOnlyList<string> InterestTags,
    string? InterestsText,
    decimal? BudgetMin,
    decimal? BudgetMax,
    IReadOnlyList<int> ExcludeProductIds,
    IReadOnlyList<string> ExcludeStores);

public sealed record SimilarProductsCriteria(
    string? Gender,
    string? AgeBracket,
    decimal? BudgetMin,
    decimal? BudgetMax,
    IReadOnlyList<int> ExcludeProductIds,
    IReadOnlyList<string> ExcludeStores);

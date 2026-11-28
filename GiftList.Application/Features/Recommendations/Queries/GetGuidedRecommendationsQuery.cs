using GiftList.Application.Common.Abstractions.Services.Recommendations;

namespace GiftList.Application.Features.Recommendations.Queries;

// age_bracket values are validated by the ML service (single source of truth), not duplicated here
public sealed record GetGuidedRecommendationsQuery(
    string? Occasion,
    string? Relationship,
    string? Gender,
    string? AgeBracket,
    List<string>? InterestTags,
    string? InterestsText,
    decimal? BudgetMin,
    decimal? BudgetMax,
    List<int>? ExcludeProductIds,
    List<string>? ExcludeStores)
    : IRequest<RecommendationResult>;

public sealed class GetGuidedRecommendationsQueryValidator : AbstractValidator<GetGuidedRecommendationsQuery>
{
    public GetGuidedRecommendationsQueryValidator()
    {
        RuleFor(x => x.Occasion).MaximumLength(100);
        RuleFor(x => x.Relationship).MaximumLength(100);
        RuleFor(x => x.Gender).MaximumLength(20);
        RuleFor(x => x.AgeBracket).MaximumLength(20);
        RuleFor(x => x.InterestsText).MaximumLength(500);
        RuleFor(x => x.InterestTags).Must(t => t is null || t.Count <= 30)
            .WithMessage("At most 30 interest tags.");
        RuleFor(x => x.BudgetMin).GreaterThanOrEqualTo(0).When(x => x.BudgetMin is not null);
        RuleFor(x => x.BudgetMax).GreaterThanOrEqualTo(0).When(x => x.BudgetMax is not null);
        RuleFor(x => x)
            .Must(x => x.BudgetMin is null || x.BudgetMax is null || x.BudgetMin <= x.BudgetMax)
            .WithName("BudgetMin")
            .WithMessage("BudgetMin must not be greater than BudgetMax.");
        RuleFor(x => x.ExcludeProductIds).Must(ids => ids is null || ids.Count <= 500)
            .WithMessage("At most 500 excluded products.");
        RuleFor(x => x.ExcludeStores).Must(s => s is null || s.Count <= 50)
            .WithMessage("At most 50 excluded stores.");
    }
}

public sealed class GetGuidedRecommendationsQueryHandler(
    IRecommendationService recommendationService)
    : IRequestHandler<GetGuidedRecommendationsQuery, RecommendationResult>
{
    public async ValueTask<Result<RecommendationResult>> Handle(
        GetGuidedRecommendationsQuery query,
        CancellationToken cancellationToken)
        => await recommendationService.GetGuidedAsync(
            new GuidedRecommendationCriteria(
                query.Occasion,
                query.Relationship,
                query.Gender,
                query.AgeBracket,
                query.InterestTags ?? [],
                query.InterestsText,
                query.BudgetMin,
                query.BudgetMax,
                query.ExcludeProductIds ?? [],
                query.ExcludeStores ?? []),
            cancellationToken);
}

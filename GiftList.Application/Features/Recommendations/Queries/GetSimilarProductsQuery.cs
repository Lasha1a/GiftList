using GiftList.Application.Common.Abstractions.Services.Recommendations;

namespace GiftList.Application.Features.Recommendations.Queries;

// ProductId comes from the route; every body field is optional
public sealed record GetSimilarProductsQuery(
    int ProductId = 0,
    string? Gender = null,
    string? AgeBracket = null,
    decimal? BudgetMin = null,
    decimal? BudgetMax = null,
    List<int>? ExcludeProductIds = null,
    List<string>? ExcludeStores = null)
    : IRequest<RecommendationResult>;

public sealed class GetSimilarProductsQueryValidator : AbstractValidator<GetSimilarProductsQuery>
{
    public GetSimilarProductsQueryValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.Gender).MaximumLength(20);
        RuleFor(x => x.AgeBracket).MaximumLength(20);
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

public sealed class GetSimilarProductsQueryHandler(
    IRecommendationService recommendationService)
    : IRequestHandler<GetSimilarProductsQuery, RecommendationResult>
{
    public async ValueTask<Result<RecommendationResult>> Handle(
        GetSimilarProductsQuery query,
        CancellationToken cancellationToken)
        => await recommendationService.GetSimilarAsync(
            query.ProductId,
            new SimilarProductsCriteria(
                query.Gender,
                query.AgeBracket,
                query.BudgetMin,
                query.BudgetMax,
                query.ExcludeProductIds ?? [],
                query.ExcludeStores ?? []),
            cancellationToken);
}

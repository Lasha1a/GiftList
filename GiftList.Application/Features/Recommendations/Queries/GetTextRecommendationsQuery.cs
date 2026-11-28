using GiftList.Application.Common.Abstractions.Services.Recommendations;

namespace GiftList.Application.Features.Recommendations.Queries;

// One free-text request in English or Georgian, e.g. "Birthday gift for my dad, he loves fishing"
public sealed record GetTextRecommendationsQuery(string Query, decimal? Budget)
    : IRequest<RecommendationResult>;

public sealed class GetTextRecommendationsQueryValidator : AbstractValidator<GetTextRecommendationsQuery>
{
    public GetTextRecommendationsQueryValidator()
    {
        RuleFor(x => x.Query).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Budget).GreaterThan(0).When(x => x.Budget is not null);
    }
}

public sealed class GetTextRecommendationsQueryHandler(
    IRecommendationService recommendationService)
    : IRequestHandler<GetTextRecommendationsQuery, RecommendationResult>
{
    public async ValueTask<Result<RecommendationResult>> Handle(
        GetTextRecommendationsQuery query,
        CancellationToken cancellationToken)
        => await recommendationService.GetFromTextAsync(query.Query.Trim(), query.Budget, cancellationToken);
}

using GiftList.Application.Common.Abstractions.Services.Recommendations;

namespace GiftList.Application.Features.Recommendations.Queries;

public sealed record GetInterestTagsQuery : IRequest<IReadOnlyList<InterestTag>>;

public sealed class GetInterestTagsQueryHandler(
    IRecommendationService recommendationService)
    : IRequestHandler<GetInterestTagsQuery, IReadOnlyList<InterestTag>>
{
    public async ValueTask<Result<IReadOnlyList<InterestTag>>> Handle(
        GetInterestTagsQuery query,
        CancellationToken cancellationToken)
        => await recommendationService.GetInterestTagsAsync(cancellationToken);
}

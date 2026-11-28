using GiftList.Application.Common.Abstractions.Services.Recommendations;

namespace GiftList.Application.Features.Recommendations.Queries;

// Stateless chat: the client sends the whole conversation (oldest first) on every call
public sealed record GetChatRecommendationsQuery(
    string Message,
    List<ChatTurn>? History,
    List<string>? ExcludeStores)
    : IRequest<RecommendationResult>;

public sealed class GetChatRecommendationsQueryValidator : AbstractValidator<GetChatRecommendationsQuery>
{
    private static readonly string[] AllowedRoles = ["user", "assistant"];

    public GetChatRecommendationsQueryValidator()
    {
        RuleFor(x => x.Message).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.History).Must(h => h is null || h.Count <= 30)
            .WithMessage("History can have at most 30 turns.");
        RuleForEach(x => x.History).ChildRules(turn =>
        {
            turn.RuleFor(t => t.Role).Must(r => AllowedRoles.Contains(r))
                .WithMessage("Role must be 'user' or 'assistant'.");
            turn.RuleFor(t => t.Content).NotEmpty().MaximumLength(2000);
        });
        RuleFor(x => x.ExcludeStores).Must(s => s is null || s.Count <= 50)
            .WithMessage("At most 50 excluded stores.");
    }
}

public sealed class GetChatRecommendationsQueryHandler(
    IRecommendationService recommendationService)
    : IRequestHandler<GetChatRecommendationsQuery, RecommendationResult>
{
    public async ValueTask<Result<RecommendationResult>> Handle(
        GetChatRecommendationsQuery query,
        CancellationToken cancellationToken)
        => await recommendationService.GetFromChatAsync(
            query.Message.Trim(),
            query.History ?? [],
            query.ExcludeStores ?? [],
            cancellationToken);
}

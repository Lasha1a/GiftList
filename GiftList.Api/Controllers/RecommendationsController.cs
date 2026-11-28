using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.Recommendations.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GiftList.Api.Controllers;

// Proxy to the ML recommendation service; the ML API key never leaves the backend.
// Logged-in only: ranked calls share a small daily LLM quota.
[Authorize]
[Route("api/recommendations")]
public sealed class RecommendationsController(IMediator mediator) : BaseController(mediator)
{
    [AllowAnonymous]
    [HttpGet("interest-tags")]
    public async Task<IResult> GetInterestTags(CancellationToken ct)
        => await SendAsync(new GetInterestTagsQuery(), ct);

    [HttpPost("guided")]
    public async Task<IResult> Guided([FromBody] GetGuidedRecommendationsQuery query, CancellationToken ct)
        => await SendAsync(query, ct);

    [HttpPost("similar/{productId:int}")]
    public async Task<IResult> Similar(
        int productId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] GetSimilarProductsQuery? query,
        CancellationToken ct)
        => await SendAsync((query ?? new GetSimilarProductsQuery()) with { ProductId = productId }, ct);

    [HttpPost("text")]
    public async Task<IResult> FromText([FromBody] GetTextRecommendationsQuery query, CancellationToken ct)
        => await SendAsync(query, ct);

    [HttpPost("chat")]
    public async Task<IResult> Chat([FromBody] GetChatRecommendationsQuery query, CancellationToken ct)
        => await SendAsync(query, ct);
}

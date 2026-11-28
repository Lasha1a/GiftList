using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.PromoCodes.Commands;
using GiftList.Application.Features.PromoCodes.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Route("api/promocodes")]
public sealed class PromoCodesController(IMediator mediator) : BaseController(mediator)
{
    [Authorize]
    [HttpPost]
    public async Task<IResult> Create([FromBody] CreatePromoCodeCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [Authorize]
    [HttpGet("mine")]
    public async Task<IResult> GetMine(CancellationToken ct)
        => await SendAsync(new GetMyPromoCodesQuery(), ct);

    [Authorize]
    [HttpPost("{promoCodeId:guid}/deactivate")]
    public async Task<IResult> Deactivate(Guid promoCodeId, CancellationToken ct)
        => await SendAsync(new DeactivatePromoCodeCommand(promoCodeId), ct);

    [AllowAnonymous]
    [HttpGet("validate")]
    public async Task<IResult> Validate([FromQuery] ValidatePromoCodeQuery query, CancellationToken ct)
        => await SendAsync(query, ct);
}
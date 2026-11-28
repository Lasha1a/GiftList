using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.GiftItems.Commands;
using GiftList.Application.Features.GiftItems.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Route("api/giftitems")]
public sealed class GiftItemsController(IMediator mediator) : BaseController(mediator)
{
    [Authorize]
    [HttpPost]
    public async Task<IResult> Add([FromBody] AddGiftItemCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [AllowAnonymous]
    [HttpGet("giftlist/{giftListId:guid}")]
    public async Task<IResult> GetByGiftList(Guid giftListId, CancellationToken ct)
        => await SendAsync(new GetGiftListItemsQuery(giftListId), ct);

    [Authorize]
    [HttpPut("{giftItemId:guid}")]
    public async Task<IResult> Update(Guid giftItemId, [FromBody] UpdateGiftItemCommand command, CancellationToken ct)
        => await SendAsync(command with { GiftItemId = giftItemId }, ct);

    [Authorize]
    [HttpDelete("{giftItemId:guid}")]
    public async Task<IResult> Remove(Guid giftItemId, CancellationToken ct)
        => await SendAsync(new RemoveGiftItemCommand(giftItemId), ct);
    
    [AllowAnonymous]
    [HttpGet("{giftItemId:guid}")]
    public async Task<IResult> GetById(Guid giftItemId, CancellationToken ct)
        => await SendAsync(new GetGiftItemByIdQuery(giftItemId), ct);
}
using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.GiftLists.Commands;
using GiftList.Application.Features.GiftLists.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Route("api/giftlists")]
public sealed class GiftListsController(IMediator mediator) : BaseController(mediator)
{
    [Authorize]
    [HttpPost]
    public async Task<IResult> Create([FromBody] CreateGiftListCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [Authorize]
    [HttpGet("mine")]
    public async Task<IResult> GetMine(CancellationToken ct)
        => await SendAsync(new GetMyGiftListsQuery(), ct);

    [AllowAnonymous]
    [HttpGet("{giftListId:guid}")]
    public async Task<IResult> GetById(Guid giftListId, CancellationToken ct)
        => await SendAsync(new GetGiftListByIdQuery(giftListId), ct);

    [Authorize]
    [HttpPut("{giftListId:guid}")]
    public async Task<IResult> Update(Guid giftListId, [FromBody] UpdateGiftListCommand command, CancellationToken ct)
        => await SendAsync(command with { GiftListId = giftListId }, ct);

    [Authorize]
    [HttpPost("{giftListId:guid}/archive")]
    public async Task<IResult> Archive(Guid giftListId, CancellationToken ct)
        => await SendAsync(new ArchiveGiftListCommand(giftListId), ct);
}
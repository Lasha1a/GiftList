using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.Groups.Commands;
using GiftList.Application.Features.Groups.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Authorize]
[Route("api/groups")]
public sealed class GroupsController(IMediator mediator) : BaseController(mediator)
{
    [HttpPost]
    public async Task<IResult> Create([FromBody] CreateGroupCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [HttpPost("join")]
    public async Task<IResult> Join([FromBody] JoinGroupCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [HttpPost("share-list")]
    public async Task<IResult> ShareList([FromBody] ShareListToGroupCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [HttpGet("mine")]
    public async Task<IResult> GetMine(CancellationToken ct)
        => await SendAsync(new GetMyGroupsQuery(), ct);

    [HttpGet("{groupId:guid}")]
    public async Task<IResult> GetById(Guid groupId, CancellationToken ct)
        => await SendAsync(new GetGroupByIdQuery(groupId), ct);

    [HttpPost("{groupId:guid}/leave")]
    public async Task<IResult> Leave(Guid groupId, CancellationToken ct)
        => await SendAsync(new LeaveGroupCommand(groupId), ct);
}
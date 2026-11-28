using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.Friendships.Commands;
using GiftList.Application.Features.Friendships.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Authorize]
[Route("api/friends")]
public sealed class FriendsController(IMediator mediator) : BaseController(mediator)
{
    [HttpPost("request")]
    public async Task<IResult> SendRequest([FromBody] SendFriendRequestCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [HttpPost("respond")]
    public async Task<IResult> Respond([FromBody] RespondToFriendRequestCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [HttpGet]
    public async Task<IResult> GetFriends(CancellationToken ct)
        => await SendAsync(new GetMyFriendsQuery(), ct);

    [HttpGet("requests")]
    public async Task<IResult> GetPending(CancellationToken ct)
        => await SendAsync(new GetPendingRequestsQuery(), ct);

    [HttpDelete("{friendUserId:guid}")]
    public async Task<IResult> Remove(Guid friendUserId, CancellationToken ct)
        => await SendAsync(new RemoveFriendCommand(friendUserId), ct);
    
    [HttpGet("search")]
    public async Task<IResult> Search([FromQuery] SearchUsersQuery query, CancellationToken ct)
        => await SendAsync(query, ct);
}
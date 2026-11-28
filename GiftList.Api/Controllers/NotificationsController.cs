using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.Notifications.Commands;
using GiftList.Application.Features.Notifications.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Authorize]
[Route("api/notifications")]
public sealed class NotificationsController(IMediator mediator) : BaseController(mediator)
{
    [HttpGet]
    public async Task<IResult> GetMine([FromQuery] GetMyNotificationsQuery query, CancellationToken ct)
        => await SendAsync(query, ct);

    [HttpGet("unread-count")]
    public async Task<IResult> UnreadCount(CancellationToken ct)
        => await SendAsync(new GetUnreadCountQuery(), ct);

    [HttpPost("{notificationId:guid}/read")]
    public async Task<IResult> MarkRead(Guid notificationId, CancellationToken ct)
        => await SendAsync(new MarkNotificationReadCommand(notificationId), ct);

    [HttpPost("read-all")]
    public async Task<IResult> MarkAllRead(CancellationToken ct)
        => await SendAsync(new MarkAllNotificationsReadCommand(), ct);
}
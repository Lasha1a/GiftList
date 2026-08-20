using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.Reservations.Commands;
using GiftList.Application.Features.Reservations.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Route("api/reservations")]
public sealed class ReservationsController(IMediator mediator) : BaseController(mediator)
{
    [Authorize]
    [HttpPost("user")]
    public async Task<IResult> ReserveAsUser([FromBody] ReserveAsUserCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [AllowAnonymous]
    [HttpPost("guest/request-otp")]
    public async Task<IResult> RequestGuestOtp([FromBody] RequestGuestOtpCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [AllowAnonymous]
    [HttpPost("guest/reserve")]
    public async Task<IResult> ReserveAsGuest([FromBody] ReserveAsGuestCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [Authorize]
    [HttpPost("{reservationId:guid}/purchased")]
    public async Task<IResult> MarkPurchased(Guid reservationId, CancellationToken ct)
        => await SendAsync(new MarkReservationPurchasedCommand(reservationId), ct);

    [Authorize]
    [HttpPost("{reservationId:guid}/cancel")]
    public async Task<IResult> Cancel(Guid reservationId, CancellationToken ct)
        => await SendAsync(new CancelReservationCommand(reservationId), ct);

    [Authorize]
    [HttpGet("giftlist/{giftListId:guid}")]
    public async Task<IResult> GetByGiftList(Guid giftListId, CancellationToken ct)
        => await SendAsync(new GetReservationsByGiftListQuery(giftListId), ct);
}
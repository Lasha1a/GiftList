using GiftList.Domain.Entities.ContextDb.Reservations;
using GiftList.Domain.Entities.ContextDb.Reservations.Enums;

namespace GiftList.Application.Features.Reservations.Commands;

public sealed record CancelReservationCommand(Guid ReservationId) : IRequest<Unit>;

public sealed class CancelReservationCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<CancelReservationCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        CancelReservationCommand command,
        CancellationToken cancellationToken)
    {
        var reservation = await unitOfWork.Repository<Reservation>()
            .GetQueryable()
            .FirstOrDefaultAsync(r => r.Id == command.ReservationId, cancellationToken);

        if (reservation is null)
            return Result.Failure<Unit>("Reservation not found.", "NotFound");

        if (userContext.Type != IdentityType.User || reservation.UserId != userContext.Id)
            return Result.Failure<Unit>("You can only cancel your own reservations.", "Forbidden");

        if (reservation.Status != ReservationStatus.Reserved)
            return Result.Failure<Unit>("Only active reservations can be cancelled.", "Conflict");

        var actor = userContext.Type == IdentityType.User
            ? userContext.Id.ToString()
            : "system";

        reservation.Cancel(actor, userContext.IpAddress);

        var giftItem = await unitOfWork.Repository<GiftItem>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == reservation.GiftItemId, cancellationToken);

        if (giftItem is not null)
        {
            giftItem.MarkAvailable(actor, userContext.IpAddress);
            await unitOfWork.Repository<GiftItem>().UpdateAsync(giftItem, cancellationToken);
        }

        await unitOfWork.Repository<Reservation>().UpdateAsync(reservation, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
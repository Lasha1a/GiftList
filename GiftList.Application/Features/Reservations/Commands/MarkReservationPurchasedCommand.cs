using GiftList.Domain.Entities.ContextDb.Reservations;

namespace GiftList.Application.Features.Reservations.Commands;

public sealed record MarkReservationPurchasedCommand(Guid ReservationId) : IRequest<Unit>;

public sealed class MarkReservationPurchasedCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<MarkReservationPurchasedCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        MarkReservationPurchasedCommand command,
        CancellationToken cancellationToken)
    {
        var reservation = await unitOfWork.Repository<Reservation>()
            .GetQueryable()
            .FirstOrDefaultAsync(r => r.Id == command.ReservationId, cancellationToken);

        if (reservation is null)
            return Result.Failure<Unit>("Reservation not found.", "NotFound");

        var actor = userContext.Type == IdentityType.User
            ? userContext.Id.ToString()
            : "system";

        reservation.MarkPurchased(actor, userContext.IpAddress);

        var giftItem = await unitOfWork.Repository<GiftItem>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == reservation.GiftItemId, cancellationToken);

        if (giftItem is not null)
        {
            giftItem.MarkPurchased(actor, userContext.IpAddress);
            await unitOfWork.Repository<GiftItem>().UpdateAsync(giftItem, cancellationToken);
        }

        await unitOfWork.Repository<Reservation>().UpdateAsync(reservation, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
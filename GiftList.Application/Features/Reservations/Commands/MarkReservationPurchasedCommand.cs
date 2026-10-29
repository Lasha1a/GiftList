using GiftList.Domain.Entities.ContextDb.Reservations;
using GiftList.Domain.Entities.ContextDb.Reservations.Enums;

namespace GiftList.Application.Features.Reservations.Commands;

public sealed record MarkReservationPurchasedCommand(Guid ReservationId) : IRequest<Unit>;

public sealed class MarkReservationPurchasedCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext,
    INotificationService notificationService)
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

        if (userContext.Type != IdentityType.User || reservation.UserId != userContext.Id)
            return Result.Failure<Unit>("You can only update your own reservations.", "Forbidden");

        if (reservation.Status != ReservationStatus.Reserved)
            return Result.Failure<Unit>("Only active reservations can be marked as purchased.", "Conflict");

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
        
        if (giftItem is not null)
        {
            var listForNotify = await unitOfWork.Repository<GiftListEntity>()
                .GetQueryable()
                .FirstOrDefaultAsync(g => g.Id == giftItem.GiftListId, cancellationToken);

            if (listForNotify is not null)
            {
                await notificationService.NotifyAsync(
                    listForNotify.OwnerId,
                    NotificationType.GiftPurchased,
                    "A gift was purchased",
                    $"\"{giftItem.Name}\" from your list was purchased.",
                    reservation.Id,
                    alsoEmail: false,
                    cancellationToken);
            }
        }

        return Result.Success(Unit.Value);
    }
}
using GiftList.Domain.Entities.ContextDb.Reservations;

namespace GiftList.Application.Features.Reservations.Commands;

public sealed record ReserveAsUserCommand(Guid GiftItemId) : IRequest<Guid>;

public sealed class ReserveAsUserCommandValidator : AbstractValidator<ReserveAsUserCommand>
{
    public ReserveAsUserCommandValidator()
    {
        RuleFor(x => x.GiftItemId).NotEmpty();
    }
}

public sealed class ReserveAsUserCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext,
    INotificationService notificationService)
    : IRequestHandler<ReserveAsUserCommand, Guid>
{
    public async ValueTask<Result<Guid>> Handle(
        ReserveAsUserCommand command,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.User)
            return Result.Failure<Guid>("Only registered users can reserve here.", "Forbidden");

        var giftItem = await unitOfWork.Repository<GiftItem>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == command.GiftItemId, cancellationToken);

        if (giftItem is null)
            return Result.Failure<Guid>("Item not found.", "NotFound");

        if (giftItem.Status != GiftItemStatus.Available)
            return Result.Failure<Guid>("This gift is already reserved.", "Conflict");

        var reservation = Reservation.ByUser(giftItem.Id, userContext.Id, giftItem.Quantity);
        reservation.SetCreationTracking(userContext.Id.ToString(), userContext.IpAddress);

        giftItem.MarkReserved(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<Reservation>().AddAsync(reservation, cancellationToken);
        await unitOfWork.Repository<GiftItem>().UpdateAsync(giftItem, cancellationToken);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure<Guid>("This gift was just reserved by someone else.", "Conflict");
        }

        var giftListForNotify = await unitOfWork.Repository<GiftListEntity>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == giftItem.GiftListId, cancellationToken);

        if (giftListForNotify is not null && giftListForNotify.OwnerId != userContext.Id)
        {
            await notificationService.NotifyAsync(
                giftListForNotify.OwnerId,
                NotificationType.GiftReserved,
                "A gift was reserved",
                $"Someone reserved \"{giftItem.Name}\" from your list.",
                reservation.Id,
                alsoEmail: false,
                cancellationToken);
        }

        return Result.Success(reservation.Id);
    }
}
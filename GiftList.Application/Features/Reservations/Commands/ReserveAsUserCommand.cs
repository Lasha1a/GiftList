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
    IUserContext userContext)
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
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(reservation.Id);
    }
}
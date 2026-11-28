using GiftList.Application.Common.Abstractions.Services.OTP;
using GiftList.Domain.Entities.ContextDb.Guests;
using GiftList.Domain.Entities.ContextDb.Reservations;

namespace GiftList.Application.Features.Reservations.Commands;

public sealed record ReserveAsGuestCommand(
    Guid GiftItemId,
    string Phone,
    string Code) : IRequest<Guid>;

public sealed class ReserveAsGuestCommandValidator : AbstractValidator<ReserveAsGuestCommand>
{
    public ReserveAsGuestCommandValidator()
    {
        RuleFor(x => x.GiftItemId).NotEmpty();
        RuleFor(x => x.Phone).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().Length(6);
    }
}

public sealed class ReserveAsGuestCommandHandler(
    IUnitOfWork unitOfWork,
    IOtpService otpService,
    INotificationService notificationService)
    : IRequestHandler<ReserveAsGuestCommand, Guid>
{
    public async ValueTask<Result<Guid>> Handle(
        ReserveAsGuestCommand command,
        CancellationToken cancellationToken)
    {
        var otpValid = await otpService.VerifyAsync(command.Phone, command.Code, cancellationToken);
        if (!otpValid)
            return Result.Failure<Guid>("Invalid or expired verification code.", "BadRequest");

        var guest = await unitOfWork.Repository<Guest>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Phone == command.Phone, cancellationToken);

        if (guest is null)
            return Result.Failure<Guid>("Guest not found. Request a code first.", "NotFound");

        var giftItem = await unitOfWork.Repository<GiftItem>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == command.GiftItemId, cancellationToken);

        if (giftItem is null)
            return Result.Failure<Guid>("Item not found.", "NotFound");

        if (giftItem.Status != GiftItemStatus.Available)
            return Result.Failure<Guid>("This gift is already reserved.", "Conflict");

        if (!guest.IsPhoneConfirmed)
            guest.SetPhoneConfirmed();

        var reservation = Reservation.ByGuest(giftItem.Id, guest.Id, giftItem.Quantity);
        reservation.SetCreationTracking($"guest:{guest.Id}", null);

        giftItem.MarkReserved($"guest:{guest.Id}", null);

        await unitOfWork.Repository<Guest>().UpdateAsync(guest, cancellationToken);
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

        if (giftListForNotify is not null)
        {
            await notificationService.NotifyAsync(
                giftListForNotify.OwnerId,
                NotificationType.GiftReserved,
                "A gift was reserved",
                // Same wording as user reservations — the reserver's identity stays a surprise
                $"Someone reserved \"{giftItem.Name}\" from your list.",
                reservation.Id,
                alsoEmail: false,
                cancellationToken);
        }

        return Result.Success(reservation.Id);
    }
}
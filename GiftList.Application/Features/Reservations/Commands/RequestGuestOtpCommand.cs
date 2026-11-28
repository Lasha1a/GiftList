using GiftList.Application.Common.Abstractions.Services.OTP;
using GiftList.Domain.Entities.ContextDb.Guests;

namespace GiftList.Application.Features.Reservations.Commands;

public sealed record RequestGuestOtpCommand(
    string FirstName,
    string LastName,
    string Phone) : IRequest<Unit>;

public sealed class RequestGuestOtpCommandValidator : AbstractValidator<RequestGuestOtpCommand>
{
    public RequestGuestOtpCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(30);
    }
}

public sealed class RequestGuestOtpCommandHandler(
    IUnitOfWork unitOfWork,
    IOtpService otpService)
    : IRequestHandler<RequestGuestOtpCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        RequestGuestOtpCommand command,
        CancellationToken cancellationToken)
    {
        // find or create the guest record by phone
        var guest = await unitOfWork.Repository<Guest>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Phone == command.Phone, cancellationToken);

        if (guest is null)
        {
            guest = new Guest(command.FirstName, command.LastName, command.Phone);
            guest.SetCreationTracking($"guest:{command.Phone}", null);
            await unitOfWork.Repository<Guest>().AddAsync(guest, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        await otpService.SendAsync(command.Phone, cancellationToken);
        return Result.Success(Unit.Value);
    }
}
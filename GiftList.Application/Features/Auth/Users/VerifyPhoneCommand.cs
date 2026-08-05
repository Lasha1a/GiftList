using FluentValidation;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Common.Abstractions.Repositories;
using GiftList.Application.Common.Abstractions.Services.OTP;
using GiftList.Domain.Common.Models;
using GiftList.Domain.Entities.ContextDb.Users;
using Microsoft.EntityFrameworkCore;

namespace GiftList.Application.Features.Auth.Users;

public sealed record VerifyPhoneCommand(string Phone, string Code) : IRequest<Unit>;

public sealed class VerifyPhoneCommandValidator : AbstractValidator<VerifyPhoneCommand>
{
    public VerifyPhoneCommandValidator()
    {
        RuleFor(x => x.Phone).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().Length(6);
    }
}

public sealed class VerifyPhoneCommandHandler(
    IUnitOfWork unitOfWork,
    IOtpService otpService)
    : IRequestHandler<VerifyPhoneCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        VerifyPhoneCommand command,
        CancellationToken cancellationToken)
    {
        var isValid = await otpService.VerifyAsync(command.Phone, command.Code, cancellationToken);
        if (!isValid)
            return Result.Failure<Unit>("Invalid or expired verification code.", "BadRequest");

        var user = await unitOfWork.Repository<User>()
            .GetQueryable()
            .FirstOrDefaultAsync(u => u.MobileNumber == command.Phone, cancellationToken);

        if (user is null)
            return Result.Failure<Unit>("User not found.", "NotFound");

        user.SetMobileConfirmed();
        await unitOfWork.Repository<User>().UpdateAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
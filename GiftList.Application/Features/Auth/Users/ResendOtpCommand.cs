using FluentValidation;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Common.Abstractions.Services.OTP;
using GiftList.Domain.Common.Models;

namespace GiftList.Application.Features.Auth.Users;

public sealed record ResendOtpCommand(string Phone) : IRequest<Unit>;

public sealed class ResendOtpCommandValidator : AbstractValidator<ResendOtpCommand>
{
    public ResendOtpCommandValidator() => RuleFor(x => x.Phone).NotEmpty();
}

public sealed class ResendOtpCommandHandler(IOtpService otpService)
    : IRequestHandler<ResendOtpCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        ResendOtpCommand command,
        CancellationToken cancellationToken)
    {
        await otpService.SendAsync(command.Phone, cancellationToken);
        return Result.Success(Unit.Value);
    }
}
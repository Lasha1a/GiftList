using FluentValidation;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Common.Abstractions.Repositories;
using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Application.Common.Abstractions.Services.OTP;
using GiftList.Application.Common.Abstractions.Users;
using GiftList.Domain.Common.Models;
using GiftList.Domain.Entities.ContextDb.Users;
using GiftList.Domain.Entities.ContextDb.Users.Enums;
using Microsoft.EntityFrameworkCore;

namespace GiftList.Application.Features.Auth.Users;

public sealed record RegisterUserCommand(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    DateOnly DateOfBirth,
    string Password,
    string ConfirmPassword) : IRequest<Unit>;

public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(30);
        RuleFor(x => x.DateOfBirth).NotEmpty();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password).WithMessage("Passwords do not match.");
    }
}

public sealed class RegisterUserCommandHandler(
    IUnitOfWork unitOfWork,
    IPasswordService passwordService,
    IOtpService otpService,
    IUserContext userContext)
    : IRequestHandler<RegisterUserCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        RegisterUserCommand command,
        CancellationToken cancellationToken)
    {
        var emailTaken = await unitOfWork.Repository<User>()
            .GetQueryable()
            .AnyAsync(u => u.Email == command.Email, cancellationToken);

        if (emailTaken)
            return Result.Failure<Unit>("An account with this email already exists.", "Conflict");

        var passwordHash = passwordService.HashPassword(command.Password, out var salt);

        var user = new User(
            firstName: command.FirstName,
            lastName: command.LastName,
            email: command.Email,
            username: command.Email,
            mobileNumber: command.Phone,
            dateOfBirth: command.DateOfBirth,
            passwordHash: passwordHash,
            passwordSalt: Convert.ToHexString(salt),
            role: UserRole.Registered);

        user.SetCreationTracking(userContext.IpAddress ?? "self-register", userContext.IpAddress);

        await unitOfWork.Repository<User>().AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await otpService.SendAsync(command.Phone, cancellationToken);

        return Result.Success(Unit.Value);
    }
}
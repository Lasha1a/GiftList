using FluentValidation;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Common.Abstractions.Repositories;
using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Application.Common.Abstractions.Services.OTP;
using GiftList.Application.Common.Abstractions.Users;
using GiftList.Domain.Common.Models;
using GiftList.Domain.Entities.ContextDb.Guests;
using GiftList.Domain.Entities.ContextDb.Reservations;
using GiftList.Domain.Entities.ContextDb.Users;
using GiftList.Domain.Entities.ContextDb.Users.Enums;
using Microsoft.EntityFrameworkCore;

namespace GiftList.Application.Features.Auth.Users;

public sealed record RegisterUserCommand(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string Password) : IRequest<Unit>;

public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone)
            .NotEmpty()
            .Matches(@"^\+995\d{9}$")
            .WithMessage("Phone must be a valid Georgian number, e.g. +995555123456.");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
    }
}

public sealed class RegisterUserCommandHandler(
    IUnitOfWork unitOfWork,
    IPasswordService passwordService,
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
            dateOfBirth: null,
            passwordHash: passwordHash,
            passwordSalt: Convert.ToHexString(salt),
            role: UserRole.Registered);

        user.SetCreationTracking(userContext.IpAddress ?? "self-register", userContext.IpAddress);

        await unitOfWork.Repository<User>().AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var guest = await unitOfWork.Repository<Guest>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Phone == command.Phone && g.UserId == null, cancellationToken);

        if (guest is not null)
        {
            var guestReservations = await unitOfWork.Repository<Reservation>()
                .GetQueryable()
                .Where(r => r.GuestId == guest.Id)
                .ToListAsync(cancellationToken);

            foreach (var reservation in guestReservations)
                reservation.ReassignToUser(user.Id, user.Id.ToString(), userContext.IpAddress);

            guest.LinkToUser(user.Id, user.Id.ToString(), userContext.IpAddress);

            await unitOfWork.Repository<Guest>().UpdateAsync(guest, cancellationToken);
            await unitOfWork.Repository<Reservation>().UpdateRangeAsync(guestReservations, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success(Unit.Value);
    }
}
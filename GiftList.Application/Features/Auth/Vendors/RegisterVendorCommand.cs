using FluentValidation;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Common.Abstractions.Repositories;
using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Application.Common.Abstractions.Services.Email;
using GiftList.Application.Common.Abstractions.Users;
using GiftList.Domain.Common.Models;
using GiftList.Domain.Entities.ContextDb.Vendors;
using GiftList.Domain.Entities.ContextDb.Vendors.Enums;
using Microsoft.EntityFrameworkCore;

namespace GiftList.Application.Features.Auth.Vendors;

public sealed record RegisterVendorCommand(
    string DisplayName,
    string Email,
    string Phone,
    VendorType VendorType,
    string Password) : IRequest<Unit>;

public sealed class RegisterVendorCommandValidator : AbstractValidator<RegisterVendorCommand>
{
    public RegisterVendorCommandValidator()
    {
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(30);
        RuleFor(x => x.VendorType).IsInEnum();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
    }
}

public sealed class RegisterVendorCommandHandler(
    IUnitOfWork unitOfWork,
    IPasswordService passwordService,
    IEmailVerificationService emailVerificationService,
    IEmailService emailService,
    IUserContext userContext)
    : IRequestHandler<RegisterVendorCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        RegisterVendorCommand command,
        CancellationToken cancellationToken)
    {
        var emailTaken = await unitOfWork.Repository<Vendor>()
            .GetQueryable()
            .AnyAsync(v => v.Email == command.Email, cancellationToken);

        if (emailTaken)
            return Result.Failure<Unit>("A vendor with this email already exists.", "Conflict");

        var passwordHash = passwordService.HashPassword(command.Password, out var salt);

        var vendor = new Vendor(
            displayName: command.DisplayName,
            email: command.Email,
            username: command.Email,
            phone: command.Phone,
            passwordHash: passwordHash,
            passwordSalt: Convert.ToHexString(salt),
            vendorType: command.VendorType);

        vendor.SetCreationTracking(userContext.IpAddress ?? "self-register", userContext.IpAddress);

        await unitOfWork.Repository<Vendor>().AddAsync(vendor, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var token = await emailVerificationService.GenerateTokenAsync(vendor.Id, cancellationToken);
        var link = $"http://localhost:8080/api/vendor/auth/verify-email?token={token}";

        await emailService.SendAsync(
            vendor.Email,
            "Verify your GiftList vendor account",
            $"Welcome! Confirm your email: {link}",
            cancellationToken);

        return Result.Success(Unit.Value);
    }
}
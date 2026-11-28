using FluentValidation;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Common.Abstractions.Repositories;
using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Application.Common.Abstractions.Users.Enums;
using GiftList.Application.Common.Managers;
using GiftList.Application.Features.Auth.Enums;
using GiftList.Domain.Common.Models;
using GiftList.Domain.Entities.ContextDb.Vendors;
using GiftList.Domain.Entities.ContextDb.Vendors.Enums;
using Microsoft.EntityFrameworkCore;

namespace GiftList.Application.Features.Auth.Vendors;

public sealed record LoginVendorCommand(string Email, string Password)
    : IRequest<LoginVendorResponse>;

public sealed class LoginVendorCommandValidator : AbstractValidator<LoginVendorCommand>
{
    public LoginVendorCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public sealed class LoginVendorCommandHandler(
    IUnitOfWork unitOfWork,
    IPasswordService passwordService,
    IJwtTokenService jwtTokenService,
    IRedisManager redisManager)
    : IRequestHandler<LoginVendorCommand, LoginVendorResponse>
{
    public async ValueTask<Result<LoginVendorResponse>> Handle(
        LoginVendorCommand command,
        CancellationToken cancellationToken)
    {
        var vendor = await unitOfWork.Repository<Vendor>()
            .GetQueryable()
            .FirstOrDefaultAsync(v => v.Email == command.Email, cancellationToken);

        if (vendor is null)
            return Result.Failure<LoginVendorResponse>("Invalid email or password.", "Unauthorized");

        if (!passwordService.VerifyPassword(command.Password, vendor.PasswordHash, Convert.FromHexString(vendor.PasswordSalt)))
            return Result.Failure<LoginVendorResponse>("Invalid email or password.", "Unauthorized");

        if (!vendor.IsEmailConfirmed)
            return Result.Failure<LoginVendorResponse>("Please verify your email before logging in.", "Forbidden");

        if (vendor.Status == VendorStatus.Pending)
            return Result.Failure<LoginVendorResponse>("Your account is awaiting approval.", "Forbidden");

        if (vendor.Status == VendorStatus.Suspended)
            return Result.Failure<LoginVendorResponse>("Your account has been suspended.", "Forbidden");

        var accessToken = jwtTokenService.GenerateToken(
            vendor.Id, vendor.Email, vendor.Status.ToString(), IdentityType.Vendor);

        var refreshToken = jwtTokenService.GenerateRefreshToken();

        await redisManager.SetRefreshTokenAsync(
            vendor.Id, refreshToken.Token, "vendor", refreshToken.ValidTill, cancellationToken);

        vendor.RecordLogin();
        await unitOfWork.Repository<Vendor>().UpdateAsync(vendor, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new LoginVendorResponse(
            accessToken, refreshToken.Token, refreshToken.ValidTill));
    }
}
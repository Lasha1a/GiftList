using FluentValidation;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Common.Abstractions.Repositories;
using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Application.Common.Abstractions.Users.Enums;
using GiftList.Application.Common.Managers;
using GiftList.Application.Features.Auth.Enums;
using GiftList.Domain.Common.Models;
using GiftList.Domain.Entities.ContextDb.StaffUsers;
using Microsoft.EntityFrameworkCore;

namespace GiftList.Application.Features.Auth.Staff;

public sealed record LoginStaffCommand(string Email, string Password)
    : IRequest<LoginStaffResponse>;

public sealed class LoginStaffCommandValidator : AbstractValidator<LoginStaffCommand>
{
    public LoginStaffCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty();
    }
}

public sealed class LoginStaffCommandHandler(
    IUnitOfWork unitOfWork,
    IPasswordService passwordService,
    IJwtTokenService jwtTokenService,
    IRedisManager redisManager)
    : IRequestHandler<LoginStaffCommand, LoginStaffResponse>
{
    public async ValueTask<Result<LoginStaffResponse>> Handle(
        LoginStaffCommand command,
        CancellationToken cancellationToken)
    {
        var staff = await unitOfWork.Repository<StaffUser>()
            .GetQueryable()
            .FirstOrDefaultAsync(s => s.Email == command.Email, cancellationToken);

        if (staff is null)
            return Result.Failure<LoginStaffResponse>("Invalid email or password.", "Unauthorized");

        var salt = Convert.FromHexString(staff.PasswordSalt);
        if (!passwordService.VerifyPassword(command.Password, staff.PasswordHash, salt))
            return Result.Failure<LoginStaffResponse>("Invalid email or password.", "Unauthorized");

        var accessToken = jwtTokenService.GenerateToken(
            staff.Id, staff.Email, staff.Role.ToString(), IdentityType.Staff);

        var refreshToken = jwtTokenService.GenerateRefreshToken();

        await redisManager.SetRefreshTokenAsync(
            staff.Id, refreshToken.Token, "staff", refreshToken.ValidTill, cancellationToken);

        staff.RecordLogin();
        await unitOfWork.Repository<StaffUser>().UpdateAsync(staff, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new LoginStaffResponse(
            accessToken, refreshToken.Token, refreshToken.ValidTill));
    }
}
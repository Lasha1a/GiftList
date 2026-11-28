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

public sealed record RefreshStaffTokenCommand(Guid StaffId, string RefreshToken)
    : IRequest<RefreshStaffTokenResponse>;

public sealed class RefreshStaffTokenCommandValidator : AbstractValidator<RefreshStaffTokenCommand>
{
    public RefreshStaffTokenCommandValidator()
    {
        RuleFor(x => x.StaffId).NotEmpty();
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

public sealed class RefreshStaffTokenCommandHandler(
    IUnitOfWork unitOfWork,
    IJwtTokenService jwtTokenService,
    IRedisManager redisManager)
    : IRequestHandler<RefreshStaffTokenCommand, RefreshStaffTokenResponse>
{
    public async ValueTask<Result<RefreshStaffTokenResponse>> Handle(
        RefreshStaffTokenCommand command,
        CancellationToken cancellationToken)
    {
        var storedToken = await redisManager.GetRefreshTokenAsync(
            command.StaffId, "staff", cancellationToken);

        if (storedToken is null || storedToken != command.RefreshToken)
            return Result.Failure<RefreshStaffTokenResponse>("Invalid or expired refresh token.", "Unauthorized");

        var staff = await unitOfWork.Repository<StaffUser>()
            .GetQueryable()
            .FirstOrDefaultAsync(s => s.Id == command.StaffId, cancellationToken);

        if (staff is null)
            return Result.Failure<RefreshStaffTokenResponse>("Invalid or expired refresh token.", "Unauthorized");

        var accessToken = jwtTokenService.GenerateToken(
            staff.Id, staff.Email, staff.Role.ToString(), IdentityType.Staff);

        var refreshToken = jwtTokenService.GenerateRefreshToken();

        // rotate: overwrite the old token so it can't be reused
        await redisManager.SetRefreshTokenAsync(
            staff.Id, refreshToken.Token, "staff", refreshToken.ValidTill, cancellationToken);

        return Result.Success(new RefreshStaffTokenResponse(
            accessToken, refreshToken.Token, refreshToken.ValidTill));
    }
}
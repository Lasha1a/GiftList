using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Application.Common.Managers;
using GiftList.Domain.Entities.ContextDb.Vendors;
using GiftList.Domain.Entities.ContextDb.Vendors.Enums;

namespace GiftList.Application.Features.Auth.Vendors;

public sealed record RefreshVendorTokenCommand(Guid VendorId, string RefreshToken)
    : IRequest<RefreshVendorTokenResponse>;

public sealed record RefreshVendorTokenResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset RefreshTokenValidTill);

public sealed class RefreshVendorTokenCommandValidator : AbstractValidator<RefreshVendorTokenCommand>
{
    public RefreshVendorTokenCommandValidator()
    {
        RuleFor(x => x.VendorId).NotEmpty();
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

public sealed class RefreshVendorTokenCommandHandler(
    IUnitOfWork unitOfWork,
    IJwtTokenService jwtTokenService,
    IRedisManager redisManager)
    : IRequestHandler<RefreshVendorTokenCommand, RefreshVendorTokenResponse>
{
    public async ValueTask<Result<RefreshVendorTokenResponse>> Handle(
        RefreshVendorTokenCommand command,
        CancellationToken cancellationToken)
    {
        var stored = await redisManager.GetRefreshTokenAsync(command.VendorId, "vendor", cancellationToken);
        if (stored is null || stored != command.RefreshToken)
            return Result.Failure<RefreshVendorTokenResponse>("Invalid or expired refresh token.", "Unauthorized");

        var vendor = await unitOfWork.Repository<Vendor>()
            .GetQueryable()
            .FirstOrDefaultAsync(v => v.Id == command.VendorId, cancellationToken);

        if (vendor is null)
            return Result.Failure<RefreshVendorTokenResponse>("Invalid or expired refresh token.", "Unauthorized");

        if (vendor.Status != VendorStatus.Active)
        {
            await redisManager.InvalidateRefreshTokenAsync(vendor.Id, "vendor", cancellationToken);
            return Result.Failure<RefreshVendorTokenResponse>("Your account is not active.", "Forbidden");
        }

        var accessToken = jwtTokenService.GenerateToken(vendor.Id, vendor.Email, vendor.Status.ToString(), IdentityType.Vendor);
        var refreshToken = jwtTokenService.GenerateRefreshToken();

        await redisManager.SetRefreshTokenAsync(vendor.Id, refreshToken.Token, "vendor", refreshToken.ValidTill, cancellationToken);

        return Result.Success(new RefreshVendorTokenResponse(
            accessToken, refreshToken.Token, refreshToken.ValidTill));
    }
}
using GiftList.Application.Common.Managers;

namespace GiftList.Application.Features.Auth.Vendors;

public sealed record LogoutVendorCommand : IRequest<Unit>;

public sealed class LogoutVendorCommandHandler(
    IUserContext userContext,
    IRedisManager redisManager)
    : IRequestHandler<LogoutVendorCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        LogoutVendorCommand command,
        CancellationToken cancellationToken)
    {
        await redisManager.InvalidateRefreshTokenAsync(userContext.Id, "vendor", cancellationToken);
        return Result.Success(Unit.Value);
    }
}
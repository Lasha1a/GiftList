using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Common.Abstractions.Users;
using GiftList.Application.Common.Managers;
using GiftList.Domain.Common.Models;

namespace GiftList.Application.Features.Auth.Staff;

public sealed record LogoutStaffCommand : IRequest<Unit>;

public sealed class LogoutStaffCommandHandler(
    IUserContext userContext,
    IRedisManager redisManager)
    : IRequestHandler<LogoutStaffCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        LogoutStaffCommand command,
        CancellationToken cancellationToken)
    {
        await redisManager.InvalidateRefreshTokenAsync(
            userContext.Id, "staff", cancellationToken);

        return Result.Success(Unit.Value);
    }
}
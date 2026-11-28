using GiftList.Application.Common.Abstractions.Services.Audit;
using GiftList.Domain.Entities.ContextDb.AuditLogs.Enums;
using GiftList.Domain.Entities.ContextDb.Users;

namespace GiftList.Application.Features.AdminFeatures.Suspend.Commands;

public sealed record SuspendUserCommand(Guid UserId) : IRequest<Unit>;

public sealed class SuspendUserCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext,
    IAuditService auditService)
    : IRequestHandler<SuspendUserCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        SuspendUserCommand command,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Staff)
            return Result.Failure<Unit>("Only staff can suspend users.", "Forbidden");

        var user = await unitOfWork.Repository<User>()
            .GetQueryable()
            .FirstOrDefaultAsync(u => u.Id == command.UserId, cancellationToken);

        if (user is null)
            return Result.Failure<Unit>("User not found.", "NotFound");

        user.Suspend(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<User>().UpdateAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await auditService.LogAsync(
            AuditLogEntityType.User,
            user.Id,
            "SuspendUser",   // or "ReactivateUser"
            null,
            cancellationToken);

        return Result.Success(Unit.Value);
    }
}
using GiftList.Application.Common.Abstractions.Services.Audit;
using GiftList.Domain.Entities.ContextDb.AuditLogs.Enums;
using GiftList.Domain.Entities.ContextDb.Users;

namespace GiftList.Application.Features.AdminFeatures.Suspend.Commands;

public sealed record ReactivateUserCommand(Guid UserId) : IRequest<Unit>;

public sealed class ReactivateUserCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext,
    IAuditService auditService)
    : IRequestHandler<ReactivateUserCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        ReactivateUserCommand command,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Staff)
            return Result.Failure<Unit>("Only staff can reactivate users.", "Forbidden");

        var user = await unitOfWork.Repository<User>()
            .GetQueryable()
            .FirstOrDefaultAsync(u => u.Id == command.UserId, cancellationToken);

        if (user is null)
            return Result.Failure<Unit>("User not found.", "NotFound");

        user.Reactivate(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<User>().UpdateAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await auditService.LogAsync(
            AuditLogEntityType.User,
            user.Id,
            "ReactivateUser",
            null,
            cancellationToken);

        return Result.Success(Unit.Value);
    }
}
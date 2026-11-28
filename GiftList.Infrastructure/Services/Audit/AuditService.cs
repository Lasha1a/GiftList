using GiftList.Application.Common.Abstractions.Services.Audit;
using GiftList.Application.Common.Abstractions.Users;
using GiftList.Domain.Entities.ContextDb.AuditLogs;
using GiftList.Domain.Entities.ContextDb.AuditLogs.Enums;

namespace GiftList.Infrastructure.Services.Audit;

public sealed class AuditService(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IAuditService
{
    public async Task LogAsync(
        AuditLogEntityType entityType,
        Guid entityId,
        string action,
        string? payload = null,
        CancellationToken cancellationToken = default)
    {
        var log = AuditLog.Record(
            staffUserId: userContext.Id,
            entityType: entityType,
            entityId: entityId,
            action: action,
            payload: payload);

        log.SetCreationTracking(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<AuditLog>().AddAsync(log, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
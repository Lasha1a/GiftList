using GiftList.Domain.Entities.ContextDb.AuditLogs.Enums;

namespace GiftList.Application.Common.Abstractions.Services.Audit;

public interface IAuditService
{
    Task LogAsync(
        AuditLogEntityType entityType,
        Guid entityId,
        string action,
        string? payload = null,
        CancellationToken cancellationToken = default);
}
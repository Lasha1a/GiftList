using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.AuditLogs.Enums;

namespace GiftList.Domain.Entities.ContextDb.AuditLogs;

public class AuditLog : AuditableEntity
{
    public Guid StaffUserId { get; private set; }
    public AuditLogEntityType EntityType { get; private set; }
    public Guid EntityId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string? Payload { get; private set; }

    public AuditLog() { }

    private AuditLog(
        Guid staffUserId,
        AuditLogEntityType entityType,
        Guid entityId,
        string action,
        string? payload)
    {
        StaffUserId = staffUserId;
        EntityType = entityType;
        EntityId = entityId;
        Action = action;
        Payload = payload;
    }

    public static AuditLog Record(
        Guid staffUserId,
        AuditLogEntityType entityType,
        Guid entityId,
        string action,
        string? payload = null)
        => new(staffUserId, entityType, entityId, action, payload);
}
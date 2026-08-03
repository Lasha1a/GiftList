using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.ActivityLogs.Enum;

namespace GiftList.Domain.Entities.ContextDb.ActivityLogs;

public class ActivityLog : AuditableEntity
{
    public Guid? UserId { get; private set; }
    public Guid? GuestId { get; private set; }
    public Guid? StaffUserId { get; private set; }
    public ActivityLogEntityType EntityType { get; private set; }
    public Guid EntityId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string? Payload { get; private set; }

    public ActivityLog() { }

    private ActivityLog(
        Guid? userId,
        Guid? guestId,
        Guid? staffUserId,
        ActivityLogEntityType entityType,
        Guid entityId,
        string action,
        string? payload)
    {
        UserId = userId;
        GuestId = guestId;
        StaffUserId = staffUserId;
        EntityType = entityType;
        EntityId = entityId;
        Action = action;
        Payload = payload;
    }

    public static ActivityLog FromUser(
        Guid userId,
        ActivityLogEntityType entityType,
        Guid entityId,
        string action,
        string? payload = null)
        => new(userId, null, null, entityType, entityId, action, payload);

    public static ActivityLog FromGuest(
        Guid guestId,
        ActivityLogEntityType entityType,
        Guid entityId,
        string action,
        string? payload = null)
        => new(null, guestId, null, entityType, entityId, action, payload);

    public static ActivityLog FromStaff(
        Guid staffUserId,
        ActivityLogEntityType entityType,
        Guid entityId,
        string action,
        string? payload = null)
        => new(null, null, staffUserId, entityType, entityId, action, payload);
}
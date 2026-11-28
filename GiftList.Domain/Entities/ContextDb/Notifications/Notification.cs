using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.Notifications.Enums;

namespace GiftList.Domain.Entities.ContextDb.Notifications;

public class Notification : AuditableEntity
{
    public Guid RecipientUserId { get; private set; }
    public NotificationType Type { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public Guid? ReferenceId { get; private set; }      // e.g. the reservation/group/friendship id
    public bool IsRead { get; private set; }
    public DateTimeOffset? ReadAt { get; private set; }

    public Notification() { }

    public Notification(
        Guid recipientUserId,
        NotificationType type,
        string title,
        string message,
        Guid? referenceId)
    {
        RecipientUserId = recipientUserId;
        Type = type;
        Title = title;
        Message = message;
        ReferenceId = referenceId;
    }

    public void MarkRead()
    {
        if (IsRead) return;
        IsRead = true;
        ReadAt = DateTimeOffset.UtcNow;
    }
}
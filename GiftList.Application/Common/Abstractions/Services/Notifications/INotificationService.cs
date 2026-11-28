using GiftList.Domain.Entities.ContextDb.Notifications.Enums;

namespace GiftList.Application.Common.Abstractions.Services.Notifications;

public interface INotificationService
{
    Task NotifyAsync(
        Guid recipientUserId,
        NotificationType type,
        string title,
        string message,
        Guid? referenceId = null,
        bool alsoEmail = false,
        CancellationToken cancellationToken = default);
}
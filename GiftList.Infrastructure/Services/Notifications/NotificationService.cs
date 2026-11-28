using System.Net;
using GiftList.Application.Common.Abstractions.Repositories;
using GiftList.Application.Common.Abstractions.Services.Email;
using GiftList.Application.Common.Abstractions.Services.Notifications;
using GiftList.Domain.Entities.ContextDb.Notifications;
using GiftList.Domain.Entities.ContextDb.Notifications.Enums;
using GiftList.Domain.Entities.ContextDb.Users;
using Microsoft.EntityFrameworkCore;

namespace GiftList.Infrastructure.Services.Notifications;

public sealed class NotificationService(
    IUnitOfWork unitOfWork,
    IEmailService emailService)
    : INotificationService
{
    public async Task NotifyAsync(
        Guid recipientUserId,
        NotificationType type,
        string title,
        string message,
        Guid? referenceId = null,
        bool alsoEmail = false,
        CancellationToken cancellationToken = default)
    {
        var notification = new Notification(recipientUserId, type, title, message, referenceId);
        notification.SetCreationTracking("system", null);

        await unitOfWork.Repository<Notification>().AddAsync(notification, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (alsoEmail)
        {
            var user = await unitOfWork.Repository<User>()
                .GetQueryable()
                .FirstOrDefaultAsync(u => u.Id == recipientUserId, cancellationToken);

            // message is plain text built from user input (list titles, names) — encode before it lands in an HTML body
            if (user?.Email is not null)
                await emailService.SendAsync(user.Email, title, WebUtility.HtmlEncode(message), cancellationToken);
        }
    }
}
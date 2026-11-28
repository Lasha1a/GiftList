using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GiftList.Infrastructure.Jobs;

public sealed class EventReminderJob(
    IUnitOfWork unitOfWork,
    INotificationService notificationService,
    ILogger<EventReminderJob> logger)
{
    public const string RecurringJobId = "event-reminders";

    private static readonly int[] ReminderWindows = [7, 1];   // days before

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        foreach (var daysBefore in ReminderWindows)
        {
            var targetDate = today.AddDays(daysBefore);

            // lists with an event on the target date
            var lists = await unitOfWork.Repository<GiftListEntity>()
                .GetQueryable()
                .Where(l => l.EventDate == targetDate)
                .Where(l => l.Status == GiftListStatus.Active)
                .ToListAsync(cancellationToken);

            foreach (var list in lists)
            {
                var owner = await unitOfWork.Repository<User>()
                    .GetQueryable()
                    .FirstOrDefaultAsync(u => u.Id == list.OwnerId, cancellationToken);

                if (owner is null) continue;

                var recipientIds = await GetRecipientsAsync(list, cancellationToken);

                var whenText = daysBefore == 1 ? "tomorrow" : $"in {daysBefore} days";
                var title = $"{owner.FirstName}'s {list.EventType} is coming up";
                var message = $"{owner.FirstName} {owner.LastName}'s {list.EventType} is {whenText}. Check their list \"{list.Title}\".";

                foreach (var recipientId in recipientIds)
                {
                    await notificationService.NotifyAsync(
                        recipientId,
                        NotificationType.EventReminder,
                        title,
                        message,
                        list.Id,
                        alsoEmail: true,   // reminders DO email
                        cancellationToken);
                }
            }
        }

        logger.LogInformation("Event reminders processed for {Date}", today);
    }

    private async Task<HashSet<Guid>> GetRecipientsAsync(GiftListEntity list, CancellationToken cancellationToken)
    {
        var recipients = new HashSet<Guid>();

        // 1. the owner's friends (accepted, either direction)
        var friendIds = await unitOfWork.Repository<Friendship>()
            .GetQueryable()
            .Where(f => f.Status == FriendshipStatus.Accepted)
            .Where(f => f.RequesterId == list.OwnerId || f.AddresseeId == list.OwnerId)
            .Select(f => f.RequesterId == list.OwnerId ? f.AddresseeId : f.RequesterId)
            .ToListAsync(cancellationToken);

        foreach (var id in friendIds)
            recipients.Add(id);

        // 2. members of any group this list is shared into (except the owner)
        if (list.GroupId is not null)
        {
            var memberIds = await unitOfWork.Repository<GroupMember>()
                .GetQueryable()
                .Where(m => m.GroupId == list.GroupId && m.UserId != list.OwnerId)
                .Select(m => m.UserId)
                .ToListAsync(cancellationToken);

            foreach (var id in memberIds)
                recipients.Add(id);
        }

        // never remind the owner about their own event
        recipients.Remove(list.OwnerId);

        return recipients;
    }
}
namespace GiftList.Application.Features.Notifications.Commands;

public sealed record MarkNotificationReadCommand(Guid NotificationId) : IRequest<Unit>;

public sealed class MarkNotificationReadCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<MarkNotificationReadCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        MarkNotificationReadCommand command,
        CancellationToken cancellationToken)
    {
        var notification = await unitOfWork.Repository<Notification>()
            .GetQueryable()
            .FirstOrDefaultAsync(n => n.Id == command.NotificationId, cancellationToken);

        if (notification is null)
            return Result.Failure<Unit>("Notification not found.", "NotFound");

        if (notification.RecipientUserId != userContext.Id)
            return Result.Failure<Unit>("Not your notification.", "Forbidden");

        notification.MarkRead();

        await unitOfWork.Repository<Notification>().UpdateAsync(notification, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
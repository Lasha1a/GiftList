namespace GiftList.Application.Features.Notifications.Commands;

public sealed record MarkAllNotificationsReadCommand : IRequest<Unit>;

public sealed class MarkAllNotificationsReadCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<MarkAllNotificationsReadCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        MarkAllNotificationsReadCommand command,
        CancellationToken cancellationToken)
    {
        var unread = await unitOfWork.Repository<Notification>()
            .GetQueryable()
            .Where(n => n.RecipientUserId == userContext.Id && !n.IsRead)
            .ToListAsync(cancellationToken);

        foreach (var n in unread)
            n.MarkRead();

        await unitOfWork.Repository<Notification>().UpdateRangeAsync(unread, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
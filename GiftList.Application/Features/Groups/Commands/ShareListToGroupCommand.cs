namespace GiftList.Application.Features.Groups.Commands;

public sealed record ShareListToGroupCommand(Guid GiftListId, Guid GroupId) : IRequest<Unit>;

public sealed class ShareListToGroupCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext,
    INotificationService notificationService)
    : IRequestHandler<ShareListToGroupCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        ShareListToGroupCommand command,
        CancellationToken cancellationToken)
    {
        var giftList = await unitOfWork.Repository<GiftListEntity>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == command.GiftListId, cancellationToken);

        if (giftList is null)
            return Result.Failure<Unit>("List not found.", "NotFound");

        if (userContext.Type != IdentityType.User || giftList.OwnerId != userContext.Id)
            return Result.Failure<Unit>("You can only share your own lists.", "Forbidden");

        // must be a member of the target group
        var isMember = await unitOfWork.Repository<GroupMember>()
            .GetQueryable()
            .AnyAsync(m => m.GroupId == command.GroupId && m.UserId == userContext.Id, cancellationToken);

        if (!isMember)
            return Result.Failure<Unit>("You must be a member of the group to share a list into it.", "Forbidden");

        giftList.ShareToGroup(command.GroupId, userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<GiftListEntity>().UpdateAsync(giftList, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        var memberIds = await unitOfWork.Repository<GroupMember>()
            .GetQueryable()
            .Where(m => m.GroupId == command.GroupId && m.UserId != userContext.Id)
            .Select(m => m.UserId)
            .ToListAsync(cancellationToken);

        foreach (var memberId in memberIds)
        {
            await notificationService.NotifyAsync(
                memberId,
                NotificationType.ListSharedToGroup,
                "New list in your group",
                $"A new list \"{giftList.Title}\" was shared in your group.",
                giftList.Id,
                alsoEmail: false,
                cancellationToken);
        }

        return Result.Success(Unit.Value);
    }
}
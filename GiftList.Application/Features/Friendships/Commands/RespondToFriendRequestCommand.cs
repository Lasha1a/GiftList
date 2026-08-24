using GiftList.Domain.Entities.ContextDb.Friendships;
using GiftList.Domain.Entities.ContextDb.Friendships.Enums;
using GiftList.Domain.Entities.ContextDb.Users;

namespace GiftList.Application.Features.Friendships.Commands;

public sealed record RespondToFriendRequestCommand(
    Guid FriendshipId,
    bool Accept) : IRequest<Unit>;

public sealed class RespondToFriendRequestCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext,
    INotificationService notificationService)
    : IRequestHandler<RespondToFriendRequestCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        RespondToFriendRequestCommand command,
        CancellationToken cancellationToken)
    {
        var friendship = await unitOfWork.Repository<Friendship>()
            .GetQueryable()
            .FirstOrDefaultAsync(f => f.Id == command.FriendshipId, cancellationToken);

        if (friendship is null)
            return Result.Failure<Unit>("Request not found.", "NotFound");

        // only the addressee can respond
        if (userContext.Type != IdentityType.User || friendship.AddresseeId != userContext.Id)
            return Result.Failure<Unit>("You can only respond to requests sent to you.", "Forbidden");

        if (friendship.Status != FriendshipStatus.Pending)
            return Result.Failure<Unit>("This request has already been handled.", "Conflict");

        if (command.Accept)
            friendship.Accept(userContext.Id.ToString(), userContext.IpAddress);
        else
            friendship.Reject(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<Friendship>().UpdateAsync(friendship, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        if (command.Accept)
        {
            var accepter = await unitOfWork.Repository<User>()
                .GetQueryable()
                .FirstOrDefaultAsync(u => u.Id == userContext.Id, cancellationToken);

            await notificationService.NotifyAsync(
                friendship.RequesterId,
                NotificationType.FriendRequestAccepted,
                "Friend request accepted",
                $"{accepter?.FirstName} {accepter?.LastName} accepted your friend request.",
                friendship.Id,
                alsoEmail: false,
                cancellationToken);
        }

        return Result.Success(Unit.Value);
    }
}
using GiftList.Domain.Entities.ContextDb.Friendships;
using GiftList.Domain.Entities.ContextDb.Friendships.Enums;

namespace GiftList.Application.Features.Friendships.Commands;

public sealed record RemoveFriendCommand(Guid FriendUserId) : IRequest<Unit>;

public sealed class RemoveFriendCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<RemoveFriendCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        RemoveFriendCommand command,
        CancellationToken cancellationToken)
    {
        var myId = userContext.Id;

        var friendship = await unitOfWork.Repository<Friendship>()
            .GetQueryable()
            .FirstOrDefaultAsync(f =>
                    f.Status == FriendshipStatus.Accepted &&
                    ((f.RequesterId == myId && f.AddresseeId == command.FriendUserId) ||
                     (f.RequesterId == command.FriendUserId && f.AddresseeId == myId)),
                cancellationToken);

        if (friendship is null)
            return Result.Failure<Unit>("Friendship not found.", "NotFound");

        friendship.SetDeletionTracking(myId.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<Friendship>().UpdateAsync(friendship, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
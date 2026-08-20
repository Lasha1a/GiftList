using GiftList.Domain.Entities.ContextDb.Friendships;
using GiftList.Domain.Entities.ContextDb.Friendships.Enums;
using GiftList.Domain.Entities.ContextDb.Users;

namespace GiftList.Application.Features.Friendships.Queries;

public sealed record GetMyFriendsQuery : IRequest<List<FriendResponse>>;

public sealed record FriendResponse(
    Guid UserId,
    string FirstName,
    string LastName,
    string? Email);

public sealed class GetMyFriendsQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetMyFriendsQuery, List<FriendResponse>>
{
    public async ValueTask<Result<List<FriendResponse>>> Handle(
        GetMyFriendsQuery query,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.User)
            return Result.Failure<List<FriendResponse>>("Only registered users have friends.", "Forbidden");

        var myId = userContext.Id;

        // accepted friendships in either direction; the friend is the "other" party
        var friendIds = await unitOfWork.Repository<Friendship>()
            .GetQueryable()
            .Where(f => f.Status == FriendshipStatus.Accepted)
            .Where(f => f.RequesterId == myId || f.AddresseeId == myId)
            .Select(f => f.RequesterId == myId ? f.AddresseeId : f.RequesterId)
            .ToListAsync(cancellationToken);

        var friends = await unitOfWork.Repository<User>()
            .GetQueryable()
            .Where(u => friendIds.Contains(u.Id))
            .Select(u => new FriendResponse(
                u.Id,
                u.FirstName,
                u.LastName,
                u.Email))
            .ToListAsync(cancellationToken);

        return Result.Success(friends);
    }
}
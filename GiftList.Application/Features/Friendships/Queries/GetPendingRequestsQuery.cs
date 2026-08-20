using GiftList.Domain.Entities.ContextDb.Friendships;
using GiftList.Domain.Entities.ContextDb.Friendships.Enums;
using GiftList.Domain.Entities.ContextDb.Users;

namespace GiftList.Application.Features.Friendships.Queries;

public sealed record GetPendingRequestsQuery : IRequest<List<PendingRequestResponse>>;

public sealed record PendingRequestResponse(
    Guid FriendshipId,
    Guid RequesterId,
    string RequesterFirstName,
    string RequesterLastName,
    DateTimeOffset CreatedAt);

public sealed class GetPendingRequestsQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetPendingRequestsQuery, List<PendingRequestResponse>>
{
    public async ValueTask<Result<List<PendingRequestResponse>>> Handle(
        GetPendingRequestsQuery query,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.User)
            return Result.Failure<List<PendingRequestResponse>>("Only registered users can view requests.", "Forbidden");

        var myId = userContext.Id;

        var pending = await unitOfWork.Repository<Friendship>()
            .GetQueryable()
            .Where(f => f.AddresseeId == myId && f.Status == FriendshipStatus.Pending)
            .OrderByDescending(f => f.CreatedAt)
            .Join(
                unitOfWork.Repository<User>().GetQueryable(),
                f => f.RequesterId,
                u => u.Id,
                (f, u) => new PendingRequestResponse(
                    f.Id,
                    u.Id,
                    u.FirstName,
                    u.LastName,
                    f.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result.Success(pending);
    }
}
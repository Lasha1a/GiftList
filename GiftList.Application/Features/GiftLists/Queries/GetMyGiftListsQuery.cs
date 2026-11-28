using GiftList.Application.Features.GiftLists.Dtos;

namespace GiftList.Application.Features.GiftLists.Queries;

public sealed record GetMyGiftListsQuery : IRequest<List<GiftListResponse>>;

public sealed class GetMyGiftListsQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetMyGiftListsQuery, List<GiftListResponse>>
{
    public async ValueTask<Result<List<GiftListResponse>>> Handle(
        GetMyGiftListsQuery query,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.User)
            return Result.Failure<List<GiftListResponse>>("Only registered users can view their lists.", "Forbidden");

        var giftLists = await unitOfWork.Repository<GiftListEntity>()
            .GetQueryable()
            .Where(g => g.OwnerId == userContext.Id)
            .OrderByDescending(g => g.CreatedAt)
            .Select(g => new GiftListResponse(
                g.Id,
                g.OwnerId,
                g.Title,
                g.EventType.ToString(),
                g.ListType.ToString(),
                g.EventDate,
                g.Status.ToString()))
            .ToListAsync(cancellationToken);

        return Result.Success(giftLists);
    }
}
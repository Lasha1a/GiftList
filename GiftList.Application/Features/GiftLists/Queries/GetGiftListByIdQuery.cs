using GiftList.Application.Features.GiftLists.Dtos;

namespace GiftList.Application.Features.GiftLists.Queries;

public sealed record GetGiftListByIdQuery(Guid GiftListId) : IRequest<GiftListResponse>;

public sealed class GetGiftListByIdQueryHandler(
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetGiftListByIdQuery, GiftListResponse>
{
    public async ValueTask<Result<GiftListResponse>> Handle(
        GetGiftListByIdQuery query,
        CancellationToken cancellationToken)
    {
        var giftList = await unitOfWork.Repository<GiftListEntity>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == query.GiftListId, cancellationToken);

        if (giftList is null)
            return Result.Failure<GiftListResponse>("List not found.", "NotFound");

        return Result.Success(new GiftListResponse(
            giftList.Id,
            giftList.OwnerId,
            giftList.Title,
            giftList.EventType.ToString(),
            giftList.ListType.ToString(),
            giftList.EventDate,
            giftList.Status.ToString()));
    }
}
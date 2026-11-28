using GiftList.Application.Features.GiftItems.Dtos;

namespace GiftList.Application.Features.GiftItems.Queries;

public sealed record GetGiftItemByIdQuery(Guid GiftItemId) : IRequest<GiftItemResponse>;

public sealed class GetGiftItemByIdQueryHandler(
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetGiftItemByIdQuery, GiftItemResponse>
{
    public async ValueTask<Result<GiftItemResponse>> Handle(
        GetGiftItemByIdQuery query,
        CancellationToken cancellationToken)
    {
        var giftItem = await unitOfWork.Repository<GiftItem>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == query.GiftItemId, cancellationToken);

        if (giftItem is null)
            return Result.Failure<GiftItemResponse>("Item not found.", "NotFound");

        return Result.Success(new GiftItemResponse(
            giftItem.Id,
            giftItem.GiftListId,
            giftItem.ProductId,
            giftItem.Name,
            giftItem.ImageUrl,
            giftItem.Price,
            giftItem.VendorName,
            giftItem.ProductUrl,
            giftItem.Quantity,
            giftItem.IsMostWanted,
            giftItem.Status.ToString()));
    }
}
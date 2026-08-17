using GiftList.Application.Features.GiftItems.Dtos;

namespace GiftList.Application.Features.GiftItems.Queries;

public sealed record GetGiftListItemsQuery(Guid GiftListId) : IRequest<List<GiftItemResponse>>;

public sealed class GetGiftListItemsQueryHandler(
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetGiftListItemsQuery, List<GiftItemResponse>>
{
    public async ValueTask<Result<List<GiftItemResponse>>> Handle(
        GetGiftListItemsQuery query,
        CancellationToken cancellationToken)
    {
        var items = await unitOfWork.Repository<GiftItem>()
            .GetQueryable()
            .Where(g => g.GiftListId == query.GiftListId)
            .OrderByDescending(g => g.IsMostWanted)
            .ThenByDescending(g => g.CreatedAt)
            .Select(g => new GiftItemResponse(
                g.Id,
                g.GiftListId,
                g.ProductId,
                g.Name,
                g.ImageUrl,
                g.Price,
                g.VendorName,
                g.ProductUrl,
                g.Quantity,
                g.IsMostWanted,
                g.Status.ToString()))
            .ToListAsync(cancellationToken);

        return Result.Success(items);
    }
}
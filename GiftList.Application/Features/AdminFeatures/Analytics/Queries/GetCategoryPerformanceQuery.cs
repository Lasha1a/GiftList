using GiftList.Domain.Entities.ContextDb.Reservations;

namespace GiftList.Application.Features.AdminFeatures.Analytics.Queries;

public sealed record GetCategoryPerformanceQuery : IRequest<List<CategoryPerformanceResponse>>;

public sealed record CategoryPerformanceResponse(
    Guid CategoryId,
    string CategoryName,
    int ProductCount,
    int ReservationCount);

public sealed class GetCategoryPerformanceQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetCategoryPerformanceQuery, List<CategoryPerformanceResponse>>
{
    public async ValueTask<Result<List<CategoryPerformanceResponse>>> Handle(
        GetCategoryPerformanceQuery query,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Staff)
            return Result.Failure<List<CategoryPerformanceResponse>>("Only staff can view analytics.", "Forbidden");

        var categories = await unitOfWork.Repository<Category>()
            .GetQueryable()
            .ToListAsync(cancellationToken);

        // productId -> its categoryIds
        var productCategoryLinks = await unitOfWork.Repository<ProductCategory>()
            .GetQueryable()
            .ToListAsync(cancellationToken);

        // reservations reference gift items; gift items may reference a product
        var reservedProductIds = await unitOfWork.Repository<GiftItem>()
            .GetQueryable()
            .Where(g => g.ProductId != null)
            .Where(g => unitOfWork.Repository<Reservation>()
                .GetQueryable()
                .Select(r => r.GiftItemId)
                .Contains(g.Id))
            .Select(g => g.ProductId!.Value)
            .ToListAsync(cancellationToken);

        var result = categories
            .Select(c =>
            {
                var productIdsInCategory = productCategoryLinks
                    .Where(pc => pc.CategoryId == c.Id)
                    .Select(pc => pc.ProductId)
                    .ToList();

                var reservationCount = reservedProductIds
                    .Count(pid => productIdsInCategory.Contains(pid));

                return new CategoryPerformanceResponse(
                    c.Id,
                    c.Name,
                    productIdsInCategory.Count,
                    reservationCount);
            })
            .OrderByDescending(x => x.ReservationCount)
            .ToList();

        return Result.Success(result);
    }
}
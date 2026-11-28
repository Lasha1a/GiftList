using GiftList.Application.Features.Products.Dtos;
using GiftList.Domain.Entities.ContextDb.Vendors;

namespace GiftList.Application.Features.Products.Queries;

public sealed class GetMyProductsQuery : GridQueryBase, IRequest<GridResponse<ProductResponse>>;

public sealed class GetMyProductsQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetMyProductsQuery, GridResponse<ProductResponse>>
{
    public async ValueTask<Result<GridResponse<ProductResponse>>> Handle(
        GetMyProductsQuery query,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Vendor)
            return Result.Failure<GridResponse<ProductResponse>>("Only vendors can view their products.", "Forbidden");

        var vendorId = userContext.Id;

        var productsQuery = unitOfWork.Repository<Product>()
            .GetQueryable()
            .Where(p => p.VendorId == vendorId);

        var totalCount = await productsQuery.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        var products = await productsQuery
            .OrderByDescending(p => p.CreatedAt)
            .Skip(query.PageIndex * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        var categoryLinks = await unitOfWork.Repository<ProductCategory>()
            .GetQueryable()
            .Where(pc => products.Select(p => p.Id).Contains(pc.ProductId))
            .ToListAsync(cancellationToken);

        var vendor = await unitOfWork.Repository<Vendor>()
            .GetQueryable()
            .FirstOrDefaultAsync(v => v.Id == vendorId, cancellationToken);

        var items = products.Select(p => new ProductResponse(
                p.Id,
                p.VendorId,
                vendor?.DisplayName ?? string.Empty,
                p.Name,
                p.Description,
                p.Price,
                p.ImageUrl,
                p.StockQuantity,
                p.Status.ToString(),
                categoryLinks
                    .Where(cl => cl.ProductId == p.Id)
                    .Select(cl => cl.CategoryId)
                    .ToList()))
            .ToList();

        return Result.Success(new GridResponse<ProductResponse>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = query.PageIndex,
            PageSize = query.PageSize,
            TotalPages = totalPages
        });
    }
}
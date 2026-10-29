using GiftList.Application.Features.Products.Dtos;
using GiftList.Domain.Entities.ContextDb.Products.Enums;
using GiftList.Domain.Entities.ContextDb.Vendors;
using GiftList.Domain.Entities.ContextDb.Vendors.Enums;

namespace GiftList.Application.Features.Products.Queries;

public sealed class BrowseProductsQuery : GridQueryBase, IRequest<GridResponse<ProductResponse>>
{
    public Guid? CategoryId { get; init; }
    public string? Search { get; init; }
}

public sealed class BrowseProductsQueryHandler(
    IUnitOfWork unitOfWork)
    : IRequestHandler<BrowseProductsQuery, GridResponse<ProductResponse>>
{
    public async ValueTask<Result<GridResponse<ProductResponse>>> Handle(
        BrowseProductsQuery query,
        CancellationToken cancellationToken)
    {
        var productsQuery = unitOfWork.Repository<Product>()
            .GetQueryable()
            .Where(p => p.Status == ProductStatus.Published)
            .Where(p => unitOfWork.Repository<Vendor>()
                .GetQueryable()
                .Any(v => v.Id == p.VendorId && v.Status == VendorStatus.Active))
            .Where(p => query.Search == null || p.Name.Contains(query.Search));

        if (query.CategoryId is not null)
        {
            productsQuery = productsQuery.Where(p =>
                unitOfWork.Repository<ProductCategory>()
                    .GetQueryable()
                    .Where(pc => pc.CategoryId == query.CategoryId)
                    .Select(pc => pc.ProductId)
                    .Contains(p.Id));
        }

        var totalCount = await productsQuery.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        var products = await productsQuery
            .OrderByDescending(p => p.CreatedAt)
            .Skip(query.PageIndex * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        var vendors = await unitOfWork.Repository<Vendor>()
            .GetQueryable()
            .Where(v => products.Select(p => p.VendorId).Contains(v.Id))
            .ToDictionaryAsync(v => v.Id, v => v.DisplayName, cancellationToken);

        var categoryLinks = await unitOfWork.Repository<ProductCategory>()
            .GetQueryable()
            .Where(pc => products.Select(p => p.Id).Contains(pc.ProductId))
            .ToListAsync(cancellationToken);

        var items = products.Select(p => new ProductResponse(
                p.Id,
                p.VendorId,
                vendors.GetValueOrDefault(p.VendorId, string.Empty),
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
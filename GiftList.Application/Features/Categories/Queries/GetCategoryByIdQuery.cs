using GiftList.Application.Features.Categories.Dtos;
using GiftList.Domain.Entities.ContextDb.Products.Enums;
using GiftList.Domain.Entities.ContextDb.Vendors;
using GiftList.Domain.Entities.ContextDb.Vendors.Enums;

namespace GiftList.Application.Features.Categories.Queries;

public sealed record GetCategoryByIdQuery(Guid CategoryId) : IRequest<CategoryWithProductsResponse>;

public sealed class GetCategoryByIdQueryHandler(
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetCategoryByIdQuery, CategoryWithProductsResponse>
{
    public async ValueTask<Result<CategoryWithProductsResponse>> Handle(
        GetCategoryByIdQuery query,
        CancellationToken cancellationToken)
    {
        var category = await unitOfWork.Repository<Category>()
            .GetQueryable()
            .FirstOrDefaultAsync(c => c.Id == query.CategoryId, cancellationToken);

        if (category is null)
            return Result.Failure<CategoryWithProductsResponse>("Category not found.", "NotFound");

        var products = await unitOfWork.Repository<Product>()
            .GetQueryable()
            .Where(p => p.Status == ProductStatus.Published)
            .Where(p => unitOfWork.Repository<Vendor>()
                .GetQueryable()
                .Any(v => v.Id == p.VendorId && v.Status == VendorStatus.Active))
            .Where(p => unitOfWork.Repository<ProductCategory>()
                .GetQueryable()
                .Where(pc => pc.CategoryId == query.CategoryId)
                .Select(pc => pc.ProductId)
                .Contains(p.Id))
            .Select(p => new CategoryProductResponse(
                p.Id,
                p.Name,
                p.Price,
                p.ImageUrl))
            .ToListAsync(cancellationToken);

        return Result.Success(new CategoryWithProductsResponse(
            category.Id,
            category.Name,
            category.Slug,
            products));
    }
}
using GiftList.Application.Common.Abstractions.AICatalog;

namespace GiftList.Application.Features.AiCatalog.Queries;

public sealed class BrowseScrapedProductsQuery : GridQueryBase, IRequest<GridResponse<ScrapedProductResponse>>
{
    public string? Store { get; init; }
    public string? Search { get; init; }
}

public sealed record ScrapedProductResponse(
    int Id,
    string StoreName,
    string Name,
    string? Description,
    string? Category,
    decimal? Price,
    string? ImageUrl,
    string? SourceUrl,
    bool InStock);

public sealed class BrowseScrapedProductsQueryHandler(
    IAiCatalogReader catalog)
    : IRequestHandler<BrowseScrapedProductsQuery, GridResponse<ScrapedProductResponse>>
{
    public async ValueTask<Result<GridResponse<ScrapedProductResponse>>> Handle(
        BrowseScrapedProductsQuery query,
        CancellationToken cancellationToken)
    {
        var productsQuery = catalog.Products
            .Where(p => string.IsNullOrEmpty(query.Store) || p.StoreName == query.Store)
            .Where(p => string.IsNullOrEmpty(query.Search) || p.Name.ToLower().Contains(query.Search.ToLower()));

        var totalCount = await productsQuery.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        var products = await productsQuery
            .OrderBy(p => p.Id)
            .Skip(query.PageIndex * query.PageSize)
            .Take(query.PageSize)
            .Select(p => new ScrapedProductResponse(
                p.Id,
                p.StoreName,
                p.Name,
                p.Description,
                p.Category,
                p.Price,
                p.ImageUrl,
                p.SourceUrl,
                p.InStock))
            .ToListAsync(cancellationToken);

        return Result.Success(new GridResponse<ScrapedProductResponse>
        {
            Items = products,
            TotalCount = totalCount,
            PageIndex = query.PageIndex,
            PageSize = query.PageSize,
            TotalPages = totalPages
        });
    }
}
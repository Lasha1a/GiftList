using GiftList.Application.Common.Abstractions.AICatalog;

namespace GiftList.Application.Features.AiCatalog.Queries;

public sealed record GetStoresQuery : IRequest<List<StoreResponse>>;

public sealed record StoreResponse(
    int Id,
    string StoreName,
    string? DisplayName,
    string? LogoUrl,
    string? WebsiteUrl,
    string? Currency);

public sealed class GetStoresQueryHandler(
    IAiCatalogReader catalog)
    : IRequestHandler<GetStoresQuery, List<StoreResponse>>
{
    public async ValueTask<Result<List<StoreResponse>>> Handle(
        GetStoresQuery query,
        CancellationToken cancellationToken)
    {
        var stores = await catalog.Stores
            .Where(s => s.IsActive)
            .OrderBy(s => s.DisplayName)
            .Select(s => new StoreResponse(
                s.Id,
                s.StoreName,
                s.DisplayName,
                s.LogoUrl,
                s.WebsiteUrl,
                s.Currency))
            .ToListAsync(cancellationToken);

        return Result.Success(stores);
    }
}
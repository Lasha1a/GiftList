using GiftList.Application.Common.Abstractions.AICatalog;
using GiftList.Domain.Entities.ContextDb.AICatalog;
using GiftList.Persistence.DataBases.Context;

namespace GiftList.Persistence.Services;

public sealed class AiCatalogReader(AppDbContext dbContext) : IAiCatalogReader
{
    public IQueryable<ScrapedStore> Stores => dbContext.ScrapedStores.AsNoTracking(); // no tracking cuz they are read-only
    public IQueryable<ScrapedProduct> Products => dbContext.ScrapedProducts.AsNoTracking();
}
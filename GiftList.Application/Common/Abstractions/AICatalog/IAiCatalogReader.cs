using GiftList.Domain.Entities.ContextDb.AICatalog;

namespace GiftList.Application.Common.Abstractions.AICatalog;

public interface IAiCatalogReader
{
    IQueryable<ScrapedStore> Stores { get; }
    IQueryable<ScrapedProduct> Products { get; }
}
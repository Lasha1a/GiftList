namespace GiftList.Domain.Entities.ContextDb.AICatalog;

public class ScrapedProduct
{
    public int Id { get; init; }
    public string StoreName { get; init; } = string.Empty;
    public string? ExternalId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Category { get; init; }
    public decimal? Price { get; init; }
    public string? ImageUrl { get; init; }
    public string? SourceUrl { get; init; }
    public bool InStock { get; init; }
    public int? StoreId { get; init; }
    public Guid? VendorId { get; init; }
    // embedding, content_hash, created_at, updated_at — intentionally NOT mapped
}
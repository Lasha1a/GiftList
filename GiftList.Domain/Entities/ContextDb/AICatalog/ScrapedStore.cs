namespace GiftList.Domain.Entities.ContextDb.AICatalog;

public class ScrapedStore
{
    public int Id { get; init; }
    public string StoreName { get; init; } = string.Empty;
    public string? DisplayName { get; init; }
    public string? LogoUrl { get; init; }
    public string? WebsiteUrl { get; init; }
    public string? Currency { get; init; }
    public bool IsActive { get; init; }
}
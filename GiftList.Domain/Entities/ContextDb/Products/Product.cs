using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.Products.Enums;

namespace GiftList.Domain.Entities.ContextDb.Products;

public class Product : AuditableEntity
{
    public Guid VendorId { get; private set; }          // owner — vendor-only write, public read
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public string? ImageUrl { get; private set; }
    public int StockQuantity { get; private set; }
    public ProductStatus Status { get; private set; } = ProductStatus.Draft;

    public Product() { }

    public Product(
        Guid vendorId,
        string name,
        string? description,
        decimal price,
        string? imageUrl,
        int stockQuantity)
    {
        VendorId = vendorId;
        Name = name;
        Description = description;
        Price = price;
        ImageUrl = imageUrl;
        StockQuantity = stockQuantity;
    }

    public void UpdateDetails(
        string? name,
        string? description,
        decimal? price,
        string? imageUrl,
        string modifiedBy,
        string? ipAddress)
    {
        Name = name ?? Name;
        Description = description ?? Description;
        Price = price ?? Price;
        ImageUrl = imageUrl ?? ImageUrl;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void AdjustStock(int stockQuantity, string modifiedBy, string? ipAddress)
    {
        StockQuantity = stockQuantity;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void Publish(string modifiedBy, string? ipAddress)
    {
        Status = ProductStatus.Published;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void Unlist(string modifiedBy, string? ipAddress)
    {
        Status = ProductStatus.Unlisted;
        SetModificationTracking(modifiedBy, ipAddress);
    }
}
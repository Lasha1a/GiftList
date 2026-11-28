using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.GiftItems.Enums;

namespace GiftList.Domain.Entities.ContextDb.GiftItems;

public class GiftItem : AuditableEntity
{
    public Guid GiftListId { get; private set; }
    public Guid? ProductId { get; private set; }        // links to a vendor Product (null = free-form)

    // snapshot — pre-filled from Product, but user-editable before add
    public string Name { get; private set; } = string.Empty;
    public string? ImageUrl { get; private set; }
    public decimal? Price { get; private set; }
    public string? VendorName { get; private set; }
    public string? ProductUrl { get; private set; }     // external "Link" field

    public int Quantity { get; private set; } = 1;
    public bool IsMostWanted { get; private set; }
    public GiftItemStatus Status { get; private set; } = GiftItemStatus.Available;

    public GiftItem() { }

    public GiftItem(
        Guid giftListId,
        Guid? productId,
        string name,
        string? imageUrl,
        decimal? price,
        string? vendorName,
        string? productUrl,
        int quantity,
        bool isMostWanted)
    {
        GiftListId = giftListId;
        ProductId = productId;
        Name = name;
        ImageUrl = imageUrl;
        Price = price;
        VendorName = vendorName;
        ProductUrl = productUrl;
        Quantity = quantity;
        IsMostWanted = isMostWanted;
    }

    public void UpdateDetails(
        string? name,
        decimal? price,
        string? imageUrl,
        string? productUrl,
        int? quantity,
        bool? isMostWanted,
        string modifiedBy,
        string? ipAddress)
    {
        Name = name ?? Name;
        Price = price ?? Price;
        ImageUrl = imageUrl ?? ImageUrl;
        ProductUrl = productUrl ?? ProductUrl;
        Quantity = quantity ?? Quantity;
        IsMostWanted = isMostWanted ?? IsMostWanted;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void MarkReserved(string modifiedBy, string? ipAddress)
    {
        Status = GiftItemStatus.Reserved;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void MarkPurchased(string modifiedBy, string? ipAddress)
    {
        Status = GiftItemStatus.Purchased;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void MarkAvailable(string modifiedBy, string? ipAddress)
    {
        Status = GiftItemStatus.Available;
        SetModificationTracking(modifiedBy, ipAddress);
    }
}
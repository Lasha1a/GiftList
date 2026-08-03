using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.GiftItems.Enums;

namespace GiftList.Domain.Entities.ContextDb.GiftItems;

public class GiftItem : AuditableEntity
{
    public Guid GiftListId { get; private set; }
    public Guid? ProductId { get; private set; }        // links to a vendor Product (null = free-form)

    // snapshot at add-time so the list stays stable if the vendor edits/deletes later
    public string Name { get; private set; } = string.Empty;
    public string? ImageUrl { get; private set; }
    public decimal? Price { get; private set; }
    public string? VendorName { get; private set; }  

    public int Quantity { get; private set; } = 1;
    public GiftItemStatus Status { get; private set; } = GiftItemStatus.Available;

    public GiftItem() { }

    public GiftItem(
        Guid giftListId,
        Guid? productId,
        string name,
        string? imageUrl,
        decimal? price,
        string? vendorName,
        int quantity = 1)
    {
        GiftListId = giftListId;
        ProductId = productId;
        Name = name;
        ImageUrl = imageUrl;
        Price = price;
        VendorName = vendorName;
        Quantity = quantity;
    }

    public void UpdateDetails(string? name, int? quantity, string modifiedBy, string? ipAddress)
    {
        Name = name ?? Name;
        Quantity = quantity ?? Quantity;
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
using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.PromoCodes.Enums;

namespace GiftList.Domain.Entities.ContextDb.PromoCodes;

public class PromoCode : AuditableEntity
{
    public Guid VendorId { get; private set; }          // vendor who owns/created it
    public string Code { get; private set; } = string.Empty;
    public DiscountType DiscountType { get; private set; }
    public decimal DiscountValue { get; private set; }  // % or fixed amount depending on type
    public DateTimeOffset? StartsAt { get; private set; }
    public DateTimeOffset? EndsAt { get; private set; }
    public int? MaxUses { get; private set; }
    public int TimesUsed { get; private set; }
    public bool IsActive { get; private set; } = true;

    public PromoCode() { }

    public PromoCode(
        Guid vendorId,
        string code,
        DiscountType discountType,
        decimal discountValue,
        DateTimeOffset? startsAt,
        DateTimeOffset? endsAt,
        int? maxUses)
    {
        VendorId = vendorId;
        Code = code;
        DiscountType = discountType;
        DiscountValue = discountValue;
        StartsAt = startsAt;
        EndsAt = endsAt;
        MaxUses = maxUses;
    }

    public void IncrementUsage()
    {
        TimesUsed++;
    }

    public void Deactivate(string modifiedBy, string? ipAddress)
    {
        IsActive = false;
        SetModificationTracking(modifiedBy, ipAddress);
    }
}
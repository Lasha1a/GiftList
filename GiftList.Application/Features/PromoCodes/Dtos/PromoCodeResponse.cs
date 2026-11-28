namespace GiftList.Application.Features.PromoCodes.Dtos;

public sealed record PromoCodeResponse(
    Guid Id,
    Guid VendorId,
    string Code,
    string DiscountType,
    decimal DiscountValue,
    DateTimeOffset? StartsAt,
    DateTimeOffset? EndsAt,
    int? MaxUses,
    int TimesUsed,
    bool IsActive);
using GiftList.Domain.Entities.ContextDb.PromoCodes;

namespace GiftList.Application.Features.PromoCodes.Queries;

public sealed record ValidatePromoCodeQuery(Guid VendorId, string Code) : IRequest<PromoValidationResponse>;

public sealed record PromoValidationResponse(
    bool IsValid,
    string? DiscountType,
    decimal? DiscountValue,
    string? Reason);

public sealed class ValidatePromoCodeQueryHandler(
    IUnitOfWork unitOfWork)
    : IRequestHandler<ValidatePromoCodeQuery, PromoValidationResponse>
{
    public async ValueTask<Result<PromoValidationResponse>> Handle(
        ValidatePromoCodeQuery query,
        CancellationToken cancellationToken)
    {
        var promo = await unitOfWork.Repository<PromoCode>()
            .GetQueryable()
            .FirstOrDefaultAsync(p => p.VendorId == query.VendorId && p.Code == query.Code, cancellationToken);

        if (promo is null)
            return Result.Success(new PromoValidationResponse(false, null, null, "Code not found."));

        var now = DateTimeOffset.UtcNow;

        if (!promo.IsActive)
            return Result.Success(new PromoValidationResponse(false, null, null, "Code is inactive."));

        if (promo.StartsAt is not null && now < promo.StartsAt)
            return Result.Success(new PromoValidationResponse(false, null, null, "Code is not yet active."));

        if (promo.EndsAt is not null && now > promo.EndsAt)
            return Result.Success(new PromoValidationResponse(false, null, null, "Code has expired."));

        if (promo.MaxUses is not null && promo.TimesUsed >= promo.MaxUses)
            return Result.Success(new PromoValidationResponse(false, null, null, "Code usage limit reached."));

        return Result.Success(new PromoValidationResponse(
            true,
            promo.DiscountType.ToString(),
            promo.DiscountValue,
            null));
    }
}
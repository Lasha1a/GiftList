using GiftList.Application.Features.PromoCodes.Dtos;
using GiftList.Domain.Entities.ContextDb.PromoCodes;

namespace GiftList.Application.Features.PromoCodes.Queries;

public sealed record GetMyPromoCodesQuery : IRequest<List<PromoCodeResponse>>;

public sealed class GetMyPromoCodesQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetMyPromoCodesQuery, List<PromoCodeResponse>>
{
    public async ValueTask<Result<List<PromoCodeResponse>>> Handle(
        GetMyPromoCodesQuery query,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Vendor)
            return Result.Failure<List<PromoCodeResponse>>("Only vendors can view their promo codes.", "Forbidden");

        var promos = await unitOfWork.Repository<PromoCode>()
            .GetQueryable()
            .Where(p => p.VendorId == userContext.Id)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PromoCodeResponse(
                p.Id,
                p.VendorId,
                p.Code,
                p.DiscountType.ToString(),
                p.DiscountValue,
                p.StartsAt,
                p.EndsAt,
                p.MaxUses,
                p.TimesUsed,
                p.IsActive))
            .ToListAsync(cancellationToken);

        return Result.Success(promos);
    }
}
using GiftList.Domain.Entities.ContextDb.PromoCodes;

namespace GiftList.Application.Features.PromoCodes.Commands;

public sealed record DeactivatePromoCodeCommand(Guid PromoCodeId) : IRequest<Unit>;

public sealed class DeactivatePromoCodeCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<DeactivatePromoCodeCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        DeactivatePromoCodeCommand command,
        CancellationToken cancellationToken)
    {
        var promo = await unitOfWork.Repository<PromoCode>()
            .GetQueryable()
            .FirstOrDefaultAsync(p => p.Id == command.PromoCodeId, cancellationToken);

        if (promo is null)
            return Result.Failure<Unit>("Promo code not found.", "NotFound");

        if (userContext.Type != IdentityType.Vendor || promo.VendorId != userContext.Id)
            return Result.Failure<Unit>("You can only manage your own promo codes.", "Forbidden");

        promo.Deactivate(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<PromoCode>().UpdateAsync(promo, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
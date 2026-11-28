using GiftList.Domain.Entities.ContextDb.PromoCodes;
using GiftList.Domain.Entities.ContextDb.PromoCodes.Enums;

namespace GiftList.Application.Features.PromoCodes.Commands;

public sealed record CreatePromoCodeCommand(
    string Code,
    DiscountType DiscountType,
    decimal DiscountValue,
    DateTimeOffset? StartsAt,
    DateTimeOffset? EndsAt,
    int? MaxUses) : IRequest<Guid>;

public sealed class CreatePromoCodeCommandValidator : AbstractValidator<CreatePromoCodeCommand>
{
    public CreatePromoCodeCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.DiscountType).IsInEnum();
        RuleFor(x => x.DiscountValue).GreaterThan(0);
        RuleFor(x => x.DiscountValue)
            .LessThanOrEqualTo(100)
            .When(x => x.DiscountType == DiscountType.Percentage)
            .WithMessage("Percentage discount cannot exceed 100.");
        RuleFor(x => x.MaxUses).GreaterThan(0).When(x => x.MaxUses.HasValue);
    }
}

public sealed class CreatePromoCodeCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<CreatePromoCodeCommand, Guid>
{
    public async ValueTask<Result<Guid>> Handle(
        CreatePromoCodeCommand command,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Vendor)
            return Result.Failure<Guid>("Only vendors can create promo codes.", "Forbidden");

        var vendorId = userContext.Id;

        var codeTaken = await unitOfWork.Repository<PromoCode>()
            .GetQueryable()
            .AnyAsync(p => p.VendorId == vendorId && p.Code == command.Code, cancellationToken);

        if (codeTaken)
            return Result.Failure<Guid>("You already have a promo code with this code.", "Conflict");

        var promo = new PromoCode(
            vendorId: vendorId,
            code: command.Code,
            discountType: command.DiscountType,
            discountValue: command.DiscountValue,
            startsAt: command.StartsAt,
            endsAt: command.EndsAt,
            maxUses: command.MaxUses);

        promo.SetCreationTracking(vendorId.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<PromoCode>().AddAsync(promo, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(promo.Id);
    }
}
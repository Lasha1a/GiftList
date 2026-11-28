using GiftList.Domain.Entities.ContextDb.Products.Enums;
using GiftList.Domain.Entities.ContextDb.Vendors;
using GiftList.Domain.Entities.ContextDb.Vendors.Enums;

namespace GiftList.Application.Features.GiftItems.Commands;

public sealed record AddGiftItemCommand(
    Guid GiftListId,
    Guid? ProductId,
    string Name,
    string? ImageUrl,
    decimal? Price,
    string? ProductUrl,
    int Quantity,
    bool IsMostWanted) : IRequest<Guid>;

public sealed class AddGiftItemCommandValidator : AbstractValidator<AddGiftItemCommand>
{
    public AddGiftItemCommandValidator()
    {
        RuleFor(x => x.GiftListId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0).When(x => x.Price.HasValue);
    }
}

public sealed class AddGiftItemCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<AddGiftItemCommand, Guid>
{
    public async ValueTask<Result<Guid>> Handle(
        AddGiftItemCommand command,
        CancellationToken cancellationToken)
    {
        var giftList = await unitOfWork.Repository<GiftListEntity>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == command.GiftListId, cancellationToken);

        if (giftList is null)
            return Result.Failure<Guid>("List not found.", "NotFound");

        if (userContext.Type != IdentityType.User || giftList.OwnerId != userContext.Id)
            return Result.Failure<Guid>("You can only add items to your own lists.", "Forbidden");

        string? vendorName = null;
        if (command.ProductId is not null)
        {
            var product = await unitOfWork.Repository<Product>()
                .GetQueryable()
                .FirstOrDefaultAsync(p => p.Id == command.ProductId, cancellationToken);

            if (product is null)
                return Result.Failure<Guid>("Referenced product not found.", "NotFound");

            var vendor = await unitOfWork.Repository<Vendor>()
                .GetQueryable()
                .FirstOrDefaultAsync(v => v.Id == product.VendorId, cancellationToken);

            // Same visibility rule as the public catalog: published product from an active vendor
            if (product.Status != ProductStatus.Published || vendor?.Status != VendorStatus.Active)
                return Result.Failure<Guid>("Referenced product not found.", "NotFound");

            vendorName = vendor?.DisplayName;
        }

        var giftItem = new GiftItem(
            giftListId: command.GiftListId,
            productId: command.ProductId,
            name: command.Name,
            imageUrl: command.ImageUrl,
            price: command.Price,
            vendorName: vendorName,
            productUrl: command.ProductUrl,
            quantity: command.Quantity,
            isMostWanted: command.IsMostWanted);

        giftItem.SetCreationTracking(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<GiftItem>().AddAsync(giftItem, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(giftItem.Id);
    }
}
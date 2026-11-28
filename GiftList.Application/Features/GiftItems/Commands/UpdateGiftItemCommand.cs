namespace GiftList.Application.Features.GiftItems.Commands;

public sealed record UpdateGiftItemCommand(
    Guid GiftItemId,
    string? Name,
    decimal? Price,
    string? ImageUrl,
    string? ProductUrl,
    int? Quantity,
    bool? IsMostWanted) : IRequest<Unit>;

public sealed class UpdateGiftItemCommandValidator : AbstractValidator<UpdateGiftItemCommand>
{
    public UpdateGiftItemCommandValidator()
    {
        RuleFor(x => x.GiftItemId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0).When(x => x.Quantity.HasValue);
    }
}

public sealed class UpdateGiftItemCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<UpdateGiftItemCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        UpdateGiftItemCommand command,
        CancellationToken cancellationToken)
    {
        var giftItem = await unitOfWork.Repository<GiftItem>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == command.GiftItemId, cancellationToken);

        if (giftItem is null)
            return Result.Failure<Unit>("Item not found.", "NotFound");

        var giftList = await unitOfWork.Repository<GiftListEntity>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == giftItem.GiftListId, cancellationToken);

        if (giftList is null || userContext.Type != IdentityType.User || giftList.OwnerId != userContext.Id)
            return Result.Failure<Unit>("You can only edit items on your own lists.", "Forbidden");

        giftItem.UpdateDetails(
            command.Name,
            command.Price,
            command.ImageUrl,
            command.ProductUrl,
            command.Quantity,
            command.IsMostWanted,
            userContext.Id.ToString(),
            userContext.IpAddress);

        await unitOfWork.Repository<GiftItem>().UpdateAsync(giftItem, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
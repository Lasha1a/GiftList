namespace GiftList.Application.Features.GiftItems.Commands;

public sealed record RemoveGiftItemCommand(Guid GiftItemId) : IRequest<Unit>;

public sealed class RemoveGiftItemCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<RemoveGiftItemCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        RemoveGiftItemCommand command,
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
            return Result.Failure<Unit>("You can only remove items from your own lists.", "Forbidden");

        giftItem.SetDeletionTracking(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<GiftItem>().UpdateAsync(giftItem, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
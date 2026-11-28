namespace GiftList.Application.Features.GiftLists.Commands;

public sealed record DeleteGiftListCommand(Guid GiftListId) : IRequest<Unit>;

public sealed class DeleteGiftListCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<DeleteGiftListCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        DeleteGiftListCommand command,
        CancellationToken cancellationToken)
    {
        var giftList = await unitOfWork.Repository<GiftListEntity>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == command.GiftListId, cancellationToken);

        if (giftList is null)
            return Result.Failure<Unit>("List not found.", "NotFound");

        if (userContext.Type != IdentityType.User || giftList.OwnerId != userContext.Id)
            return Result.Failure<Unit>("You can only delete your own lists.", "Forbidden");

        giftList.SetDeletionTracking(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<GiftListEntity>().UpdateAsync(giftList, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
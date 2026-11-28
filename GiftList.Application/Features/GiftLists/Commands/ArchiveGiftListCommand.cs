namespace GiftList.Application.Features.GiftLists.Commands;

public sealed record ArchiveGiftListCommand(Guid GiftListId) : IRequest<Unit>;

public sealed class ArchiveGiftListCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<ArchiveGiftListCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        ArchiveGiftListCommand command,
        CancellationToken cancellationToken)
    {
        var giftList = await unitOfWork.Repository<GiftListEntity>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == command.GiftListId, cancellationToken);

        if (giftList is null)
            return Result.Failure<Unit>("List not found.", "NotFound");

        if (userContext.Type != IdentityType.User || giftList.OwnerId != userContext.Id)
            return Result.Failure<Unit>("You can only archive your own lists.", "Forbidden");

        giftList.Archive(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<GiftListEntity>().UpdateAsync(giftList, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
namespace GiftList.Application.Features.GiftLists.Commands;

public sealed record UpdateGiftListCommand(
    Guid GiftListId,
    string? Title,
    EventType? EventType,
    DateOnly? EventDate) : IRequest<Unit>;

public sealed class UpdateGiftListCommandValidator : AbstractValidator<UpdateGiftListCommand>
{
    public UpdateGiftListCommandValidator()
    {
        RuleFor(x => x.GiftListId).NotEmpty();
        RuleFor(x => x.Title).MaximumLength(200).When(x => x.Title is not null);
    }
}

public sealed class UpdateGiftListCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<UpdateGiftListCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        UpdateGiftListCommand command,
        CancellationToken cancellationToken)
    {
        var giftList = await unitOfWork.Repository<GiftListEntity>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == command.GiftListId, cancellationToken);

        if (giftList is null)
            return Result.Failure<Unit>("List not found.", "NotFound");

        if (userContext.Type != IdentityType.User || giftList.OwnerId != userContext.Id)
            return Result.Failure<Unit>("You can only edit your own lists.", "Forbidden");

        giftList.UpdateDetails(command.Title, command.EventType, command.EventDate,
            userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<GiftListEntity>().UpdateAsync(giftList, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
namespace GiftList.Application.Features.GiftLists.Commands;

public sealed record CreateGiftListCommand(
    string Title,
    EventType EventType,
    ListType ListType,
    DateOnly? EventDate) : IRequest<Guid>;

public sealed class CreateGiftListCommandValidator : AbstractValidator<CreateGiftListCommand>
{
    public CreateGiftListCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EventType).IsInEnum().NotEqual(EventType.None);
        RuleFor(x => x.ListType).IsInEnum();
    }
}

public sealed class CreateGiftListCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<CreateGiftListCommand, Guid>
{
    public async ValueTask<Result<Guid>> Handle(
        CreateGiftListCommand command,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.User)
            return Result.Failure<Guid>("Only registered users can create lists.", "Forbidden");

        var giftList = new GiftListEntity(
            ownerId: userContext.Id,
            title: command.Title,
            eventType: command.EventType,
            listType: command.ListType,
            eventDate: command.EventDate);

        giftList.SetCreationTracking(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<GiftListEntity>().AddAsync(giftList, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(giftList.Id);
    }
}
using GiftList.Domain.Entities.ContextDb.Friendships;
using GiftList.Domain.Entities.ContextDb.Friendships.Enums;
using GiftList.Domain.Entities.ContextDb.Users;

namespace GiftList.Application.Features.Friendships.Commands;

public sealed record SendFriendRequestCommand(Guid AddresseeId) : IRequest<Guid>;

public sealed class SendFriendRequestCommandValidator : AbstractValidator<SendFriendRequestCommand>
{
    public SendFriendRequestCommandValidator()
    {
        RuleFor(x => x.AddresseeId).NotEmpty();
    }
}

public sealed class SendFriendRequestCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext,
    INotificationService notificationService)
    : IRequestHandler<SendFriendRequestCommand, Guid>
{
    public async ValueTask<Result<Guid>> Handle(
        SendFriendRequestCommand command,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.User)
            return Result.Failure<Guid>("Only registered users can send friend requests.", "Forbidden");

        var requesterId = userContext.Id;

        if (command.AddresseeId == requesterId)
            return Result.Failure<Guid>("You cannot add yourself.", "BadRequest");

        var addresseeExists = await unitOfWork.Repository<User>()
            .GetQueryable()
            .AnyAsync(u => u.Id == command.AddresseeId, cancellationToken);

        if (!addresseeExists)
            return Result.Failure<Guid>("User not found.", "NotFound");

        // check an existing relationship either direction
        var existing = await unitOfWork.Repository<Friendship>()
            .GetQueryable()
            .FirstOrDefaultAsync(f =>
                (f.RequesterId == requesterId && f.AddresseeId == command.AddresseeId) ||
                (f.RequesterId == command.AddresseeId && f.AddresseeId == requesterId),
                cancellationToken);

        if (existing is not null)
        {
            if (existing.Status == FriendshipStatus.Accepted)
                return Result.Failure<Guid>("You are already friends.", "Conflict");
            if (existing.Status == FriendshipStatus.Pending)
                return Result.Failure<Guid>("A request already exists.", "Conflict");
        }

        var friendship = new Friendship(requesterId, command.AddresseeId);
        friendship.SetCreationTracking(requesterId.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<Friendship>().AddAsync(friendship, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        var requester = await unitOfWork.Repository<User>()
            .GetQueryable()
            .FirstOrDefaultAsync(u => u.Id == requesterId, cancellationToken);

        await notificationService.NotifyAsync(
            command.AddresseeId,
            NotificationType.FriendRequest,
            "New friend request",
            $"{requester?.FirstName} {requester?.LastName} sent you a friend request.",
            friendship.Id,
            alsoEmail: false,
            cancellationToken);

        return Result.Success(friendship.Id);
    }
}
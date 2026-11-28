using GiftList.Domain.Entities.ContextDb.Users;

namespace GiftList.Application.Features.Groups.Commands;

public sealed record JoinGroupCommand(string JoinCode, GroupMemberRole Role) : IRequest<Guid>;

public sealed class JoinGroupCommandValidator : AbstractValidator<JoinGroupCommand>
{
    public JoinGroupCommandValidator()
    {
        RuleFor(x => x.JoinCode).NotEmpty();
        RuleFor(x => x.Role).IsInEnum();
    }
}

public sealed class JoinGroupCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext,
    INotificationService notificationService)
    : IRequestHandler<JoinGroupCommand, Guid>
{
    public async ValueTask<Result<Guid>> Handle(
        JoinGroupCommand command,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.User)
            return Result.Failure<Guid>("Only registered users can join groups.", "Forbidden");

        var group = await unitOfWork.Repository<Group>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.JoinCode == command.JoinCode && g.IsJoinCodeActive, cancellationToken);

        if (group is null)
            return Result.Failure<Guid>("Invalid or inactive join code.", "NotFound");

        var alreadyMember = await unitOfWork.Repository<GroupMember>()
            .GetQueryable()
            .AnyAsync(m => m.GroupId == group.Id && m.UserId == userContext.Id, cancellationToken);

        if (alreadyMember)
            return Result.Failure<Guid>("You are already a member of this group.", "Conflict");

        var role = command.Role == GroupMemberRole.Owner ? GroupMemberRole.Member : command.Role;

        var member = new GroupMember(group.Id, userContext.Id, role);
        member.SetCreationTracking(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<GroupMember>().AddAsync(member, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        var joiner = await unitOfWork.Repository<User>()
            .GetQueryable()
            .FirstOrDefaultAsync(u => u.Id == userContext.Id, cancellationToken);

        if (group.OwnerId != userContext.Id)
        {
            await notificationService.NotifyAsync(
                group.OwnerId,
                NotificationType.GroupJoined,
                "Someone joined your group",
                $"{joiner?.FirstName} {joiner?.LastName} joined \"{group.Name}\".",
                group.Id,
                alsoEmail: false,
                cancellationToken);
        }

        return Result.Success(group.Id);
    }
}
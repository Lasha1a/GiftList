namespace GiftList.Application.Features.Groups.Commands;

public sealed record LeaveGroupCommand(Guid GroupId) : IRequest<Unit>;

public sealed class LeaveGroupCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<LeaveGroupCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        LeaveGroupCommand command,
        CancellationToken cancellationToken)
    {
        var member = await unitOfWork.Repository<GroupMember>()
            .GetQueryable()
            .FirstOrDefaultAsync(m => m.GroupId == command.GroupId && m.UserId == userContext.Id, cancellationToken);

        if (member is null)
            return Result.Failure<Unit>("You are not a member of this group.", "NotFound");

        if (member.Role == GroupMemberRole.Owner)
            return Result.Failure<Unit>("The owner cannot leave the group.", "BadRequest");

        member.SetDeletionTracking(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<GroupMember>().UpdateAsync(member, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
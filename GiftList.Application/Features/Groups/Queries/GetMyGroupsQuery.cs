namespace GiftList.Application.Features.Groups.Queries;

public sealed record GetMyGroupsQuery : IRequest<List<GroupSummaryResponse>>;

public sealed record GroupSummaryResponse(
    Guid Id,
    string Name,
    Guid OwnerId,
    string MyRole);

public sealed class GetMyGroupsQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetMyGroupsQuery, List<GroupSummaryResponse>>
{
    public async ValueTask<Result<List<GroupSummaryResponse>>> Handle(
        GetMyGroupsQuery query,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.User)
            return Result.Failure<List<GroupSummaryResponse>>("Only registered users have groups.", "Forbidden");

        var myId = userContext.Id;

        var groups = await unitOfWork.Repository<GroupMember>()
            .GetQueryable()
            .Where(m => m.UserId == myId)
            .Join(
                unitOfWork.Repository<Group>().GetQueryable(),
                m => m.GroupId,
                g => g.Id,
                (m, g) => new GroupSummaryResponse(
                    g.Id,
                    g.Name,
                    g.OwnerId,
                    m.Role.ToString()))
            .ToListAsync(cancellationToken);

        return Result.Success(groups);
    }
}
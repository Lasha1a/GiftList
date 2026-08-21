using GiftList.Domain.Entities.ContextDb.Users;

namespace GiftList.Application.Features.Groups.Queries;


public sealed record GetGroupByIdQuery(Guid GroupId) : IRequest<GroupDetailResponse>;

public sealed record GroupDetailResponse(
    Guid Id,
    string Name,
    string JoinCode,
    Guid OwnerId,
    List<GroupMemberResponse> Members,
    List<GroupListResponse> Lists);

public sealed record GroupMemberResponse(
    Guid UserId,
    string FirstName,
    string LastName,
    string Role);

public sealed record GroupListResponse(
    Guid GiftListId,
    string Title,
    string EventType,
    Guid OwnerId);

public sealed class GetGroupByIdQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetGroupByIdQuery, GroupDetailResponse>
{
    public async ValueTask<Result<GroupDetailResponse>> Handle(
        GetGroupByIdQuery query,
        CancellationToken cancellationToken)
    {
        var group = await unitOfWork.Repository<Group>()
            .GetQueryable()
            .FirstOrDefaultAsync(g => g.Id == query.GroupId, cancellationToken);

        if (group is null)
            return Result.Failure<GroupDetailResponse>("Group not found.", "NotFound");

        // must be a member to view
        var isMember = await unitOfWork.Repository<GroupMember>()
            .GetQueryable()
            .AnyAsync(m => m.GroupId == group.Id && m.UserId == userContext.Id, cancellationToken);

        if (!isMember)
            return Result.Failure<GroupDetailResponse>("You are not a member of this group.", "Forbidden");

        var members = await unitOfWork.Repository<GroupMember>()
            .GetQueryable()
            .Where(m => m.GroupId == group.Id)
            .Join(
                unitOfWork.Repository<User>().GetQueryable(),
                m => m.UserId,
                u => u.Id,
                (m, u) => new GroupMemberResponse(
                    u.Id,
                    u.FirstName,
                    u.LastName,
                    m.Role.ToString()))
            .ToListAsync(cancellationToken);

        var lists = await unitOfWork.Repository<GiftListEntity>()
            .GetQueryable()
            .Where(l => l.GroupId == group.Id)
            .Select(l => new GroupListResponse(
                l.Id,
                l.Title,
                l.EventType.ToString(),
                l.OwnerId))
            .ToListAsync(cancellationToken);

        return Result.Success(new GroupDetailResponse(
            group.Id,
            group.Name,
            group.JoinCode,
            group.OwnerId,
            members,
            lists));
    }
}
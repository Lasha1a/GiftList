namespace GiftList.Application.Features.AdminFeatures.Analytics.Queries;

public sealed record GetInactiveListsQuery(int InactiveDays = 30) : IRequest<List<InactiveListResponse>>;

public sealed record InactiveListResponse(
    Guid GiftListId,
    string Title,
    Guid OwnerId,
    DateTimeOffset LastActivity,
    int ItemCount);

public sealed class GetInactiveListsQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetInactiveListsQuery, List<InactiveListResponse>>
{
    public async ValueTask<Result<List<InactiveListResponse>>> Handle(
        GetInactiveListsQuery query,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Staff)
            return Result.Failure<List<InactiveListResponse>>("Only staff can view analytics.", "Forbidden");

        var cutoff = DateTimeOffset.UtcNow.AddDays(-query.InactiveDays);

        var lists = await unitOfWork.Repository<GiftListEntity>()
            .GetQueryable()
            .Where(l => l.Status == GiftListStatus.Active)
            .Where(l => (l.LastModifiedAt ?? l.CreatedAt) < cutoff)
            .ToListAsync(cancellationToken);

        var result = new List<InactiveListResponse>();

        foreach (var list in lists)
        {
            var itemCount = await unitOfWork.Repository<GiftItem>()
                .GetQueryable()
                .CountAsync(g => g.GiftListId == list.Id, cancellationToken);

            result.Add(new InactiveListResponse(
                list.Id,
                list.Title,
                list.OwnerId,
                list.LastModifiedAt ?? list.CreatedAt,
                itemCount));
        }

        return Result.Success(result
            .OrderBy(r => r.LastActivity)
            .ToList());
    }
}
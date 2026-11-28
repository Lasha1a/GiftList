namespace GiftList.Application.Features.Notifications.Queries;

public sealed record GetUnreadCountQuery : IRequest<int>;

public sealed class GetUnreadCountQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetUnreadCountQuery, int>
{
    public async ValueTask<Result<int>> Handle(
        GetUnreadCountQuery query,
        CancellationToken cancellationToken)
    {
        var count = await unitOfWork.Repository<Notification>()
            .GetQueryable()
            .Where(n => n.RecipientUserId == userContext.Id && !n.IsRead)
            .CountAsync(cancellationToken);

        return Result.Success(count);
    }
}
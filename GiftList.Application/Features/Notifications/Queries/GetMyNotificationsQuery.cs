using GiftList.Application.Features.Notifications.Dtos;

namespace GiftList.Application.Features.Notifications.Queries;

public sealed class GetMyNotificationsQuery : GridQueryBase, IRequest<GridResponse<NotificationResponse>>
{
    public bool UnreadOnly { get; init; }
}


public sealed class GetMyNotificationsQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetMyNotificationsQuery, GridResponse<NotificationResponse>>
{
    public async ValueTask<Result<GridResponse<NotificationResponse>>> Handle(
        GetMyNotificationsQuery query,
        CancellationToken cancellationToken)
    {
        var notificationsQuery = unitOfWork.Repository<Notification>()
            .GetQueryable()
            .Where(n => n.RecipientUserId == userContext.Id)
            .Where(n => !query.UnreadOnly || !n.IsRead);

        var totalCount = await notificationsQuery.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        var notifications = await notificationsQuery
            .OrderByDescending(n => n.CreatedAt)
            .Skip(query.PageIndex * query.PageSize)
            .Take(query.PageSize)
            .Select(n => new NotificationResponse(
                n.Id,
                n.Type.ToString(),
                n.Title,
                n.Message,
                n.ReferenceId,
                n.IsRead,
                n.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result.Success(new GridResponse<NotificationResponse>
        {
            Items = notifications,
            TotalCount = totalCount,
            PageIndex = query.PageIndex,
            PageSize = query.PageSize,
            TotalPages = totalPages
        });
    }
}
using GiftList.Application.Features.Reservations.Dtos;
using GiftList.Domain.Entities.ContextDb.Reservations;

namespace GiftList.Application.Features.Reservations.Queries;

public sealed record GetReservationsByGiftListQuery(Guid GiftListId) : IRequest<List<ReservationResponse>>;

public sealed class GetReservationsByGiftListQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetReservationsByGiftListQuery, List<ReservationResponse>>
{
    public async ValueTask<Result<List<ReservationResponse>>> Handle(
        GetReservationsByGiftListQuery query,
        CancellationToken cancellationToken)
    {
        // Staff see everything; everyone else (including the list owner) sees only their own
        // reservations, so who-reserved-what stays a surprise.
        var isStaff = userContext.Type == IdentityType.Staff;
        Guid? currentUserId = userContext.Type == IdentityType.User ? userContext.Id : null;

        var reservations = await unitOfWork.Repository<Reservation>()
            .GetQueryable()
            .Where(r => isStaff || (currentUserId != null && r.UserId == currentUserId))
            .Where(r => unitOfWork.Repository<GiftItem>()
                .GetQueryable()
                .Where(g => g.GiftListId == query.GiftListId)
                .Select(g => g.Id)
                .Contains(r.GiftItemId))
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReservationResponse(
                r.Id,
                r.GiftItemId,
                r.UserId,
                r.GuestId,
                r.Quantity,
                r.Status.ToString(),
                r.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result.Success(reservations);
    }
}
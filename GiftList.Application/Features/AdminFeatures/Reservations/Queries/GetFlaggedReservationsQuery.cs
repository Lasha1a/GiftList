using GiftList.Domain.Entities.ContextDb.Reservations;
using GiftList.Domain.Entities.ContextDb.Reservations.Enums;

namespace GiftList.Application.Features.AdminFeatures.Reservations.Queries;

public sealed record GetFlaggedReservationsQuery : IRequest<List<FlaggedItemResponse>>;

public sealed record FlaggedItemResponse(
    Guid GiftItemId,
    string ItemName,
    int Quantity,
    int ActiveReservationCount,
    List<FlaggedReservationResponse> Reservations);

public sealed record FlaggedReservationResponse(
    Guid ReservationId,
    Guid? UserId,
    Guid? GuestId,
    string Status,
    DateTimeOffset CreatedAt);

public sealed class GetFlaggedReservationsQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetFlaggedReservationsQuery, List<FlaggedItemResponse>>
{
    public async ValueTask<Result<List<FlaggedItemResponse>>> Handle(
        GetFlaggedReservationsQuery query,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Staff)
            return Result.Failure<List<FlaggedItemResponse>>("Only staff can view this.", "Forbidden");

        // active reservations grouped by item
        var activeReservations = await unitOfWork.Repository<Reservation>()
            .GetQueryable()
            .Where(r => r.Status == ReservationStatus.Reserved)
            .ToListAsync(cancellationToken);

        var itemIdsWithReservations = activeReservations
            .Select(r => r.GiftItemId)
            .Distinct()
            .ToList();

        var items = await unitOfWork.Repository<GiftItem>()
            .GetQueryable()
            .Where(g => itemIdsWithReservations.Contains(g.Id))
            .ToListAsync(cancellationToken);

        var flagged = new List<FlaggedItemResponse>();

        foreach (var item in items)
        {
            var itemReservations = activeReservations
                .Where(r => r.GiftItemId == item.Id)
                .ToList();

            // flag only when active reservations exceed the allowed quantity
            if (itemReservations.Count <= item.Quantity)
                continue;

            flagged.Add(new FlaggedItemResponse(
                item.Id,
                item.Name,
                item.Quantity,
                itemReservations.Count,
                itemReservations
                    .OrderBy(r => r.CreatedAt)
                    .Select(r => new FlaggedReservationResponse(
                        r.Id,
                        r.UserId,
                        r.GuestId,
                        r.Status.ToString(),
                        r.CreatedAt))
                    .ToList()));
        }

        return Result.Success(flagged);
    }
}
using GiftList.Domain.Entities.ContextDb.Guests;
using GiftList.Domain.Entities.ContextDb.Reservations;
using GiftList.Domain.Entities.ContextDb.Reservations.Enums;
using GiftList.Domain.Entities.ContextDb.Users;
using GiftList.Domain.Entities.ContextDb.Vendors;
using GiftList.Domain.Entities.ContextDb.Vendors.Enums;

namespace GiftList.Application.Features.AdminFeatures.Analytics.Queries;

public sealed record GetDashboardStatsQuery : IRequest<DashboardStatsResponse>;

public sealed record DashboardStatsResponse(
    int TotalUsers,
    int ActiveUsers,
    int SuspendedUsers,
    int TotalGiftLists,
    int ActiveGiftLists,
    int TotalGroups,
    int TotalVendors,
    int PendingVendors,
    int ActiveVendors,
    int TotalReservations,
    int PurchasedReservations,
    double ReservationAccuracy,
    int TotalGuests,
    int ConvertedGuests,
    double GuestConversionRate);

public sealed class GetDashboardStatsQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetDashboardStatsQuery, DashboardStatsResponse>
{
    public async ValueTask<Result<DashboardStatsResponse>> Handle(
        GetDashboardStatsQuery query,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Staff)
            return Result.Failure<DashboardStatsResponse>("Only staff can view analytics.", "Forbidden");

        var totalUsers = await unitOfWork.Repository<User>()
            .GetQueryable()
            .CountAsync(cancellationToken);

        var suspendedUsers = await unitOfWork.Repository<User>()
            .GetQueryable()
            .CountAsync(u => u.IsSuspended, cancellationToken);

        var totalGiftLists = await unitOfWork.Repository<GiftListEntity>()
            .GetQueryable()
            .CountAsync(cancellationToken);

        var activeGiftLists = await unitOfWork.Repository<GiftListEntity>()
            .GetQueryable()
            .CountAsync(l => l.Status == GiftListStatus.Active, cancellationToken);

        var totalGroups = await unitOfWork.Repository<Group>()
            .GetQueryable()
            .CountAsync(cancellationToken);

        var totalVendors = await unitOfWork.Repository<Vendor>()
            .GetQueryable()
            .CountAsync(cancellationToken);

        var pendingVendors = await unitOfWork.Repository<Vendor>()
            .GetQueryable()
            .CountAsync(v => v.Status == VendorStatus.Pending, cancellationToken);

        var activeVendors = await unitOfWork.Repository<Vendor>()
            .GetQueryable()
            .CountAsync(v => v.Status == VendorStatus.Active, cancellationToken);

        var totalReservations = await unitOfWork.Repository<Reservation>()
            .GetQueryable()
            .CountAsync(cancellationToken);

        var purchasedReservations = await unitOfWork.Repository<Reservation>()
            .GetQueryable()
            .CountAsync(r => r.Status == ReservationStatus.Purchased, cancellationToken);

        var totalGuests = await unitOfWork.Repository<Guest>()
            .GetQueryable()
            .CountAsync(cancellationToken);

        var convertedGuests = await unitOfWork.Repository<Guest>()
            .GetQueryable()
            .CountAsync(g => g.UserId != null, cancellationToken);

        var reservationAccuracy = totalReservations == 0
            ? 0
            : Math.Round((double)purchasedReservations / totalReservations * 100, 2);

        var guestConversionRate = totalGuests == 0
            ? 0
            : Math.Round((double)convertedGuests / totalGuests * 100, 2);

        return Result.Success(new DashboardStatsResponse(
            TotalUsers: totalUsers,
            ActiveUsers: totalUsers - suspendedUsers,
            SuspendedUsers: suspendedUsers,
            TotalGiftLists: totalGiftLists,
            ActiveGiftLists: activeGiftLists,
            TotalGroups: totalGroups,
            TotalVendors: totalVendors,
            PendingVendors: pendingVendors,
            ActiveVendors: activeVendors,
            TotalReservations: totalReservations,
            PurchasedReservations: purchasedReservations,
            ReservationAccuracy: reservationAccuracy,
            TotalGuests: totalGuests,
            ConvertedGuests: convertedGuests,
            GuestConversionRate: guestConversionRate));
    }
}
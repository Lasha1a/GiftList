using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.AdminFeatures.Analytics.Queries;
using GiftList.Application.Features.AdminFeatures.Managment.Queries;
using GiftList.Application.Features.AdminFeatures.Reservations.Queries;
using GiftList.Application.Features.AdminFeatures.Suspend.Commands;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Authorize]
[Route("api/admin")]
public sealed class AdminController(IMediator mediator) : BaseController(mediator)
{
    // users
    [HttpGet("users")]
    public async Task<IResult> GetUsers([FromQuery] GetAllUsersQuery query, CancellationToken ct)
        => await SendAsync(query, ct);

    [HttpPost("users/{userId:guid}/suspend")]
    public async Task<IResult> SuspendUser(Guid userId, CancellationToken ct)
        => await SendAsync(new SuspendUserCommand(userId), ct);

    [HttpPost("users/{userId:guid}/reactivate")]
    public async Task<IResult> ReactivateUser(Guid userId, CancellationToken ct)
        => await SendAsync(new ReactivateUserCommand(userId), ct);

    // vendors
    [HttpGet("vendors")]
    public async Task<IResult> GetVendors([FromQuery] GetAllVendorsQuery query, CancellationToken ct)
        => await SendAsync(query, ct);

    [HttpPost("vendors/{vendorId:guid}/suspend")]
    public async Task<IResult> SuspendVendor(Guid vendorId, CancellationToken ct)
        => await SendAsync(new SuspendVendorCommand(vendorId), ct);

    [HttpPost("vendors/{vendorId:guid}/reactivate")]
    public async Task<IResult> ReactivateVendor(Guid vendorId, CancellationToken ct)
        => await SendAsync(new ReactivateVendorCommand(vendorId), ct);
    
    [HttpGet("reservations/flagged")]
    public async Task<IResult> GetFlaggedReservations(CancellationToken ct)
        => await SendAsync(new GetFlaggedReservationsQuery(), ct);
    
    [HttpGet("analytics/dashboard")]
    public async Task<IResult> Dashboard(CancellationToken ct)
        => await SendAsync(new GetDashboardStatsQuery(), ct);

    [HttpGet("analytics/category-performance")]
    public async Task<IResult> CategoryPerformance(CancellationToken ct)
        => await SendAsync(new GetCategoryPerformanceQuery(), ct);

    [HttpGet("analytics/inactive-lists")]
    public async Task<IResult> InactiveLists([FromQuery] int inactiveDays, CancellationToken ct)
        => await SendAsync(new GetInactiveListsQuery(inactiveDays == 0 ? 30 : inactiveDays), ct);
}
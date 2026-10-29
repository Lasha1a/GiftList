using GiftList.Application.Common.Abstractions.Services.Audit;
using GiftList.Application.Common.Managers;
using GiftList.Domain.Entities.ContextDb.AuditLogs.Enums;
using GiftList.Domain.Entities.ContextDb.Vendors;

namespace GiftList.Application.Features.AdminFeatures.Suspend.Commands;

public sealed record SuspendVendorCommand(Guid VendorId) : IRequest<Unit>;

public sealed class SuspendVendorCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext,
    IAuditService auditService,
    IRedisManager redisManager)
    : IRequestHandler<SuspendVendorCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        SuspendVendorCommand command,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Staff)
            return Result.Failure<Unit>("Only staff can suspend vendors.", "Forbidden");

        var vendor = await unitOfWork.Repository<Vendor>()
            .GetQueryable()
            .FirstOrDefaultAsync(v => v.Id == command.VendorId, cancellationToken);

        if (vendor is null)
            return Result.Failure<Unit>("Vendor not found.", "NotFound");

        vendor.Suspend(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<Vendor>().UpdateAsync(vendor, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Kill the refresh token so the vendor can't mint new access tokens after suspension
        await redisManager.InvalidateRefreshTokenAsync(vendor.Id, "vendor", cancellationToken);

        await auditService.LogAsync(
            AuditLogEntityType.PartnerStore,
            vendor.Id,
            "SuspendVendor",   // or "ReactivateVendor"
            null,
            cancellationToken);

        return Result.Success(Unit.Value);
    }
}
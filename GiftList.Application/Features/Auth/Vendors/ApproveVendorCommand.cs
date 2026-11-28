using FluentValidation;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Common.Abstractions.Repositories;
using GiftList.Application.Common.Abstractions.Users;
using GiftList.Domain.Common.Models;
using GiftList.Domain.Entities.ContextDb.Vendors;
using GiftList.Domain.Entities.ContextDb.Vendors.Enums;
using Microsoft.EntityFrameworkCore;

namespace GiftList.Application.Features.Auth.Vendors;

public sealed record ApproveVendorCommand(Guid VendorId) : IRequest<Unit>;

public sealed class ApproveVendorCommandValidator : AbstractValidator<ApproveVendorCommand>
{
    public ApproveVendorCommandValidator() => RuleFor(x => x.VendorId).NotEmpty();
}

public sealed class ApproveVendorCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<ApproveVendorCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        ApproveVendorCommand command,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Staff)
            return Result.Failure<Unit>("Only staff can approve vendors.", "Forbidden");

        var vendor = await unitOfWork.Repository<Vendor>()
            .GetQueryable()
            .FirstOrDefaultAsync(v => v.Id == command.VendorId, cancellationToken);

        if (vendor is null)
            return Result.Failure<Unit>("Vendor not found.", "NotFound");

        // Suspended vendors are restored only through the admin ReactivateVendor endpoint
        if (vendor.Status != VendorStatus.Pending)
            return Result.Failure<Unit>("Only pending vendors can be approved.", "Conflict");

        vendor.Activate(userContext.Id.ToString(), userContext.IpAddress);
        await unitOfWork.Repository<Vendor>().UpdateAsync(vendor, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
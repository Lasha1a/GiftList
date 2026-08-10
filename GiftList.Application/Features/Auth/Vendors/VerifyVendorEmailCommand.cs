using FluentValidation;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Common.Abstractions.Repositories;
using GiftList.Application.Common.Abstractions.Services.Email;
using GiftList.Domain.Common.Models;
using GiftList.Domain.Entities.ContextDb.Vendors;
using Microsoft.EntityFrameworkCore;

namespace GiftList.Application.Features.Auth.Vendors;

public sealed record VerifyVendorEmailCommand(string Token) : IRequest<Unit>;

public sealed class VerifyVendorEmailCommandValidator : AbstractValidator<VerifyVendorEmailCommand>
{
    public VerifyVendorEmailCommandValidator() => RuleFor(x => x.Token).NotEmpty();
}

public sealed class VerifyVendorEmailCommandHandler(
    IUnitOfWork unitOfWork,
    IEmailVerificationService emailVerificationService)
    : IRequestHandler<VerifyVendorEmailCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        VerifyVendorEmailCommand command,
        CancellationToken cancellationToken)
    {
        var vendorId = await emailVerificationService.ConsumeTokenAsync(command.Token, cancellationToken);
        if (vendorId is null)
            return Result.Failure<Unit>("Invalid or expired verification link.", "BadRequest");

        var vendor = await unitOfWork.Repository<Vendor>()
            .GetQueryable()
            .FirstOrDefaultAsync(v => v.Id == vendorId.Value, cancellationToken);

        if (vendor is null)
            return Result.Failure<Unit>("Vendor not found.", "NotFound");

        vendor.SetEmailConfirmed();
        await unitOfWork.Repository<Vendor>().UpdateAsync(vendor, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
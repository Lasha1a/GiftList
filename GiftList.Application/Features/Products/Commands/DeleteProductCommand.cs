namespace GiftList.Application.Features.Products.Commands;

public sealed record DeleteProductCommand(Guid ProductId) : IRequest<Unit>;

public sealed class DeleteProductCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<DeleteProductCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        DeleteProductCommand command,
        CancellationToken cancellationToken)
    {
        var product = await unitOfWork.Repository<Product>()
            .GetQueryable()
            .FirstOrDefaultAsync(p => p.Id == command.ProductId, cancellationToken);

        if (product is null)
            return Result.Failure<Unit>("Product not found.", "NotFound");

        if (userContext.Type != IdentityType.Vendor || product.VendorId != userContext.Id)
            return Result.Failure<Unit>("You can only delete your own products.", "Forbidden");

        product.SetDeletionTracking(userContext.Id.ToString(), userContext.IpAddress);
        await unitOfWork.Repository<Product>().UpdateAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(Unit.Value);
    }
}
namespace GiftList.Application.Features.Products.Commands;

public sealed record UpdateProductCommand(
    Guid ProductId,
    string? Name,
    string? Description,
    decimal? Price,
    string? ImageUrl) : IRequest<Unit>;

public sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0).When(x => x.Price.HasValue);
    }
}

public sealed class UpdateProductCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<UpdateProductCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        var product = await unitOfWork.Repository<Product>()
            .GetQueryable()
            .FirstOrDefaultAsync(p => p.Id == command.ProductId, cancellationToken);

        if (product is null)
            return Result.Failure<Unit>("Product not found.", "NotFound");

        // ownership check — vendor can only edit their own
        if (userContext.Type != IdentityType.Vendor || product.VendorId != userContext.Id)
            return Result.Failure<Unit>("You can only edit your own products.", "Forbidden");

        product.UpdateDetails(command.Name, command.Description, command.Price, command.ImageUrl,
            userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<Product>().UpdateAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success(Unit.Value);
    }
}
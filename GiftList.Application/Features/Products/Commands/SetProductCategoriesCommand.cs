namespace GiftList.Application.Features.Products.Commands;

public sealed record SetProductCategoriesCommand(
    Guid ProductId,
    List<Guid> CategoryIds) : IRequest<Unit>;

public sealed class SetProductCategoriesCommandValidator : AbstractValidator<SetProductCategoriesCommand>
{
    public SetProductCategoriesCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
    }
}

public sealed class SetProductCategoriesCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<SetProductCategoriesCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        SetProductCategoriesCommand command,
        CancellationToken cancellationToken)
    {
        var product = await unitOfWork.Repository<Product>()
            .GetQueryable()
            .FirstOrDefaultAsync(p => p.Id == command.ProductId, cancellationToken);

        if (product is null)
            return Result.Failure<Unit>("Product not found.", "NotFound");

        if (userContext.Type != IdentityType.Vendor || product.VendorId != userContext.Id)
            return Result.Failure<Unit>("You can only modify your own products.", "Forbidden");

        // validate the requested categories actually exist
        var validCategoryIds = await unitOfWork.Repository<Category>()
            .GetQueryable()
            .Where(c => command.CategoryIds.Contains(c.Id))
            .Select(c => c.Id)
            .ToListAsync(cancellationToken);

        // remove existing links for this product
        var existingLinks = await unitOfWork.Repository<ProductCategory>()
            .GetQueryable()
            .Where(pc => pc.ProductId == command.ProductId)
            .ToListAsync(cancellationToken);

        await unitOfWork.Repository<ProductCategory>()
            .DeleteRangeAsync(existingLinks, cancellationToken);

        // add the new set
        foreach (var categoryId in validCategoryIds)
        {
            var link = new ProductCategory(command.ProductId, categoryId);
            link.SetCreationTracking(userContext.Id.ToString(), userContext.IpAddress);
            await unitOfWork.Repository<ProductCategory>().AddAsync(link, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(Unit.Value);
    }
}
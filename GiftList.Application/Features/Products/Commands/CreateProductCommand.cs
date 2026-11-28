namespace GiftList.Application.Features.Products.Commands;

public sealed record CreateProductCommand(
    string Name,
    string? Description,
    decimal Price,
    string? ImageUrl,
    int StockQuantity,
    List<Guid> CategoryIds) : IRequest<Guid>;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
    }
}

public sealed class CreateProductCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<CreateProductCommand, Guid>
{
    public async ValueTask<Result<Guid>> Handle(
        CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        // identity must be a vendor
        if (userContext.Type != IdentityType.Vendor)
            return Result.Failure<Guid>("Only vendors can create products.", "Forbidden");

        var vendorId = userContext.Id;

        var product = new Product(
            vendorId: vendorId,
            name: command.Name,
            description: command.Description,
            price: command.Price,
            imageUrl: command.ImageUrl,
            stockQuantity: command.StockQuantity);

        product.SetCreationTracking(vendorId.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<Product>().AddAsync(product, cancellationToken);

        // link categories (validate they exist)
        if (command.CategoryIds.Count > 0)
        {
            var validCategoryIds = await unitOfWork.Repository<Category>()
                .GetQueryable()
                .Where(c => command.CategoryIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync(cancellationToken);

            foreach (var categoryId in validCategoryIds)
            {
                var link = new ProductCategory(product.Id, categoryId);
                link.SetCreationTracking(vendorId.ToString(), userContext.IpAddress);
                await unitOfWork.Repository<ProductCategory>().AddAsync(link, cancellationToken);
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(product.Id);
    }
}
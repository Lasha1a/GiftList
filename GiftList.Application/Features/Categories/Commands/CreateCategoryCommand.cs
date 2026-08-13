namespace GiftList.Application.Features.Categories.Commands;

public sealed record CreateCategoryCommand(string Name, string? Slug) : IRequest<Guid>;

public sealed class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}

public sealed class CreateCategoryCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<CreateCategoryCommand, Guid>
{
    public async ValueTask<Result<Guid>> Handle(
        CreateCategoryCommand command,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Staff)
            return Result.Failure<Guid>("Only staff can manage categories.", "Forbidden");

        var nameTaken = await unitOfWork.Repository<Category>()
            .GetQueryable()
            .AnyAsync(c => c.Name == command.Name, cancellationToken);

        if (nameTaken)
            return Result.Failure<Guid>("A category with this name already exists.", "Conflict");

        var category = new Category(command.Name, command.Slug);
        category.SetCreationTracking(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<Category>().AddAsync(category, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(category.Id);
    }
}
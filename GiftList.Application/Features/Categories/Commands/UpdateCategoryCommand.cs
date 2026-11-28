namespace GiftList.Application.Features.Categories.Commands;

public sealed record UpdateCategoryCommand(
    Guid CategoryId,
    string? Name,
    string? Slug,
    bool? IsActive) : IRequest<Unit>;

public sealed class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.Name).MaximumLength(100).When(x => x.Name is not null);
    }
}

public sealed class UpdateCategoryCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<UpdateCategoryCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        UpdateCategoryCommand command,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Staff)
            return Result.Failure<Unit>("Only staff can manage categories.", "Forbidden");

        var category = await unitOfWork.Repository<Category>()
            .GetQueryable()
            .FirstOrDefaultAsync(c => c.Id == command.CategoryId, cancellationToken);

        if (category is null)
            return Result.Failure<Unit>("Category not found.", "NotFound");

        category.Update(command.Name, command.Slug, userContext.Id.ToString(), userContext.IpAddress);

        if (command.IsActive.HasValue)
            category.SetActive(command.IsActive.Value, userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<Category>().UpdateAsync(category, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
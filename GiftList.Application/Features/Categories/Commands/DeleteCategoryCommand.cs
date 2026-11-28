namespace GiftList.Application.Features.Categories.Commands;

public sealed record DeleteCategoryCommand(Guid CategoryId) : IRequest<Unit>;

public sealed class DeleteCategoryCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<DeleteCategoryCommand, Unit>
{
    public async ValueTask<Result<Unit>> Handle(
        DeleteCategoryCommand command,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Staff)
            return Result.Failure<Unit>("Only staff can manage categories.", "Forbidden");

        var category = await unitOfWork.Repository<Category>()
            .GetQueryable()
            .FirstOrDefaultAsync(c => c.Id == command.CategoryId, cancellationToken);

        if (category is null)
            return Result.Failure<Unit>("Category not found.", "NotFound");

        category.SetDeletionTracking(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<Category>().UpdateAsync(category, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
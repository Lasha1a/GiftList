using GiftList.Application.Features.Categories.Dtos;

namespace GiftList.Application.Features.Categories.Queries;

public sealed record GetCategoriesQuery : IRequest<List<CategoryResponse>>;

public sealed class GetCategoriesQueryHandler(
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetCategoriesQuery, List<CategoryResponse>>
{
    public async ValueTask<Result<List<CategoryResponse>>> Handle(
        GetCategoriesQuery query,
        CancellationToken cancellationToken)
    {
        var categories = await unitOfWork.Repository<Category>()
            .GetQueryable()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new CategoryResponse(
                c.Id,
                c.Name,
                c.Slug))
            .ToListAsync(cancellationToken);

        return Result.Success(categories);
    }
}
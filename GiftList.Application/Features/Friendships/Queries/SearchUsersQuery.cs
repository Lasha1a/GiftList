using GiftList.Domain.Entities.ContextDb.Users;

namespace GiftList.Application.Features.Friendships.Queries;

public sealed class SearchUsersQuery : GridQueryBase, IRequest<GridResponse<UserSearchResponse>>
{
    public string? Search { get; init; }
}

public sealed record UserSearchResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string? Email);

public sealed class SearchUsersQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<SearchUsersQuery, GridResponse<UserSearchResponse>>
{
    public async ValueTask<Result<GridResponse<UserSearchResponse>>> Handle(
        SearchUsersQuery query,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.User)
            return Result.Failure<GridResponse<UserSearchResponse>>("Only registered users can search.", "Forbidden");

        var usersQuery = unitOfWork.Repository<User>()
            .GetQueryable()
            .Where(u => u.Id != userContext.Id)
            .Where(u => string.IsNullOrEmpty(query.Search)
                || u.FirstName.Contains(query.Search)
                || u.LastName.Contains(query.Search)
                || (u.Email != null && u.Email.Contains(query.Search)));

        var totalCount = await usersQuery.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        var users = await usersQuery
            .OrderBy(u => u.FirstName)
            .Skip(query.PageIndex * query.PageSize)
            .Take(query.PageSize)
            .Select(u => new UserSearchResponse(
                u.Id,
                u.FirstName,
                u.LastName,
                u.Email))
            .ToListAsync(cancellationToken);

        return Result.Success(new GridResponse<UserSearchResponse>
        {
            Items = users,
            TotalCount = totalCount,
            PageIndex = query.PageIndex,
            PageSize = query.PageSize,
            TotalPages = totalPages
        });
    }
}
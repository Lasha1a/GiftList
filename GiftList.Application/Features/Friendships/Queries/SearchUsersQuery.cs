using GiftList.Domain.Entities.ContextDb.Users;

namespace GiftList.Application.Features.Friendships.Queries;

public sealed class SearchUsersQuery : GridQueryBase, IRequest<GridResponse<UserSearchResponse>>
{
    public string? Search { get; init; }
}

// Email is intentionally not returned — searching must not expose other users' contact details
public sealed record UserSearchResponse(
    Guid Id,
    string FirstName,
    string LastName);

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

        if (string.IsNullOrWhiteSpace(query.Search) || query.Search.Trim().Length < 2)
        {
            return Result.Success(new GridResponse<UserSearchResponse>
            {
                Items = [],
                TotalCount = 0,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize,
                TotalPages = 0
            });
        }

        var search = query.Search.Trim();
        var searchLower = search.ToLower();

        var usersQuery = unitOfWork.Repository<User>()
            .GetQueryable()
            .Where(u => u.Id != userContext.Id)
            .Where(u =>
                u.FirstName.ToLower().StartsWith(searchLower)
                || u.LastName.ToLower().StartsWith(searchLower)
                || u.Email == search);

        var totalCount = await usersQuery.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        var users = await usersQuery
            .OrderBy(u => u.FirstName)
            .Skip(query.PageIndex * query.PageSize)
            .Take(query.PageSize)
            .Select(u => new UserSearchResponse(
                u.Id,
                u.FirstName,
                u.LastName))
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
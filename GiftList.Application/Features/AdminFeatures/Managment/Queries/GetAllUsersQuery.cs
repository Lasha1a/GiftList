using GiftList.Domain.Entities.ContextDb.Users;

namespace GiftList.Application.Features.AdminFeatures.Managment.Queries;

public sealed class GetAllUsersQuery : GridQueryBase, IRequest<GridResponse<AdminUserResponse>>
{
    public string? Search { get; init; }
    public bool? SuspendedOnly { get; init; }
}

public sealed record AdminUserResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string? Email,
    string? MobileNumber,
    bool IsSuspended,
    DateTimeOffset CreatedAt);

public sealed class GetAllUsersQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetAllUsersQuery, GridResponse<AdminUserResponse>>
{
    public async ValueTask<Result<GridResponse<AdminUserResponse>>> Handle(
        GetAllUsersQuery query,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Staff)
            return Result.Failure<GridResponse<AdminUserResponse>>("Only staff can view all users.", "Forbidden");

        var usersQuery = unitOfWork.Repository<User>()
            .GetQueryable()
            .Where(u => string.IsNullOrEmpty(query.Search)
                || u.FirstName.ToLower().StartsWith(query.Search.ToLower())
                || u.LastName.ToLower().StartsWith(query.Search.ToLower())
                || (u.Email != null && u.Email == query.Search))
            .Where(u => query.SuspendedOnly != true || u.IsSuspended);

        var totalCount = await usersQuery.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        var users = await usersQuery
            .OrderByDescending(u => u.CreatedAt)
            .Skip(query.PageIndex * query.PageSize)
            .Take(query.PageSize)
            .Select(u => new AdminUserResponse(
                u.Id,
                u.FirstName,
                u.LastName,
                u.Email,
                u.MobileNumber,
                u.IsSuspended,
                u.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result.Success(new GridResponse<AdminUserResponse>
        {
            Items = users,
            TotalCount = totalCount,
            PageIndex = query.PageIndex,
            PageSize = query.PageSize,
            TotalPages = totalPages
        });
    }
}
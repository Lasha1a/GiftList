using GiftList.Domain.Entities.ContextDb.Vendors;
using GiftList.Domain.Entities.ContextDb.Vendors.Enums;

namespace GiftList.Application.Features.AdminFeatures.Managment.Queries;

public sealed class GetAllVendorsQuery : GridQueryBase, IRequest<GridResponse<AdminVendorResponse>>
{
    public string? Search { get; init; }
    public VendorStatus? Status { get; init; }
}

public sealed record AdminVendorResponse(
    Guid Id,
    string DisplayName,
    string Email,
    string VendorType,
    string Status,
    bool IsEmailConfirmed,
    DateTimeOffset CreatedAt);

public sealed class GetAllVendorsQueryHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<GetAllVendorsQuery, GridResponse<AdminVendorResponse>>
{
    public async ValueTask<Result<GridResponse<AdminVendorResponse>>> Handle(
        GetAllVendorsQuery query,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.Staff)
            return Result.Failure<GridResponse<AdminVendorResponse>>("Only staff can view all vendors.", "Forbidden");

        var vendorsQuery = unitOfWork.Repository<Vendor>()
            .GetQueryable()
            .Where(v => string.IsNullOrEmpty(query.Search)
                || v.DisplayName.ToLower().StartsWith(query.Search.ToLower())
                || v.Email == query.Search)
            .Where(v => query.Status == null || v.Status == query.Status);

        var totalCount = await vendorsQuery.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        var vendors = await vendorsQuery
            .OrderByDescending(v => v.CreatedAt)
            .Skip(query.PageIndex * query.PageSize)
            .Take(query.PageSize)
            .Select(v => new AdminVendorResponse(
                v.Id,
                v.DisplayName,
                v.Email,
                v.VendorType.ToString(),
                v.Status.ToString(),
                v.IsEmailConfirmed,
                v.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result.Success(new GridResponse<AdminVendorResponse>
        {
            Items = vendors,
            TotalCount = totalCount,
            PageIndex = query.PageIndex,
            PageSize = query.PageSize,
            TotalPages = totalPages
        });
    }
}
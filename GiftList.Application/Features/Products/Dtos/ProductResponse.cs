namespace GiftList.Application.Features.Products.Dtos;

public sealed record ProductResponse(
    Guid Id,
    Guid VendorId,
    string VendorName,
    string Name,
    string? Description,
    decimal Price,
    string? ImageUrl,
    int StockQuantity,
    string Status,
    IReadOnlyList<Guid> CategoryIds);
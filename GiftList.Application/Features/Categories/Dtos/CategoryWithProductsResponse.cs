namespace GiftList.Application.Features.Categories.Dtos;

public sealed record CategoryWithProductsResponse(
    Guid Id,
    string Name,
    string? Slug,
    List<CategoryProductResponse> Products);

public sealed record CategoryProductResponse(
    Guid Id,
    string Name,
    decimal Price,
    string? ImageUrl);
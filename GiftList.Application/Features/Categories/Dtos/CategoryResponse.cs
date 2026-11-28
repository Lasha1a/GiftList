namespace GiftList.Application.Features.Categories.Dtos;

public sealed record CategoryResponse(
    Guid Id,
    string Name,
    string? Slug);
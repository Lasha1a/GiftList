namespace GiftList.Application.Features.GiftItems.Dtos;

public sealed record GiftItemResponse(
    Guid Id,
    Guid GiftListId,
    Guid? ProductId,
    string Name,
    string? ImageUrl,
    decimal? Price,
    string? VendorName,
    string? ProductUrl,
    int Quantity,
    bool IsMostWanted,
    string Status);